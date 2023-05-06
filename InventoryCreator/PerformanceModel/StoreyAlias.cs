using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel
{
    public class StoreyAlias
    {
        public string IfcStoreyName { get; set; }
        public int StoreyNumber { get; set; }

        public StoreyAlias(string ifcStoreyName, int storeyNumber)
        {
            IfcStoreyName = ifcStoreyName;
            StoreyNumber = storeyNumber;
        }
    }
}
