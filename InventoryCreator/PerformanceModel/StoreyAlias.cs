using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel
{
    public class StoreyAlias
    {
        public string GlobalId { get; set; }
        public string IfcStoreyName { get; set; }
        public int StoreyNumber { get; set; }
        public double? Elevation { get; set; }

        public StoreyAlias(string globalId, string ifcStoreyName, int storeyNumber, double elevation)
        {
            GlobalId = globalId;
            IfcStoreyName = ifcStoreyName;
            StoreyNumber = storeyNumber;
            Elevation = elevation;
        }
    }
}
