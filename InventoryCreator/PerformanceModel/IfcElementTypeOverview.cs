using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Common.Metadata;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.PerformanceModel
{
    public class IfcElementTypeOverview
    {
        public ExpressType ExpressType { get; set; }
        public string TypeName { get; set; }
        public int TypedElementCount { get; set; }

        public IfcElementTypeOverview(IIfcElementType ifcType, string name, int count)
        {
            ExpressType = ifcType.ExpressType;
            TypeName = name;
            TypedElementCount = count;
        }
    }
}
