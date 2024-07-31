using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.PerformanceModel
{
    public class IfcGroupOverview
    {
        public string ExpressName { get; set; }
        public string? GroupName { get; set; }
        public int GroupElementCount { get; set; }
        public IIfcGroup IfcGroupEntity { get; set; }
        public string? PredefinedType { get; set; }

        public IfcGroupOverview(IIfcGroup group, int elementCount)
        {
            ExpressName = group.ExpressType.ExpressName;
            GroupName = group.Name;
            GroupElementCount = elementCount;
            IfcGroupEntity = group;
            PredefinedType = (group is IIfcDistributionSystem distSys) ? distSys.PredefinedType?.ToString() : null;
        }
    }
}
