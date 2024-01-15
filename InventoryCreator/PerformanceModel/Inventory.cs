using CsvHelper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.MeasureResource;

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
            IEnumerable<InventoryItem> groupedInventory = GetGroupedComponentsBy(BuildingComponents!.Where(i => i.PerformanceGroup != excludingPG), criterion);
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
                                Xcoord = grp.Select(i => i.LengthX).Sum() is double qx && qx > 0
                                        ? grp.Select(i => i.Xcoord * i.LengthX).Sum() / qx
                                        : default,
                                Ycoord = grp.Select(i => i.LengthY).Sum() is double qy && qy > 0
                                        ? grp.Select(i => i.Ycoord * i.LengthY).Sum() / qy
                                        : default,
                                Zcoord = grp.Select(i => i.LengthZ).Sum() is double qz && qz > 0
                                        ? grp.Select(i => i.Zcoord * i.LengthZ).Sum() / qz
                                        : default,
                                PerformanceGroup = grp.FirstOrDefault()!.PerformanceGroup
                            });
            return singleElementGroups.Concat(multiElementGroups);
        }
            
        public static IEnumerable<InventoryItem> GetGroupedComponents(IEnumerable<InventoryItem> buildingComponents,
            Func<InventoryItem, string> groupingFilter)
        {
            foreach (InventoryItem item in buildingComponents)
            {
                item.GroupingTag = groupingFilter(item);
            }
            return GetGroupedInventory(buildingComponents);
        }

        public static IEnumerable<InventoryItem> GetGroupedComponentsBy(IEnumerable<InventoryItem> buildingComponents,
            InventoryGroupCriteria criterion)
        {
            Func<InventoryItem, string> filter = criterion switch
            {
                InventoryGroupCriteria.None
                    => item => $"{item.GlobalId}",

                InventoryGroupCriteria.ByStoreyAndClassification
                    => item => $"{item.Storey}_{item.Classification}",

                InventoryGroupCriteria.ByPerformanceGroup
                    => item => $"{item.Storey}_{item.Classification}_{item.PerformanceGroup}",

                _ => item => $"{item.GlobalId}" // No filter
            };
            return GetGroupedComponents(buildingComponents, filter);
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
            ByPerformanceGroup
        }
    }
}
