using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xbim.Common;
using Xbim.Ifc4.ExternalReferenceResource;
using Xbim.Ifc2x3.Interfaces;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.Kernel;

namespace IfcMethodsLibrary
{
    public class Classification
    {
        public static void TestingClassificationMethod(IModel model, IfcDefinitionSelect thing)
        {
            using(var txn = model.BeginTransaction("Create classification reference"))
            {
                var classification = model.Instances.New<IfcClassification>(c => c.Name= "FEMA P-58 2018 Test");

                var classReference = model.Instances.New<IfcClassificationReference>(r => {
                    r.Name = "Example item from FEMA P-58 for Test.";
                    r.Identification = "Bxxxxx.yyy";
                    r.ReferencedSource = classification;
                });

                txn.Commit();

                //var thing = model.Instances.OfType<IfcRoot>()
                //    .Where(e => e.GlobalId == Id)
                //    .FirstOrDefault();

                AssociateClassification(model, classReference, thing);
            }
        }

        /// <summary>
        /// Function creates an IfcRelAssociatesClassification object to relate root to a classification reference. The reference relates to a code, like "B2011.011b", which could be related to other similar entities besides root.
        /// </summary>
        /// <param name="model">Instance of an Ifc model.</param>
        /// <param name="classReference">Instance of IfcClassificationReference entity.</param>
        /// <param name="root">An Ifc entity from the root down below.</param>
        public static void AssociateClassification(IModel model, IIfcClassificationReference classReference, IfcDefinitionSelect root)
        {
            using (var txn = model.BeginTransaction("Relate classification"))
            {
                var relAssociatesClassification = model.Instances.New<IfcRelAssociatesClassification>(r => {
                    r.RelatingClassification = classReference;
                    r.RelatedObjects.Add(root);
                });

                txn.Commit();
            }
        }
    }
}
