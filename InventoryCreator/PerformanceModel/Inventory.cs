using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using SQLite;
using Xbim.Ifc4.Interfaces;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace InventoryCreator.PerformanceModel
{
    public class Inventory
    {
        public string? IfcModelName { get; set; } // This may need more rigour, like time stamp or something. But it's fine for now.
        public ObservableCollection<InventoryItem>? BuildingComponents { get; set; }
        public ObservableCollection<InventoryItem>? GroupedBuildingComponents { get; set; }        
        public ObservableCollection<StoreyAlias>? BuildingStoreyAliases { get; set; }
        public string? LengthUnit { get; set; }
        public string? AreaUnit { get; set; }
        public string? VolumeUnit { get; set; }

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

        public static IEnumerable<StoreyAlias> IfcStoreysToInt(IEnumerable<IIfcBuildingStorey> storeys)
        {
            return storeys.Select((storey, index) => new StoreyAlias(storey.Name.ToString()!, index));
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
                                Xcoord = grp.Select(i => i.LengthX).Sum() is double qx && qx > 0
                                        ? grp.Select(i => i.Xcoord * i.LengthX).Sum() / qx
                                        : default,
                                Ycoord = grp.Select(i => i.LengthY).Sum() is double qy && qy > 0
                                        ? grp.Select(i => i.Ycoord * i.LengthY).Sum() / qy
                                        : default,
                                Zcoord = grp.Select(i => i.LengthZ).Sum() is double qz && qz > 0
                                        ? grp.Select(i => i.Zcoord * i.LengthZ).Sum() / qz
                                        : default,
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
            ItemsGroupCriteria criterion)
        {
            Func<InventoryItem, string> filter = criterion switch
            {
                ItemsGroupCriteria.None
                    => item => $"{item.GlobalId}",

                ItemsGroupCriteria.ByStoreyAndClassification
                    => item => $"{item.Storey}_{item.Classification}",

                ItemsGroupCriteria.ByPerformanceGroup
                    => item => $"{item.Storey}_{item.Classification}_{item.PerformanceGroup}",

                _ => item => $"{item.GlobalId}" // No filter
            };
            return GetGroupedComponents(buildingComponents, filter);
        }
        //public static IEnumerable<InventoryItem> GroupComponentsByStoreyAndClassification(
        //    IEnumerable<InventoryItem> buildingComponents)
        //{
        //    foreach (InventoryItem item in buildingComponents)
        //    {
        //        item.GroupingTag = $"{item.Storey}_{item.Classification}";
        //    }

        //    return GetGroupedInventory(buildingComponents);
        //}

        //public static IEnumerable<InventoryItem> GroupComponentsByPerformanceGroup(
        //    IEnumerable<InventoryItem> buildingComponents)
        //{
        //    foreach (InventoryItem item in buildingComponents)
        //    {
        //        item.GroupingTag = $"{item.Storey}_{item.Classification}_{item.PerformanceGroup}";
        //    }

        //    return GetGroupedInventory(buildingComponents);
        //}

        
        public static void ApplyUniformPG(IEnumerable<InventoryItem> items, int? pgNumber = null)
        {
            if (items is not null && items.Any())
            {
                int uniformPG = pgNumber is not null ? (int)pgNumber : items.OrderBy(i => i.PerformanceGroup).FirstOrDefault()!.PerformanceGroup;

                foreach (InventoryItem item in items)
                {
                    item.PerformanceGroup = uniformPG;
                }
            }
            
        }

        public static IEnumerable<InventoryItem> GetAssignedDefaultPG(IEnumerable<InventoryItem> items)
        {
            var oldItems = items;
            int i = 1;
            foreach (var item in oldItems)
            {
                item.PerformanceGroup = i;
                i++;
            }
            return oldItems;
        }

        public void AssignDefaultPG()
        {
            if (BuildingComponents is not null)
            {
                IEnumerable<InventoryItem> oldItems = BuildingComponents;
                BuildingComponents = new ObservableCollection<InventoryItem>(GetAssignedDefaultPG(oldItems));
            }
        }

        public static void SaveInventoryToCsv(IEnumerable<InventoryItem> inventoryItems, string fileName)
        {
            using var writer = new StreamWriter(fileName);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(inventoryItems);
        }

        public enum ItemsGroupCriteria
        {
            None,
            ByStoreyAndClassification,
            ByPerformanceGroup
        }
    }
}
