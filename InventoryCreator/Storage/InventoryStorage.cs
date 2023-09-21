using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.Storage
{
    public record InventoryStorage
    {
        [PrimaryKey]
        public int Id { get; set; }
        public string? IfcModelName { get; set; }
        public string? IfcModelFilePath { get; set; }
        //TODO: add name of reference classification, storey alias
    }
}
