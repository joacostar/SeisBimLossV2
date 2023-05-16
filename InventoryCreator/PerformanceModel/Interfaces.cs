using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryCreator.PerformanceModel.StructuralAnalysis;

namespace InventoryCreator.PerformanceModel
{
    public interface IFragilityGroup
    {
        string FragilityCode { get; set; }
        NodeResponseType EDPType { get; set; }
    }
    public interface IPerformanceGroup : IFragilityGroup
    {
        int PerformanceGroup { get; set; }
        double Quantity { get; set; }
        NodeResponse EDP { get; set; }
    }

    public interface IBIMObject
    {
        string Name { get; set; }
        string Classification { get; set; }
        double LengthX { get; set; }
        double LengthY { get; set; }
        double LengthZ { get; set; }
        double Xcoord { get; set; }
        double Ycoord { get; set; }
        double Zcoord { get; set; }
    }

    public interface IIfcEntity : IBIMObject
    {
        int EntityLabel { get; set; }
        string GlobalId { get; set; }
        string ExpressType { get; set; }
    }
}
