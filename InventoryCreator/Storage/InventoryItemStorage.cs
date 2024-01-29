using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.Storage
{
    public record InventoryItemStorage : RecordMarker
    {
        [PrimaryKey]
        public int Id { get; set; }
        [Indexed]
        public int InventoryId { get; set; }
        public string? GlobalId { get; set; }
        public int PerformanceGroup { get; set; }
    }

    public record InventoryItemStorage2 : RecordMarker
    {        
        public int Id { get; set; }
        [Indexed]
        public int InventoryId { get; set; }
        [PrimaryKey]
        public string? GlobalId { get; set; }
        public int PerformanceGroup { get; set; }
        public int Storey { get; set; } = 0;
    }
}
