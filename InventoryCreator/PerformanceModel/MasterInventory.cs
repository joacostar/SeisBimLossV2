using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryCreator.PerformanceModel.StructuralAnalysis;

namespace InventoryCreator.PerformanceModel
{
    public class MasterInventory
    {
        //public List<int> BuildingStoreys { get; set; }
        public List<Inventory> Inventories { get; set; }

        public StructuralAnalysisModel? StructuralAnalysisModel { get; set; }

        public MasterInventory()
        {
            //BuildingStoreys = new List<int>();
            Inventories = new List<Inventory>();
        }

        public void AddInventory(Inventory inventory)
        {
            if (inventory is not null)
            {
                Inventories.Add(inventory);
            }
        }

        public List<string?> IfcModels()
            => Inventories.Select(i => i.IfcModelName).ToList();

        public List<InventoryItem> MergedBuildingComponents()
            => Inventories.SelectMany(i => i.BuildingComponents!).ToList();
    }
}
