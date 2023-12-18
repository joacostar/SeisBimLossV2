using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.Storage
{
    public abstract record RecordMarker;
    public record InventoryStorage : RecordMarker
    {
        [PrimaryKey]
        public int Id { get; set; }
        public string? IfcModelName { get; set; }
        public string? Description { get; set; }
        public string? IfcModelFilePath { get; set; }
        public string? ClassificationName { get; set; }
    }
}
