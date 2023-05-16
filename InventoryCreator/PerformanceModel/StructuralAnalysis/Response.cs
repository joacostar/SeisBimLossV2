using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    public class NodeResponse //: IStructureResponse
    {
        public Node Node { get; set; }
        public NodeResponseType ResponseType { get; set; }

        private Dictionary<Direction, double> _values;
        //public IStructureLocation Location { get => Node; set => value = Node; }
        public double GetResponse(Direction dir)
        {
            return _values.TryGetValue(dir, out double value) ? value : throw new ArgumentException("Response direction not found.");
        }

        public NodeResponse(Node node, NodeResponseType resType, double ux, double uy, double uz, double rx, double ry, double rz)
        {
            Node = node;
            ResponseType = resType;
            _values = new Dictionary<Direction, double>
            {
                { Direction.X, ux },
                { Direction.Y, uy },
                { Direction.Z, uz },
                { Direction.RX, rx },
                { Direction.RY, ry },
                { Direction.RZ, rz }
            };
        }
    }

    public class NodeRelativeDisplacement
    {
        public NodeResponse NodeResponse { get; set; }
        public NodeResponse ReferenceNodeResponse { get; set; }
        public NodeRelativeResponseType DriftType { get; set; }
        private Dictionary<Direction, double> _values { get; set; }

        public double GetDrift(Direction dir)
            => _values.TryGetValue(dir, out double value) ? value : throw new ArgumentException("Response direction not found.");

        public NodeRelativeDisplacement(NodeResponse nodeRes, NodeResponse referenceNodeRes)
        {
            if (nodeRes.ResponseType == referenceNodeRes.ResponseType)
            {
                if (nodeRes.ResponseType == NodeResponseType.Displacement) //May want to account for velocity too in the future
                {
                    NodeResponse = nodeRes;
                    ReferenceNodeResponse = referenceNodeRes;
                    DriftType = NodeResponse.ResponseType switch
                    {
                        NodeResponseType.Displacement => NodeRelativeResponseType.RelativeDisplacement,
                        NodeResponseType.Velocity => NodeRelativeResponseType.RelativeVelocity,
                        NodeResponseType.Acceleration => NodeRelativeResponseType.RelativeAcceleration,
                        _ => throw new ArgumentException("Only movement response type.")
                    };
                    _values = new Dictionary<Direction, double>
                    {
                        {Direction.X, nodeRes.GetResponse(Direction.X) - referenceNodeRes.GetResponse(Direction.X)},
                        {Direction.Y, nodeRes.GetResponse(Direction.Y) - referenceNodeRes.GetResponse(Direction.Y)},
                        {Direction.Z, nodeRes.GetResponse(Direction.Z) - referenceNodeRes.GetResponse(Direction.Z)}
                    };
                }
                else
                {
                    throw new ArgumentException("Response type must be Displacement.");
                }

            }
            else
            {
                throw new ArgumentException("Response types must match.");
            }
        }
    }


    public class NodeDriftRatio : NodeRelativeDisplacement
    {
        public Direction NormalDirection { get; set; }
        public double NormalizationConstant { get; set; }
        public NodeRelativeResponseType DriftRatioType => NodeRelativeResponseType.RelativeDisplacement;
        
        private readonly Dictionary<Direction, double> _values;
        public double GetDriftRatio(Direction dir)
            => _values.TryGetValue(dir, out double value) ? value : throw new ArgumentException("Response direction not found.");
        public NodeDriftRatio(NodeResponse nodeRes, NodeResponse referenceNodeRes, Direction normDir) : base(nodeRes, referenceNodeRes)
        {
            NormalDirection = normDir;
            NormalizationConstant = normDir switch
            {
                Direction.X => StructureFunc.LocationDirDistance(NodeResponse.Node, ReferenceNodeResponse.Node, Direction.X),
                Direction.Y => StructureFunc.LocationDirDistance(NodeResponse.Node, ReferenceNodeResponse.Node, Direction.Y),
                Direction.Z => StructureFunc.LocationDirDistance(NodeResponse.Node, ReferenceNodeResponse.Node, Direction.Z),
                _ => throw new ArgumentException("Direction can only be X, Y, or Z.")
            };
            _values = new Dictionary<Direction, double>
            {
                {Direction.X, GetDrift(Direction.X) / NormalizationConstant },
                {Direction.Y, GetDrift(Direction.Y) / NormalizationConstant },
                {Direction.Z, GetDrift(Direction.Z) / NormalizationConstant },
            };
        }
    }
}
