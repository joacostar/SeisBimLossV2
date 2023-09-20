using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Common.Metadata;

namespace InventoryCreator.PerformanceModel
{
    public class IfcElementOverview
    {
        public string ElementClass;
        public int ElementClassCount;
        public IfcElementOverview(ExpressType expressType, int quantity)
        {
            ElementClass = expressType.ExpressName;
            ElementClassCount = quantity;
        }
    }
}
