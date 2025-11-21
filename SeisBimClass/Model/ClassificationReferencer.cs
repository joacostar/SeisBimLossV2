using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Ifc;
using Xbim.Ifc4.ExternalReferenceResource;
using Xbim.Ifc4.MeasureResource;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.Kernel;
using Xbim.Common;

namespace SeisBimClass.Model
{
    public static class ClassificationReferencer
    {
        public static void AddReferencesToIfcModel(string ifcFilePath, string classificationFilePath)
        {
            List<(string element, string guid, string code)> classificationData = [];

            foreach (string line in File.ReadLines(classificationFilePath))
            {
                var words = line.Split(',');
                string element = words[0].Trim();
                string guid = words[1].Trim();
                string code = words[2].Trim();
                classificationData.Add((element, guid, code));
            }

            using (var model = IfcStore.Open(ifcFilePath))
            {
                using ITransaction txn = model.BeginTransaction("Add Classification");

                var ifcClassification = model.Instances.New<IfcClassification>(c =>
                {
                    c.Name = new IfcLabel("FEMAP58");
                    c.Source = new IfcLabel("https://femap58.atcouncil.org/");
                });

                foreach (var codeGroup in classificationData.GroupBy(d => d.code))
                {
                    string classUrl = codeGroup.Key;
                    string classCode = codeGroup.Key.Split('#')[1];

                    var classificationReference = model.Instances.New<IfcClassificationReference>(cr =>
                    {
                        cr.Identification = new IfcIdentifier(classCode);
                        cr.Location = new IfcURIReference(classUrl);
                        cr.ReferencedSource = ifcClassification;
                    });

                    foreach (var (elemLabel, guid, code) in codeGroup)
                    {
                        var rel = model.Instances.New<IfcRelAssociatesClassification>();
                        
                        
                        rel.RelatingClassification = classificationReference;
                        IIfcElement? elem
                            = model.Instances.OfType<IIfcElement>()
                                             .Where(e => e.GlobalId.ToString().Equals(guid, StringComparison.Ordinal))
                                             .FirstOrDefault();
                        if (elem is not null)
                        {
                            rel.RelatedObjects.Add(elem);
                        }
                    }
                }
                txn.Commit();

                string? dir = Path.GetDirectoryName(ifcFilePath);
                string fileName = Path.GetFileNameWithoutExtension(ifcFilePath);
                string ext = Path.GetExtension(ifcFilePath);
                string newName = Path.Join(dir, $"{fileName}_Classified{ext}");

                model.SaveAs(newName);
            }
        }
    }
}
