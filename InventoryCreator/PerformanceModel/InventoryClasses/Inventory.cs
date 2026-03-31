using CsvHelper;
using InventoryCreator.PerformanceModel.Functions;
using IfcMethodsLibrary;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Xbim.Common;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.MeasureResource;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;
//using static InventoryCreator.PerformanceModel.InventoryClasses.Inventory;

namespace InventoryCreator.PerformanceModel.InventoryClasses
{
    public class Inventory
    {
        public int Id { get; set; }
        public string? IfcModelName { get; set; } // This may need more rigour, like time stamp or something. But it's fine for now.
        public string? Description { get; set; }
        public string? ClassificationName { get; set; }
        public string? StorageDbFile { get; set; }
        public List<InventoryItem>? BuildingComponents { get; set; }
        public List<InventoryItem>? GroupedBuildingComponents { get; set; }
        public List<StoreyAlias>? BuildingStoreyAliases { get; set; }
        public string? LengthUnit { get; set; }
        public string? AreaUnit { get; set; }
        public string? VolumeUnit { get; set; }

        #region Constructor

        //public Inventory(IEnumerable<Inventory> inventories)
        //{
        //    Id = 0;
        //    IfcModelName = null;
        //    Description = "Consolidated inventory";
        //    BuildingComponents = inventories.SelectMany(i => i.BuildingComponents).ToList();
        //    LengthUnit = inventories.FirstOrDefault()?.LengthUnit;
        //    AreaUnit = inventories.FirstOrDefault()?.AreaUnit;
        //    VolumeUnit = inventories.FirstOrDefault()?.VolumeUnit;
        //}


        #endregion

        #region Methods

        public void UpdateComponents(IEnumerable<InventoryItem> inventory)
        {
            BuildingComponents = new List<InventoryItem>(inventory);
            NormalizeQuantities(false);
        }

        public void UpdateGroupedComponents(IEnumerable<InventoryItem> inventory)
        {
            GroupedBuildingComponents = new List<InventoryItem>(inventory);
            NormalizeQuantities(true);
        }

        public void CreateGroupedComponents(InventoryGroupCriteria criterion, int excludingPG = 0)
        {
            IEnumerable<InventoryItem> groupedInventory = BuildingComponents!.Where(i => i.PerformanceGroup != excludingPG)
                                                                             .GroupComponentsByCriterion(criterion);
            GroupedBuildingComponents = new List<InventoryItem>(groupedInventory);
            NormalizeQuantities(true);
        }

        public void AssignDefaultPG(Dictionary<string, int>? performanceGroups)
        {
            if (BuildingComponents is not null)
            {
                IEnumerable<InventoryItem> oldItems = BuildingComponents;
                BuildingComponents = oldItems.GetAssignedDefaultPG(performanceGroups);
            }
        }

        public void NormalizeQuantities(bool onGroupedInventory = false)
        {
            IEnumerable<InventoryItem>? items = onGroupedInventory
                                                ? GroupedBuildingComponents
                                                : BuildingComponents;

            if (items is not null)
            {
                foreach (InventoryItem item in items)
                {
                    double normConst = FragilityUtils.GetFragilityQuantityNormalizationConstantSI(item.Classification);
                    item.NormalizedQuantity = item.Quantity / normConst;
                    item.NormalizedQuantityX = item.QuantityX / normConst;
                    item.NormalizedQuantityY = item.QuantityY / normConst;
                }
            }

        }
        #endregion
    }

    public enum InventoryGroupCriteria
    {
        None,
        ByClassification,
        ByStoreyAndClassification,
        ByStoreyAndClassificationAndAngle,
        ByPerformanceGroup,
        ByIfcType,
        ByClassificationAndIfcType,
        ByClassificationAndNameAndIfcType,
    }

    public enum CartesianDimension
    {
        X, Y, Z
    }

    public static class InventoryExtensions
    {
        public static List<IPersistEntity> GetEntitiesFromInventoryItems(this List<InventoryItem> items, Dictionary<string, IIfcElement> guidToIfcElementDict)
        {
            List<IPersistEntity> matchingEntities = [];

            var curtainWallItems = items.Where(i => i.ExpressType == "IfcCurtainWall");

            if (!curtainWallItems.Any())
            {
                matchingEntities.AddRange(items.Select(i => guidToIfcElementDict[i.GlobalId!] as IPersistEntity));
            }
            else
            {
                foreach (var item in curtainWallItems)
                {
                    var singleCurtainWall = guidToIfcElementDict[item.GlobalId!] as IIfcCurtainWall;
                    if (singleCurtainWall is not null)
                    {
                        var plates = singleCurtainWall.GetIfcCurtainWallPlates();
                        if (plates is not null)
                        {
                            matchingEntities.AddRange(plates);
                        }
                    }
                }
                if (curtainWallItems.Count() < items.Count)
                {
                    foreach (var item in items.Where(i => i.ExpressType != "IfcCurtainWall"))
                    {
                        matchingEntities.Add(guidToIfcElementDict[item.GlobalId!] as IPersistEntity);
                    }
                }
            }
            return matchingEntities;
        }

        public static IEnumerable<StoreyAlias> IfcStoreysToStoreyAlias(this IEnumerable<IIfcBuildingStorey> storeys)
        {
            return storeys.Select((storey, index) =>
                new StoreyAlias(storey.GlobalId, storey.Name.ToString()!, index, storey.Elevation is IfcLengthMeasure ? storey.Elevation.Value : 0));
        }

        private static double ComputeGroupBoundary(this IEnumerable<InventoryItem> items, Func<InventoryItem, double> getItemMin, Func<InventoryItem, double> getItemMax)
        {
            double min = double.PositiveInfinity;
            double max = double.NegativeInfinity;

            foreach (InventoryItem item in items)
            {
                min = Math.Min(min, getItemMin(item));
                max = Math.Max(max, getItemMax(item));
            }
            return max - min;
        }

        private static double ComputeGroupBoundary(this IEnumerable<InventoryItem> items, CartesianDimension dim) => dim switch
        {
            CartesianDimension.X => items.ComputeGroupBoundary(item => item.Xcoord - item.LengthX / 2, item => item.Xcoord + item.LengthX / 2),
            CartesianDimension.Y => items.ComputeGroupBoundary(item => item.Ycoord - item.LengthY / 2, item => item.Ycoord + item.LengthY / 2),
            CartesianDimension.Z => items.ComputeGroupBoundary(item => item.Zcoord - item.LengthZ / 2, item => item.Zcoord + item.LengthZ / 2),
            _ => 0
        };

        private static double ComputeGroupCg(this IEnumerable<InventoryItem> items, Func<InventoryItem, double> getItemMass, Func<InventoryItem, double> getItemWeightedMass)
        {
            return items.Select(getItemMass).Sum() is double q && q > 0
                ? items.Select(getItemWeightedMass).Sum() / q
                : default;
        }

        private static double ComputeGroupCg(this IEnumerable<InventoryItem> items, CartesianDimension dim) => dim switch
        {
            CartesianDimension.X => items.ComputeGroupCg(item => item.LengthX, item => item.Xcoord * item.LengthX),
            CartesianDimension.Y => items.ComputeGroupCg(item => item.LengthY, item => item.Ycoord * item.LengthY),
            CartesianDimension.Z => items.ComputeGroupCg(item => item.LengthZ, item => item.Zcoord * item.LengthZ),
            _ => 0
        };

        public static IEnumerable<InventoryItem> GetGroupedInventory(this IEnumerable<InventoryItem> buildingComponents)
        {
            var taggedGroups = buildingComponents.Where(component => component.Classification is not null)
                                                 .GroupBy(component => component.GroupingTag);

            IEnumerable<InventoryItem> singleElementGroups = taggedGroups.Where(grp => grp.Count() <= 1)
                                                                         .Select(grp => grp.FirstOrDefault()!);

            IEnumerable<InventoryItem> multiElementGroups =
                taggedGroups.Where(grp => grp.Count() > 1)
                            .Select(grp => new InventoryItem
                            {
                                ContainedIn = grp.FirstOrDefault()!.ContainedIn,
                                Name = grp.FirstOrDefault()!.Name,
                                Storey = grp.FirstOrDefault()!.Storey,
                                ExpressType = grp.FirstOrDefault()!.ExpressType,
                                Classification = grp.FirstOrDefault()!.Classification,
                                GroupingTag = grp.Key,
                                QuantityUnit = grp.FirstOrDefault()!.QuantityUnit,
                                Quantity = grp.Select(i => i.Quantity).Sum(),
                                QuantityX = grp.Select(i => i.QuantityX).Sum(),
                                QuantityY = grp.Select(i => i.QuantityY).Sum(),
                                Directionality = grp.FirstOrDefault()!.Directionality,
                                Xcoord = grp.ToList().ComputeGroupCg(CartesianDimension.X),
                                Ycoord = grp.ToList().ComputeGroupCg(CartesianDimension.Y),
                                Zcoord = grp.ToList().ComputeGroupCg(CartesianDimension.Z),
                                LengthX = grp.ToList().ComputeGroupBoundary(CartesianDimension.X),
                                LengthY = grp.ToList().ComputeGroupBoundary(CartesianDimension.Y),
                                LengthZ = grp.ToList().ComputeGroupBoundary(CartesianDimension.Z),
                                PerformanceGroup = grp.FirstOrDefault()!.PerformanceGroup,
                                Angle = grp.Select(i => i.Angle).Sum() / grp.Count(),
                            });
            return singleElementGroups.Concat(multiElementGroups);
        }

        public static IEnumerable<InventoryItem> GroupComponentsByTag(this IEnumerable<InventoryItem> buildingComponents,
            Func<InventoryItem, string> groupingFilter)
        {
            foreach (InventoryItem item in buildingComponents)
            {
                item.GroupingTag = groupingFilter(item);
            }
            return buildingComponents.GetGroupedInventory();
        }

        public static IEnumerable<InventoryItem> GroupComponentsByCriterion(this IEnumerable<InventoryItem> buildingComponents,
            InventoryGroupCriteria criterion)
        {
            Func<InventoryItem, string> filter = criterion switch
            {
                InventoryGroupCriteria.None => item => $"{item.GlobalId}",
                InventoryGroupCriteria.ByClassification => item => $"{item.Classification}",
                InventoryGroupCriteria.ByStoreyAndClassification => item => $"{item.Storey}_{item.Classification}",
                InventoryGroupCriteria.ByStoreyAndClassificationAndAngle => item => $"{item.Storey}_{item.Classification}_{item.Angle}",
                InventoryGroupCriteria.ByPerformanceGroup => item => $"{item.Storey}_{item.Classification}_{item.PerformanceGroup}",
                InventoryGroupCriteria.ByIfcType => item => $"{item.ExpressType}",
                InventoryGroupCriteria.ByClassificationAndIfcType => item => $"{item.ExpressType}_{item.Classification}",
                InventoryGroupCriteria.ByClassificationAndNameAndIfcType => item => $"{item.ExpressType}_{item.Name}_{item.Classification}",
                _ => item => $"{item.GlobalId}" // No filter
            };
            return buildingComponents.GroupComponentsByTag(filter);
        }

        public static IEnumerable<InventoryItem> ApplyUniformPG(this IEnumerable<InventoryItem> items, int? pgNumber = null)
        {
            List<InventoryItem> newItems = new();

            var classificationGroups = items.GroupBy(g => g.Classification);

            foreach (var classificationGroup in classificationGroups)
            {
                if (classificationGroup.ToList() is List<InventoryItem> classificationItems)
                {
                    var storeyClassItems = classificationItems.GroupBy(c => c.Storey);

                    foreach (var grp in storeyClassItems)
                    {
                        int mostCommonPGnumb = grp.ToList().GroupBy(i => i.PerformanceGroup)
                                                              .OrderBy(grp => grp.Key)
                                                              .Last() // last group will have the most repeated PG number
                                                              .First()
                                                              .PerformanceGroup;

                        int uniformPG = pgNumber is not null ? (int)pgNumber : mostCommonPGnumb;

                        foreach (InventoryItem item in grp)
                        {
                            item.PerformanceGroup = uniformPG;
                            newItems.Add(item);
                        }
                    }
                    
                }
            }
            return newItems.OrderBy(i => i.PerformanceGroup);
        }

        public static List<InventoryItem> GetAssignedDefaultPG(this IEnumerable<InventoryItem> items, Dictionary<string, int>? performanceGroups)
        {
            List<InventoryItem> newItems = new(items);

            if (performanceGroups is null)
            {
                int i = 1;
                foreach (InventoryItem item in newItems.Where(i => i.Classification is not null))
                {
                    item.PerformanceGroup = i;
                    i++;
                }
                return newItems;
            }
            else
            {
                int i = performanceGroups.Count > 0
                        ? performanceGroups.Values.OrderByDescending(n => n).FirstOrDefault() + 1
                        : 1;
                foreach (InventoryItem item in newItems)
                {
                    if (performanceGroups.TryGetValue(item.GlobalId!, out int pgNumb))
                    {
                        item.PerformanceGroup = pgNumb;
                    }
                    else
                    {
                        item.PerformanceGroup = i;
                        i++;
                    }
                }
                return newItems;
            }
        }

        public static void SaveInventoryToCsv(this IEnumerable<InventoryItem> inventoryItems, string fileName)
        {
            using var writer = new StreamWriter(fileName);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(inventoryItems);
        }
    }
}
