using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using InventoryCreator.PerformanceModel;
using MyIfcMethodsLibrary;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.PerformanceModel.Functions
{
    public class InventoryFunctions
    {
        /// <summary>
        /// Return an Inventory object created from the given Ifc _model and listing
        /// the classification code for the given classificationTag.
        /// </summary>
        public static Inventory GenerateInventoryFromModel(IfcStore model, string classificationTag,
            bool doAllFromGeom = true, List<Type>? excludedTypes = null)
        {
            IEnumerable<IIfcBuildingStorey> storeys = model.Instances.OfType<IIfcBuildingStorey>();
            //Dictionary<IIfcElement, IIfcBuildingStorey> entitiesFromStoreys = HelperContainers.GetEntitiesFromStoreys<IIfcElement>(storeys);
            //IEnumerable<IIfcElement> entitiesNoAssignedStorey =
            //    _model.Instances.OfType<IIfcElement>()
            //                   .Where(e => !entitiesFromStoreys.TryGetValue(e, out IIfcBuildingStorey storeyValue));

            //foreach (IIfcElement elem in entitiesNoAssignedStorey)
            //{
            //    IIfcRelAggregates rel = elem.Decomposes.FirstOrDefault();

            //    if (rel?.RelatingObject is IIfcElement parentElement)
            //    {
            //        IIfcBuildingStorey parentStorey = entitiesFromStoreys.TryGetValue(parentElement, out IIfcBuildingStorey storeyValue)
            //                                        ? storeyValue
            //                                        : null;
            //        if (parentStorey != null)
            //        {
            //            entitiesFromStoreys.Add(elem, parentStorey);
            //        }
            //    }
            //}
            Dictionary<IIfcElement, IIfcBuildingStorey> entitiesFromStoreys = HelperContainers.GetEntitiesFromStoreysAndInnerSpaces(model, storeys);

            Inventory inventory;

            using (var cache = model.BeginInverseCaching())
            {
                IEnumerable<(IIfcElement, BoundingBoxGeometry)> productsAndSolids =
                    !doAllFromGeom ? ExtrudedElements.Get3DRepresentationPlanBounds(model)
                                   : ElementGeometry.Get3DRepresentationPlanBoundsGeometric(model);

                //NOTE: The following assumes there is only one project in the IFC file
                IIfcProject project = model.Instances.OfType<IIfcProject>().FirstOrDefault()!;

                string lengthUnit = HelperQuantities.GetIfcUnitsAssignment(project, IfcUnitEnum.LENGTHUNIT);
                string areaUnit = HelperQuantities.GetIfcUnitsAssignment(project, IfcUnitEnum.AREAUNIT);
                string volumeUnit = HelperQuantities.GetIfcUnitsAssignment(project, IfcUnitEnum.VOLUMEUNIT);
                Dictionary<string, string> defaultUnits = new Dictionary<string, string>()
                {
                    {"LENGTH", lengthUnit},
                    {"AREA", areaUnit},
                    {"VOLUME", volumeUnit},
                };

                List<IIfcElement> subassembliesToExclude = GetSubassembliesWithRedundantClassification(model, classificationTag);

                IEnumerable<InventoryItem> inventoryItems =
                    model.Instances.OfType<IIfcElement>()
                    .Where(e => !subassembliesToExclude.Contains(e))
                    .Where(e => excludedTypes is null || !excludedTypes.Contains(e.ExpressType.Type))
                    .AsParallel()
                    .Select(i => InventoryItemFromElement(i, classificationTag, defaultUnits, entitiesFromStoreys));

                Dictionary<string, BoundingBoxGeometry> productsAndSolidsDict =
                    productsAndSolids.ToDictionary(p => p.Item1.GlobalId.ToString(),
                                                   p => p.Item2);
                var itemsWithCorrectedBounds = inventoryItems
                                                .AsParallel()
                                                .Select(i => CorrectItemProjections(i, productsAndSolidsDict, defaultUnits));
                inventory = new Inventory
                {
                    IfcModelName = model.FileName,
                    BuildingComponents = new ObservableCollection<InventoryItem>(
                        itemsWithCorrectedBounds.OrderBy(i => i.Classification)),
                    BuildingStoreyAliases = new ObservableCollection<StoreyAlias>(
                        Inventory.IfcStoreysToInt(storeys)),
                    LengthUnit = lengthUnit,
                    AreaUnit = areaUnit,
                    VolumeUnit = volumeUnit
                };
                inventory.AssignDefaultPG();
                inventory.NormalizeQuantities();
            }

            return inventory;
        }


        public static async Task<Inventory> GenerateInventoryFromModelAsync(IfcStore model, string classificationTag,
            bool doAllFromGeom, List<Type> excludedTypes)
        {
            return await Task.Run(() => GenerateInventoryFromModel(model, classificationTag, doAllFromGeom, excludedTypes));
        }

        public static IEnumerable<IIfcClassification> ModelClassifications(IfcStore model)
            => model.Instances.OfType<IIfcClassification>();

        public static IEnumerable<string> ModelEntities(IfcStore model)
            => model.Instances.OfType<IIfcElement>()
                              .GroupBy(t => t.ExpressType)
                              .Select(grp => $"{grp.FirstOrDefault()!.ExpressType} ({grp.Count()})");

        /// <summary>
        /// Return true if the IfcRelAssociates object points to the classification as per classificationTag.
        /// </summary>
        public static bool RelAssociatesClassificationTag(IIfcRelAssociates relation, string classificationTag)
            => relation is IIfcRelAssociatesClassification associatesClassification
                && AssociatesThisClassification(associatesClassification, classificationTag);

        /// <summary>
        /// Return true if the relation associates a classification with the classificationTag as name.
        /// </summary>
        public static bool AssociatesThisClassification(IIfcRelAssociatesClassification associates, string classificationTag)
            =>
         ((associates.RelatingClassification as IIfcClassificationReference)!
            .ReferencedSource as IIfcClassification)!
            .Name == classificationTag;

        /// <summary>
        /// Return true if the relation associates a classification code from the source with the classificationTag as name.
        /// </summary>
        public static bool AssociatesThisClassificationCode(IIfcRelAssociatesClassification associates, string classificationTag, string code)
        {
            var classificationReference = associates.RelatingClassification as IIfcClassificationReference;

            var classificationSource = classificationReference!.ReferencedSource as IIfcClassification;

            return classificationSource!.Name == classificationTag
                && classificationReference.Identification
                    .ToString()!
                    .ToUpper()
                    .Equals(code.ToUpper());
        }


        /// <summary>
        /// Return the classification facet (or code) of the element if it has a facet under the given classificationTag or return None otherwise.
        /// </summary>
        public static string? ElementClassificationFacet(IIfcElement element, string classificationTag)
        {
            IEnumerable<IIfcRelAssociates> classificationRel =
                element.HasAssociations.Where(r => RelAssociatesClassificationTag(r, classificationTag));

            return classificationRel.Any()
            ? ((classificationRel.FirstOrDefault() as IIfcRelAssociatesClassification)!
                .RelatingClassification as IIfcClassificationReference)!.Identification.ToString()
            : null;
        }

        /// <summary>
        /// Return an InventoryItem created from the given IIfcElement, classification tag reference, and _model.
        /// </summary>
        public static InventoryItem InventoryItemFromElement(IIfcElement element, string classificationTag,
            Dictionary<string, string> defaultUnits, Dictionary<IIfcElement, IIfcBuildingStorey> elementStoreysDict)
        {
            string? classificationCode = ElementClassificationFacet(element, classificationTag);
            (double, string) quantityAndUnit = IfcFunctions.GetItemQuantityTuple(defaultUnits, element, classificationCode);

            return new InventoryItem
            {
                EntityLabel = element.EntityLabel,
                GlobalId = element.GlobalId,
                ExpressType = element.ExpressType.ToString(),
                Name = element.Name,
                ContainedIn = elementStoreysDict.TryGetValue(element, out IIfcBuildingStorey? storeyValue)
                                ? storeyValue.Name.ToString()
                                : "None found",
                Classification = classificationCode,
                Directionality = FragilityUtils.GetFragilityDemandDirectionality(classificationCode),
                Quantity = quantityAndUnit.Item1,
                QuantityUnit = quantityAndUnit.Item2,
            };
        }



        //TODO: this method modifies the given item. It might be better to return a copy: make copy method for InventoryItem        
        public static InventoryItem CorrectItemProjections(InventoryItem item,
            Dictionary<string, BoundingBoxGeometry> elementShapesDict, Dictionary<string, string> defaultUnits)
        {
            if (elementShapesDict.TryGetValue(item.GlobalId!, out var boundingBox))
            {
                item.LengthX = boundingBox.LengthX;
                item.LengthY = boundingBox.LengthY;
                item.LengthZ = boundingBox.LengthZ;
                item.Xcoord = boundingBox.Xcg;
                item.Ycoord = boundingBox.Ycg;
                item.Zcoord = boundingBox.Zcg;
                item.ComputeDirectionalQuantity();
            }

            //A special case for walls whose length property was not exported from Revit.
            //This can happen for walls with several door openings.
            //It is questionable to use their complete length. This should be revised.
            //Their Pact quantity is their length.
            //TODO: update the unit for this corrected quantity
            if (FragilityUtils.GetFragilityUnitOfMeasure(item.Classification) == InventoryItem.QuantityName.LENGTH
                && item.Quantity < 0)
            {
                string lengthUnitName = defaultUnits["LENGTH"];
                item.ComputeDirectionalQuantityFromLength(lengthUnitName);
            }

            return item;
        }

        /// <summary>
        /// Return a list with all the Ifc entities which are part of an assembly,
        /// that have a classification code same as their parent entity.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="classificationTag"></param>
        /// <returns></returns>
        public static List<IIfcElement> GetSubassembliesWithRedundantClassification(IfcStore model, string classificationTag)
        {
            var assemblyAggregations = model.Instances.OfType<IIfcRelAggregates>()
                                                       .Where(r => r.RelatingObject is IIfcElement e && ElementClassificationFacet(e, classificationTag) is not null)
                                                       .ToDictionary(r => (r.RelatingObject as IIfcElement)!,
                                                                     r => r.RelatedObjects!.ToList());

            List<IIfcElement> assembliesToExclude = new();

            foreach (IIfcElement assembly in assemblyAggregations.Keys)
            {
                foreach (var subassembly in assemblyAggregations[assembly].Cast<IIfcElement>())
                {
                    if (ElementClassificationFacet(subassembly, classificationTag) == ElementClassificationFacet(assembly, classificationTag))
                    {
                        assembliesToExclude.Add(subassembly);
                    }
                }
            }
            return assembliesToExclude;
        }


    }
}
