using InventoryCreator.PerformanceModel.InventoryClasses;
using IfcMethodsLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;
using Xbim.ModelGeometry.Scene;

namespace InventoryCreator.PerformanceModel.Functions
{
    public static class InventoryFunctions
    {
        /// <summary>
        /// Return an inventory from given IFC model. Model is opened "silently", not displayed on the visual control of the GUI.
        /// </summary>
        /// <param name="modelFilePath"></param>
        /// <param name="classificationName"></param>
        /// <param name="performanceGroups"></param>
        /// <returns></returns>
        public static async Task<Inventory> ComputeModelInventorySilentAsync(string modelFilePath, string classificationName, Dictionary<string, int> performanceGroups, List<Type> excludedIfcTypes, bool doAllFromGeometry = true, XbimEditorCredentials? xbimEditorCredentials = null, double xbimMemoryModelThreshold = -1)
        {
            IfcStore model = IfcStore.Open(modelFilePath, xbimEditorCredentials, xbimMemoryModelThreshold);

            //Creating the mesh geometry (in XbimXplorer this is done in a try-catch...)
            Xbim3DModelContext context = new(model);
            context.CreateContext();

            return await model.GenerateInventoryFromModelAsync(classificationName, doAllFromGeometry, excludedIfcTypes, performanceGroups);
        }

        /// <summary>
        /// Return an Inventory object created from the given Ifc model and listing
        /// the classification code for the given classificationTag.
        /// </summary>
        public static Inventory GenerateInventoryFromModel(this IfcStore model, string classificationTag,            
            bool doAllFromGeom = true,
            List<Type>? excludedTypes = null,
            Dictionary<string, int>? performanceGroups = null,
            int id = 0)
        {
            IEnumerable<IIfcBuildingStorey> storeys = model.Instances.OfType<IIfcBuildingStorey>();
            
            Dictionary<IIfcElement, IIfcBuildingStorey> entitiesFromStoreys = model.GetEntitiesFromStoreysAndInnerSpaces(storeys);

            Inventory inventory;

            //using (var cache = model.BeginInverseCaching())
            //{
                IEnumerable<(IIfcElement Element, BoundingBoxGeometry BoundingBox)> productsAndSolids =
                    !doAllFromGeom ? model.Get3DRepresentationPlanBounds()
                                   : model.Get3DRepresentationPlanBoundsGeometric();

                //This assumes there is only one project in the IFC file, which should be true.
                IIfcProject project = model.Instances.OfType<IIfcProject>().FirstOrDefault()!;

                string lengthUnit = project.GetIfcUnitsAssignment(IfcUnitEnum.LENGTHUNIT)
                    ?? throw new ArgumentException("No default length unit found.");

                string areaUnit = project.GetIfcUnitsAssignment(IfcUnitEnum.AREAUNIT)
                    ?? throw new ArgumentException("No default area unit found");

                string? volumeUnit = project.GetIfcUnitsAssignment(IfcUnitEnum.VOLUMEUNIT); //We only care when length or area units are missing.

                Dictionary<QuantityType, string?> defaultUnits = new ()
                {
                    {QuantityType.Length, lengthUnit},
                    {QuantityType.Area, areaUnit},
                    {QuantityType.Volume, volumeUnit},
                };

                List<IIfcElement> subassembliesToExclude = model.GetSubassembliesWithRedundantClassification(classificationTag);

                IEnumerable<InventoryItem> inventoryItems =
                    model.Instances.OfType<IIfcElement>()
                    .Where(e => !subassembliesToExclude.Contains(e))
                    .Where(e => excludedTypes is null || !excludedTypes.Contains(e.ExpressType.Type))
                    //.AsParallel()
                    .Select(e => e.InventoryItemFromElement(classificationTag, defaultUnits, entitiesFromStoreys));
                //var inventoryItems = model.Instances.OfType<IIfcElement>().ToList();
                //var inventoryItemsIncluded = inventoryItems.Where(e => !subassembliesToExclude.Contains(e)).ToList();
                //var inventoryItemsIncludedTypes = inventoryItemsIncluded.Where(e => excludedTypes is null || !excludedTypes.Contains(e.ExpressType.Type)).ToList();
                //var inventoryItems2 = inventoryItemsIncludedTypes.Select(e => e.InventoryItemFromElement(classificationTag, defaultUnits, entitiesFromStoreys)).ToList();

                //List<InventoryItem> inventoryItems2 = [];

                //foreach (var x in inventoryItemsIncludedTypes)
                //{
                //    var y = x.InventoryItemFromElement(classificationTag, defaultUnits, entitiesFromStoreys);
                //    inventoryItems2.Add(y);
                //}

                Dictionary<string, BoundingBoxGeometry> productsAndSolidsDict =
                    productsAndSolids.ToDictionary(p => p.Element.GlobalId.ToString(),
                                                   p => p.BoundingBox);

                var itemsWithCorrectedBounds = inventoryItems
                                                //.AsParallel()
                                                .Select(i => i.CorrectItemProjections(productsAndSolidsDict, defaultUnits))
                                                .OrderBy(i => i.Classification)
                                                .ToList();
                inventory = new Inventory
                {
                    Id = id,
                    IfcModelName = model.FileName,
                    BuildingComponents = itemsWithCorrectedBounds,
                    BuildingStoreyAliases = new List<StoreyAlias>(storeys.IfcStoreysToStoreyAlias()),
                    ClassificationName = classificationTag,
                    LengthUnit = lengthUnit,
                    AreaUnit = areaUnit,
                    VolumeUnit = volumeUnit
                };

                inventory.AssignDefaultPG(performanceGroups);
                inventory.NormalizeQuantities();
            //}

            return inventory;
        }

        public static Inventory GenerateInventoryFromModelInverseCaching(this IfcStore model, string classificationTag,
            bool doAllFromGeom = true,
            List<Type>? excludedTypes = null,
            Dictionary<string, int>? performanceGroups = null,
            int id = 0)
        {
            using (var cache = model.BeginInverseCaching())
            {
                return model.GenerateInventoryFromModel(classificationTag, doAllFromGeom, excludedTypes, performanceGroups, id);
            }
        }


        public static async Task<Inventory> GenerateInventoryFromModelAsync(this IfcStore model, string classificationTag,
            bool doAllFromGeom, List<Type>? excludedTypes, Dictionary<string, int>? performanceGroups)
        {
            return await Task.Run(() => model.GenerateInventoryFromModelInverseCaching(classificationTag, doAllFromGeom, excludedTypes, performanceGroups));
        }

        //public static Inventory GenerateInventoryFromModel(this IfcStore model, string classificationTag,
        //    bool doAllFromGeom, List<Type>? excludedTypes, Dictionary<string, int>? performanceGroups)
        //{
        //    return model.GenerateInventoryFromModel(classificationTag, doAllFromGeom, excludedTypes, performanceGroups);
        //}

        //public static IEnumerable<IIfcClassification> ModelClassifications(IfcStore model)
        //    => model.Instances.OfType<IIfcClassification>();

        //public static IEnumerable<string> ModelEntities(IfcStore model)
        //    => model.Instances.OfType<IIfcElement>()
        //                      .GroupBy(t => t.ExpressType)
        //                      .Select(grp => $"{grp.FirstOrDefault()!.ExpressType} ({grp.Count()})");

        /// <summary>
        /// Return true if the IfcRelAssociates object points to the classification as per classificationTag.
        /// </summary>
        public static bool RelAssociatesClassificationTag(IIfcRelAssociates relation, string classificationTag)
            => relation is IIfcRelAssociatesClassification associatesClassification
                && associatesClassification.AssociatesThisClassification(classificationTag);

        /// <summary>
        /// Return true if the relation associates a classification with the classificationTag as name.
        /// </summary>
        public static bool AssociatesThisClassification(this IIfcRelAssociatesClassification associates, string classificationTag)
            =>
         ((associates.RelatingClassification as IIfcClassificationReference)!
            .ReferencedSource as IIfcClassification)!
            .Name == classificationTag;

        /// <summary>
        /// Return true if the relation associates a classification code from the source with the classificationTag as name.
        /// </summary>
        public static bool AssociatesThisClassificationCode(this IIfcRelAssociatesClassification associates, string classificationTag, string code)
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
        public static string? ElementClassificationFacet(this IIfcElement element, string classificationTag)
        {
            IEnumerable<IIfcRelAssociates> classificationRel =
                element.HasAssociations.Where(r => RelAssociatesClassificationTag(r, classificationTag));

            return classificationRel.Any()
            ? ((classificationRel.FirstOrDefault() as IIfcRelAssociatesClassification)?
                .RelatingClassification as IIfcClassificationReference)?.Identification.ToString()
            : null;
        }

        /// <summary>
        /// Return the elements with the same classification code as 'element' under the classification reference given by 'classificationTag'.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="element"></param>
        /// <param name="classificationTag"></param>
        /// <returns></returns>
        public static IEnumerable<IIfcElement>? GetClassifiedElements(this IfcStore model, IIfcElement element, string classificationTag)
        {
            string? elementCode = element.ElementClassificationFacet(classificationTag);

            return elementCode != null
                    ? model.Instances.OfType<IIfcRelAssociatesClassification>()
                                     .Where(r => r.AssociatesThisClassificationCode(classificationTag, elementCode))
                                     .SelectMany(r => r.RelatedObjects)
                                     .OfType<IIfcElement>()
                    : null;
        }

        /// <summary>
        /// Return an InventoryItem created from the given IIfcElement, classification tag reference, and model.
        /// </summary>
        public static InventoryItem InventoryItemFromElement(this IIfcElement element, string classificationTag,
            Dictionary<QuantityType, string> defaultUnits, Dictionary<IIfcElement, IIfcBuildingStorey> elementStoreysDict)
        {
            string? classificationCode = element.ElementClassificationFacet(classificationTag);
            var (Quantity, Unit) = element.GetItemQuantityWithUnit(defaultUnits, classificationCode);

            return new InventoryItem
            {
                EntityLabel = element.EntityLabel,
                GlobalId = element.GlobalId,
                ExpressType = element.ExpressType.ToString(),
                Name = element.ObjectType.ToString()?.Trim(),
                ContainedIn = elementStoreysDict.TryGetValue(element, out IIfcBuildingStorey? storeyValue)
                                ? storeyValue.Name.ToString()
                                : "None found",
                Classification = classificationCode,
                Directionality = FragilityUtils.GetFragilityDemandDirectionality(classificationCode),
                Quantity = Quantity,
                QuantityUnit = Unit,
            };
        }



        //TODO: this method modifies the given item. It might be better to return a copy: make copy method for InventoryItem        
        public static InventoryItem CorrectItemProjections(this InventoryItem item, Dictionary<string, BoundingBoxGeometry> elementShapesDict, Dictionary<QuantityType, string> defaultUnits)
        {
            if (elementShapesDict.TryGetValue(item.GlobalId!, out var boundingBox) && boundingBox is not null)
            {
                item.LengthX = boundingBox.LengthX;
                item.LengthY = boundingBox.LengthY;
                item.LengthZ = boundingBox.LengthZ;
                item.Xcoord = boundingBox.Xcg;
                item.Ycoord = boundingBox.Ycg;
                item.Zcoord = boundingBox.Zcg;

                if (boundingBox.LengthVec is double[] vec)
                {
                    double norm = Math.Sqrt(vec[0]*vec[0] + vec[1]*vec[1] + vec[2]*vec[2]);

                    item.BBoxLongSideVector = new double[] { vec[0]/norm, vec[1]/norm, vec[2]/norm };
                }
                else
                {
                    item.BBoxLongSideVector = new double[] { 1, 0, 0 }; // Arbitrarily assigned X direction
                }
                item.ComputeDirectionalQuantity();
                item.ComputeAngle();
            }

            /*
            A special case for walls whose length property was not exported from Revit.
            This can happen for walls with several door openings.
            It is questionable to use their complete length. This should be revised.
            Their Pact quantity is their length.
            TODO: update the unit for this corrected quantity
            */
            if (FragilityUtils.GetFragilityUnitOfMeasure(item.Classification) == InventoryItem.QuantityName.LENGTH
                && item.Quantity < 0)
            {
                string lengthUnitName = defaultUnits[QuantityType.Length];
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
        public static List<IIfcElement> GetSubassembliesWithRedundantClassification(this IfcStore model, string classificationTag)
        {
            var assemblyAggregations =
                model.Instances.OfType<IIfcRelAggregates>()
                               .Where(r => r.RelatingObject is IIfcElement e && e.ElementClassificationFacet(classificationTag) is not null)
                               .ToDictionary(r => (r.RelatingObject as IIfcElement)!,
                                             r => r.RelatedObjects!.ToList());

            List<IIfcElement> assembliesToExclude = new();

            foreach (IIfcElement assembly in assemblyAggregations.Keys)
            {
                foreach (var subassembly in assemblyAggregations[assembly].Cast<IIfcElement>())
                {
                    if (subassembly.ElementClassificationFacet(classificationTag) == assembly.ElementClassificationFacet(classificationTag))
                    {
                        assembliesToExclude.Add(subassembly);
                    }
                }
            }
            return assembliesToExclude;
        }
    }
}
