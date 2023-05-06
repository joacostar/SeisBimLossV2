using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.PerformanceModel
{
    public class Inventory
    {
        public string IfcModelName { get; set; } // This may need more rigour, like time stamp or something. But it's fine for now.
        public ObservableCollection<InventoryItem> BuildingComponents { get; set; }
        public ObservableCollection<InventoryItem> GroupedBuildingComponents { get; set; }        
        public ObservableCollection<StoreyAlias> BuildingStoreyAliases { get; set; }
        public string LengthUnit { get; set; }
        public string AreaUnit { get; set; }
        public string VolumeUnit { get; set; }

        public void NormalizeQuantities(bool onGroupedInventory = false)
        {
            IEnumerable<InventoryItem> items = onGroupedInventory
                                                ? GroupedBuildingComponents
                                                : BuildingComponents;
            
            foreach (InventoryItem item in items)
            {
                double normConst = FragilityUtils.GetFragilityQuantityNormalizationConstantSI(item.Classification);
                item.NormalizedQuantity = item.Quantity / normConst;
                item.NormalizedQuantityX = item.QuantityX / normConst;
                item.NormalizedQuantityY = item.QuantityY / normConst;
            }
        }

        public static IEnumerable<StoreyAlias> IfcStoreysToInt(IEnumerable<IIfcBuildingStorey> storeys)
        {
            return storeys.Select((storey, index) => new StoreyAlias(storey.Name.ToString(), index));
        }

        public IEnumerable<InventoryItem> GetGroupedInventory()
        {
            var taggedGroups = BuildingComponents.Where(component => component.Classification != null)
                                                 .GroupBy(component => component.GroupingTag);

            IEnumerable<InventoryItem> singleElementGroups = taggedGroups.Where(grp => grp.Count() <= 1)
                                                                         .Select(grp => grp.FirstOrDefault());
            IEnumerable<InventoryItem> multiElementGroups = taggedGroups.Where(grp => grp.Count() > 1)
                .Select(grp => new InventoryItem
                {
                    ContainedIn = grp.FirstOrDefault().ContainedIn,
                    Storey = grp.FirstOrDefault().Storey,
                    ExpressType = grp.FirstOrDefault().ExpressType,
                    Classification = grp.FirstOrDefault().Classification,
                    GroupingTag = grp.Key,
                    QuantityUnit = grp.FirstOrDefault().QuantityUnit,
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

        public void GroupComponentsByStoreyAndClassification()
        {
            foreach (InventoryItem item in BuildingComponents)
            {
                item.GroupingTag = $"{item.Storey}_{item.Classification}";
            }

            GroupedBuildingComponents = new ObservableCollection<InventoryItem>(GetGroupedInventory());
            NormalizeQuantities(true);
        }

        public void GroupComponentsByPerformanceGroup()
        {
            foreach (InventoryItem item in BuildingComponents)
            {
                item.GroupingTag = $"{item.Storey}_{item.Classification}_{item.PerformanceGroup}";
            }

            GroupedBuildingComponents = new ObservableCollection<InventoryItem>(GetGroupedInventory());
            NormalizeQuantities(true);
        }

        
        public static void ApplyUniformPG(IEnumerable<InventoryItem> items, int? pgNumber = null)
        {
            int uniformPG = pgNumber != null ? (int)pgNumber : items.FirstOrDefault().PerformanceGroup;
            foreach (InventoryItem item in items)
            {
                item.PerformanceGroup = uniformPG;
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
            var oldItems = BuildingComponents;
            BuildingComponents = new ObservableCollection<InventoryItem>(GetAssignedDefaultPG(oldItems));
        }

        public static void SaveInventoryToCsv(IEnumerable<InventoryItem> inventoryItems, string fileName)
        {
            using (var writer = new StreamWriter(fileName))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(inventoryItems);
            }
        }
    }
}
