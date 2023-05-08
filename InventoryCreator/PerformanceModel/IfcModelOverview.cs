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
        public IEnumerable<ElementTypesStruct>? ElementTypes { get; set; }
        public IEnumerable<IIfcGroup>? Groups { get; set; }

        public IfcModelOverview()
        {
            Model = null;
            ClassificationSchemes = null;
            ElementTypes = null;
            Groups = null;
        }

        public IfcModelOverview(IfcStore model)
        {
            Model = model;
            ClassificationSchemes = GetClassificationSchemes(model);
            ElementTypes = GetElementTypes(model);
            Groups = GetGroupsInModel(model);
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

        public IEnumerable<IIfcGroup> GetGroupsInModel(IfcStore model)
        {
            return model.Instances.OfType<IIfcGroup>();
        }
    }
}
