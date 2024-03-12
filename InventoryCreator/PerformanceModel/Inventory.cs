using CsvHelper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.MeasureResource;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace InventoryCreator.PerformanceModel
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
            IEnumerable<InventoryItem> groupedInventory = GroupComponentsByCriterion(BuildingComponents!.Where(i => i.PerformanceGroup != excludingPG), criterion);
            GroupedBuildingComponents = new List<InventoryItem>(groupedInventory);
            NormalizeQuantities(true);
        }

        public void AssignDefaultPG(Dictionary<string, int>? performanceGroups)
        {
            if (BuildingComponents is not null)
            {
                IEnumerable<InventoryItem> oldItems = BuildingComponents;
                BuildingComponents = GetAssignedDefaultPG(oldItems, performanceGroups);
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

        #region Static Methods
        public static IEnumerable<StoreyAlias> IfcStoreysToStoreyAlias(IEnumerable<IIfcBuildingStorey> storeys)
        {
            return storeys.Select((storey, index) =>
                new StoreyAlias(storey.GlobalId, storey.Name.ToString()!, index, storey.Elevation is IfcLengthMeasure? storey.Elevation.Value : 0));
        }

        private static double ComputeGroupBoundary(IEnumerable<InventoryItem> items, Func<InventoryItem, double> getItemMin, Func<InventoryItem, double> getItemMax)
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

        private static double ComputeGroupBoundary(IEnumerable<InventoryItem> items, CartesianDimension dim) => dim switch
        {
            CartesianDimension.X => ComputeGroupBoundary(items, item => item.Xcoord - item.LengthX / 2, item => item.Xcoord + item.LengthX / 2),
            CartesianDimension.Y => ComputeGroupBoundary(items, item => item.Ycoord - item.LengthY / 2, item => item.Ycoord + item.LengthY / 2),
            CartesianDimension.Z => ComputeGroupBoundary(items, item => item.Zcoord - item.LengthZ / 2, item => item.Zcoord + item.LengthZ / 2),
            _ => 0
        };

        private static double ComputeGroupCg(IEnumerable<InventoryItem> items, Func<InventoryItem, double> getItemMass, Func<InventoryItem, double> getItemWeightedMass)
        {
            return (items.Select(getItemMass).Sum() is double q && q > 0)
                ? items.Select(getItemWeightedMass).Sum() / q
                : default;
        }

        private static double ComputeGroupCg(IEnumerable<InventoryItem> items, CartesianDimension dim) => dim switch
        {
            CartesianDimension.X => ComputeGroupCg(items, item => item.LengthX, item => item.Xcoord * item.LengthX),
            CartesianDimension.Y => ComputeGroupCg(items, item => item.LengthY, item => item.Ycoord * item.LengthY),
            CartesianDimension.Z => ComputeGroupCg(items, item => item.LengthZ, item => item.Zcoord * item.LengthZ),
            _ => 0
        };

        public static IEnumerable<InventoryItem> GetGroupedInventory(IEnumerable<InventoryItem> buildingComponents)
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
                                Storey = grp.FirstOrDefault()!.Storey,
                                ExpressType = grp.FirstOrDefault()!.ExpressType,
                                Classification = grp.FirstOrDefault()!.Classification,
                                GroupingTag = grp.Key,
                                QuantityUnit = grp.FirstOrDefault()!.QuantityUnit,
                                Quantity = grp.Select(i => i.Quantity).Sum(),
                                QuantityX = grp.Select(i => i.QuantityX).Sum(),
                                QuantityY = grp.Select(i => i.QuantityY).Sum(),
                                Directionality = grp.FirstOrDefault()!.Directionality,
                                Xcoord = ComputeGroupCg(grp.ToList(), CartesianDimension.X),
                                Ycoord = ComputeGroupCg(grp.ToList(), CartesianDimension.Y),
                                Zcoord = ComputeGroupCg(grp.ToList(), CartesianDimension.Z),
                                LengthX = ComputeGroupBoundary(grp.ToList(), CartesianDimension.X),
                                LengthY = ComputeGroupBoundary(grp.ToList(), CartesianDimension.Y),
                                LengthZ = ComputeGroupBoundary(grp.ToList(), CartesianDimension.Z),
                                PerformanceGroup = grp.FirstOrDefault()!.PerformanceGroup,
                                Angle = grp.Select(i => i.Angle).Sum() / grp.Count(),
                            });
            return singleElementGroups.Concat(multiElementGroups);
        }
            
        public static IEnumerable<InventoryItem> GroupComponentsByTag(IEnumerable<InventoryItem> buildingComponents,
            Func<InventoryItem, string> groupingFilter)
        {
            foreach (InventoryItem item in buildingComponents)
            {
                item.GroupingTag = groupingFilter(item);
            }
            return GetGroupedInventory(buildingComponents);
        }

        public static IEnumerable<InventoryItem> GroupComponentsByCriterion(IEnumerable<InventoryItem> buildingComponents,
            InventoryGroupCriteria criterion)
        {
            Func<InventoryItem, string> filter = criterion switch
            {
                InventoryGroupCriteria.None => (item => $"{item.GlobalId}"),
                InventoryGroupCriteria.ByStoreyAndClassification => (item => $"{item.Storey}_{item.Classification}"),
                InventoryGroupCriteria.ByStoreyAndClassificationAndAngle => (item => $"{item.Storey}_{item.Classification}_{item.Angle}"),
                InventoryGroupCriteria.ByPerformanceGroup => (item => $"{item.Storey}_{item.Classification}_{item.PerformanceGroup}"),
                _ => (item => $"{item.GlobalId}") // No filter
            };
            return GroupComponentsByTag(buildingComponents, filter);
        }
        
        public static IEnumerable<InventoryItem> ApplyUniformPG(IEnumerable<InventoryItem> items, int? pgNumber = null)
        {
            List<InventoryItem> newItems = new();

            if (items is not null && items.Any())
            {
                int mostCommonPGnumb = items.GroupBy(i => i.PerformanceGroup)
                                            .OrderBy(grp => grp.Key)
                                            .Last() // last group will have the most repeated PG number
                                            .First()
                                            .PerformanceGroup;
                int uniformPG = pgNumber is not null ? (int)pgNumber : mostCommonPGnumb;

                foreach (InventoryItem item in items)
                {
                    item.PerformanceGroup = uniformPG;
                    newItems.Add(item);
                }
                return newItems.OrderBy(i => i.PerformanceGroup);
            }
            return newItems;

        }

        public static List<InventoryItem> GetAssignedDefaultPG(IEnumerable<InventoryItem> items, Dictionary<string, int>? performanceGroups)
        {
            List<InventoryItem> newItems = new (items);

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

        public static void SaveInventoryToCsv(IEnumerable<InventoryItem> inventoryItems, string fileName)
        {
            using var writer = new StreamWriter(fileName);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(inventoryItems);
        }
        #endregion

        public enum InventoryGroupCriteria
        {
            None,
            ByStoreyAndClassification,
            ByStoreyAndClassificationAndAngle,
            ByPerformanceGroup
        }

        //TODO: this does not really belong here
        public enum ObjectColorCriteria
        {
            None,
            ByDamageState,
            ByRepairCost,
            ByRepairCostContribution,
            ByEal,
            ByEalContribution
        }

        private enum CartesianDimension
        {
            X, Y, Z
        }
    }
}
