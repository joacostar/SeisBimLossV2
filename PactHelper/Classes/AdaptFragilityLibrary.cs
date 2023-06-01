using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PactHelper.Classes
{
    public static class AdaptFragilityLibrary
    {
        private static readonly string _baseLibraryAddress = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Pact_NormativeQuantities\ATCCurves_M1";

        public static string[] GetXmlFiles(string path)
            => Directory.GetFiles(path, "*.xml", SearchOption.AllDirectories);

        //private static string[] GetBaseFragilitiesXmlFilePaths() => GetXmlFiles(_baseLibraryAddress);

        public static IEnumerable<XDocument> GetBaseFragilitiesXmlContent()
            => GetXmlFiles(_baseLibraryAddress)
               .Select(xmlFilePath => XDocument.Load(xmlFilePath));

        public static void ModifyFrags(IEnumerable<XDocument> frags)
        {
            //var DrSensitiveFrags = frags.Where(f => f.Descendants("EDPType").FirstOrDefault()!.Element("TypeName")!.Value == "Story Drift Ratio");
            foreach (var frag in frags)
            {
                string id = frag.Descendants("ID")!.FirstOrDefault()!.Value;
                var edpType = frag.Descendants("EDPType").FirstOrDefault();
                if (edpType is not null)
                {
                    XElement? edpTypeName = edpType!.Element("TypeName");

                    if (edpTypeName is not null && edpTypeName.Value.Contains("Drift Ratio"))
                    {
                        edpType!.Element("TypeName")!.Value = "Point Drift Ratio";
                        edpType!.Element("Dimension")!.Value = "SingleValue";
                        edpType!.Element("DefaultUnits")!.Value = "Radian";
                        edpType!.Element("UserDefined")!.Value = "true";
                        frag.Save(@$"{_baseLibraryAddress}\{id}\{id}.xml");
                    }

                    if (edpTypeName is not null && edpTypeName.Value.Contains("Acceleration"))
                    {
                        edpType!.Element("TypeName")!.Value = "Point Acceleration";
                        edpType!.Element("Dimension")!.Value = "SingleValue";
                        edpType!.Element("DefaultUnits")!.Value = "g";
                        edpType!.Element("UserDefined")!.Value = "true";
                        frag.Descendants("UseEDPValueOfFloorAbove")!.FirstOrDefault()!.Value = "false";
                        frag.Save(@$"{_baseLibraryAddress}\{id}\{id}.xml");
                    }
                }                
            }
        }

        public static void Main()
        {
            ModifyFrags(GetBaseFragilitiesXmlContent());
        }
    }
}
