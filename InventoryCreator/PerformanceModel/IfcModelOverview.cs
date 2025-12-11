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
        public IEnumerable<IfcElementOverview>? ElementClasses { get; set; }
        public IEnumerable<IfcGroupOverview>? Groups { get; set; }
        public IEnumerable<IfcElementTypeOverview>? IfcTypes { get; set; }
        public IEnumerable<IIfcMaterial>? Materials { get; set; }

        public IfcModelOverview()
        {
            Model = null;
            ClassificationSchemes = null;
            ElementClasses = null;
            Groups = null;
            IfcTypes = null;
            Materials = null;
        }

        public IfcModelOverview(IfcStore model)
        {
            Model = model;
            ClassificationSchemes = GetClassificationSchemes(model);
            ElementClasses = GetElementTypes(model);
            Groups = GetGroupsInModel(model);
            IfcTypes = GetIfcTypesInModel(model);
            Materials = GetModelMaterials(model);
        }

        
        // Static functions to get the required properties from a _model
        public static IEnumerable<IIfcClassification> GetClassificationSchemes(IfcStore model)
        {
            IEnumerable<IIfcClassification> classifications = model.Instances.OfType<IIfcClassification>();

            foreach (var refModel in model.ReferencedModels)
            {
                classifications = classifications.Concat(((IfcStore)refModel.Model).Instances.OfType<IIfcClassification>());
            }
            return classifications.Distinct();
        }
        public static IEnumerable<IfcElementOverview> GetElementTypes(IfcStore model)
        {
            return model.Instances.OfType<IIfcElement>()
                .GroupBy(t => t.ExpressType)
                .Select(g => new IfcElementOverview(g.FirstOrDefault()!.ExpressType, g.Count()));
        }

        public static IEnumerable<IfcGroupOverview> GetGroupsInModel(IfcStore model)
        {
            //return model.Instances.OfType<IIfcGroup>();
            return model.Instances.OfType<IIfcRelAssignsToGroup>()
                .Where(r => r.RelatingGroup is IIfcGroup)
                .Select(r => new IfcGroupOverview(r.RelatingGroup, r.RelatedObjects.OfType<IIfcElement>().Count()))
                .OrderByDescending(r => r.GroupElementCount);
        }

        public static List<IfcElementTypeOverview> GetIfcTypesInModel(IfcStore model)
        {
            return model.Instances.OfType<IIfcRelDefinesByType>()
                                  .Where(r => r.RelatingType is IIfcElementType && r.RelatingType is not IIfcSpatialStructureElementType)
                                  .Select(r => new IfcElementTypeOverview((IIfcElementType)r.RelatingType, r.RelatedObjects.Count))
                                  .OrderByDescending(r => r.TypeName)
                                  .ToList();
        }

        public static List<IIfcMaterial> GetModelMaterials(IfcStore model)
        {
            return model.Instances.OfType<IIfcMaterial>().ToList();
        }
    }
}
