using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    public enum NodeResponseType
    {
        Force,
        Moment,
        Displacement,
        Velocity,
        Acceleration,
        RelativeDisplacement,
        RelativeDisplacementRatio,
        RelativeVelocity,
        RelativeAcceleration
    }

    //public enum NodeRelativeResponseType
    //{
    //    RelativeDisplacement,
    //    RelativeDisplacementRatio,
    //    RelativeVelocity,
    //    RelativeAcceleration
    //}

    public enum Direction
    {
        X,
        Y,
        Z,
        RX,
        RY,
        RZ
    }
}
