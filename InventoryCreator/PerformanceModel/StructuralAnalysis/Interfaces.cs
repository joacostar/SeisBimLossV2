using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    #region Interfaces
    public interface IStructureLocation
    {
        double X { get; set; }
        double Y { get; set; }
        double Z { get; set; }
        double Distance(IStructureLocation otherLocation);
    }

    public interface IStructureResponse
    {
        IStructureLocation Location { get; set; }
        NodeResponseType ResponseType { get; set; }
        double GetResponse(Direction dir);
    }
    #endregion
}
