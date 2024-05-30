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
        public string ExpressType { get; set; }
        public string? TypeName { get; set; }
        public int TypedElementCount { get; set; }
        public IIfcElementType IfcElementType { get; set; }
        public bool Visible { get; set; }

        public IfcElementTypeOverview(IIfcElementType ifcType, int count)
        {
            ExpressType = ifcType.ExpressType.ExpressName;
            TypeName = ifcType.Name;
            TypedElementCount = count;
            IfcElementType = ifcType;
            Visible = true;
        }
    }
}
