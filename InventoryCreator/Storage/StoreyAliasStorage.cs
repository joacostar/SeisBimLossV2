using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.Storage
{
    public record StoreyAliasStorage : RecordMarker
    {
        [Indexed]
        public int InventoryId { get; set; }
        [PrimaryKey]
        public string GlobalId { get; set; }
        public string IfcStoreyName { get; set; }
        public int StoreyNumber { get; set; }
        public double? Elevation { get; set; }
    }
}
