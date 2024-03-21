using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryCreator.PerformanceModel.InventoryClasses;
using InventoryCreator.PerformanceModel.StructuralAnalysis;

namespace InventoryCreator.PerformanceModel
{
    public class MasterInventory
    {
        //public List<int> BuildingStoreys { get; set; }
        public List<Inventory> Inventories { get; set; } = new();
        public Inventory? ConsolidatedInventory { get; set; }
        public StructuralAnalysisModel? StructuralAnalysisModel { get; set; }

        public MasterInventory()
        {
        }

        public void AddInventory(Inventory inventory)
        {
            if (inventory is not null)
            {
                Inventories.Add(inventory);
            }
        }

        public void AddStructuralAnalysisModel(StructuralAnalysisModel model)
        {
            StructuralAnalysisModel = model;
        }
        
        /// <summary>
        /// Consolidate the elements within each inventory into a single inventory. PGs are renamed consecutively.
        /// The rest of the inventory parameters are taken from the first inventory. This is arbitrary and so it needs all inventories have
        /// the same set of units and storey name aliases.
        /// </summary>
        public void ConsolidateInventories()
        {
            if (Inventories.Any()) //TODO: make sure that pg numbers are not repeated through inventories // I'm overlapping by one number.
            {
                int modelsPgCount = 0;

                foreach (Inventory inventory in Inventories)
                {
                    InventoryItem.RenamePerformanceGroups(inventory.BuildingComponents!, modelsPgCount);

                    modelsPgCount += inventory.BuildingComponents!.Select(i => i.PerformanceGroup)
                                                                  .Distinct()
                                                                  .ToList()
                                                                  .Count;
                }

                ConsolidatedInventory = new Inventory
                {
                    Id = 0,
                    IfcModelName = null,
                    Description = "Consolidated inventory: " + Inventories.Select(i => $"{i.Description} ").ToString(),
                    BuildingComponents = Inventories.SelectMany(i => i.BuildingComponents!).ToList(),
                    BuildingStoreyAliases = Inventories.SelectMany(i => i.BuildingStoreyAliases!).Distinct().ToList(),
                    LengthUnit = Inventories.FirstOrDefault()?.LengthUnit,
                    AreaUnit = Inventories.FirstOrDefault()?.AreaUnit,
                    VolumeUnit = Inventories.FirstOrDefault()?.VolumeUnit,
                };
            }
        }

        public List<string?> IfcModels()
            => Inventories.Select(i => i.IfcModelName).ToList();

        public List<InventoryItem> MergedBuildingComponents()
            => Inventories.SelectMany(i => i.BuildingComponents!).ToList();

        public static MasterInventory CreateFromInventories(IEnumerable<Inventory> inventories, bool consolidate = true)
        {
            MasterInventory masterInventory = new ();

            foreach (Inventory inventory in inventories)
            {
                masterInventory.AddInventory(inventory);
            }

            if (consolidate)
            {
                masterInventory.ConsolidateInventories();
            }

            return masterInventory;
        }
    }
}
