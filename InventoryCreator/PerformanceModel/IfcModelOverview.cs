using System;
using System.Collections.Generic;
using System.Linq;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.PerformanceModel
{
    public class IfcModelOverview
    {
        public IfcStore? Model { get; set; }
        public IEnumerable<IIfcClassification>? ClassificationSchemes { get; set; }
        public IEnumerable<ElementTypesStruct>? ElementClasses { get; set; }
        public IEnumerable<IIfcGroup>? Groups { get; set; }
        public IEnumerable<IfcElementTypeOverview>? IfcTypes { get; set; }

        public IfcModelOverview()
        {
            Model = null;
            ClassificationSchemes = null;
            ElementClasses = null;
            Groups = null;
            IfcTypes = null;
        }

        public IfcModelOverview(IfcStore model)
        {
            Model = model;
            ClassificationSchemes = GetClassificationSchemes(model);
            ElementClasses = GetElementTypes(model);
            Groups = GetGroupsInModel(model);
            IfcTypes = GetIfcTypesInModel(model);
        }

        //public IfcModelOverview(IEnumerable<IIfcClassification> classificationSchemes, IEnumerable<ElementTypesStruct> elementTypes)
        //{
        //    ClassificationSchemes = classificationSchemes;
        //    ElementTypes = elementTypes;
        //}



        // Static functions to get the required properties from a _model
        public static IEnumerable<IIfcClassification> GetClassificationSchemes(IfcStore model)
        {
            return model.Instances.OfType<IIfcClassification>();
        }
        public static IEnumerable<ElementTypesStruct> GetElementTypes(IfcStore model)
        {
            return model.Instances.OfType<IIfcElement>()
                .GroupBy(t => t.ExpressType)
                .Select(g => new ElementTypesStruct(g.FirstOrDefault()!.ExpressType, g.Count()));
        }

        public static IEnumerable<IIfcGroup> GetGroupsInModel(IfcStore model)
        {
            return model.Instances.OfType<IIfcGroup>();
        }

        public static List<IfcElementTypeOverview> GetIfcTypesInModel(IfcStore model)
        {
            //return model.Instances.OfType<IIfcElementType>().GroupBy(i => i.Name).Select(grp => (grp.FirstOrDefault(), grp.Count()));
            //return model.Instances.OfType<IIfcRelDefinesByType>()
            //                      .Where(r => r.RelatingType is IIfcElementType && r.RelatingType is not IIfcSpatialStructureElementType)
            //                      .Select(r => Tuple.Create(r.RelatingType as IIfcElementType, r.RelatedObjects.Count))
            //                      .ToList();
            return model.Instances.OfType<IIfcRelDefinesByType>()
                                  .Where(r => r.RelatingType is IIfcElementType && r.RelatingType is not IIfcSpatialStructureElementType)
                                  .Select(r => new IfcElementTypeOverview((IIfcElementType)r.RelatingType, r.RelatingType.Name, r.RelatedObjects.Count))
                                  .ToList();
        }
    }
}
