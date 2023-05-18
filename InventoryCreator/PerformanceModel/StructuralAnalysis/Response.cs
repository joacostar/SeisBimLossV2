using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    public class NodeResponse //: IStructureResponse
    {
        public Node Node { get; set; }
        public NodeResponseType ResponseType { get; set; }

        private readonly Dictionary<Direction, double> _values;
        //public IStructureLocation Location { get => Node; set => value = Node; }
        public double GetResponse(Direction dir)
            => _values.TryGetValue(dir, out double value)
               ? value
               : throw new ArgumentException("Response direction not found.");

        public NodeResponse(Node node, NodeResponseType resType,
            double ux, double uy, double uz, double rx, double ry, double rz)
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

    public class NodeRelativeResponse
    {
        public Node Node { get; set; }
        public Node ReferenceNode { get; set; }
        public NodeRelativeResponseType ResponseType { get; set; }

        private readonly Dictionary<Direction, double> _values;
        public double GetDrift(Direction dir)
            => _values.TryGetValue(dir, out double value)
                ? value
                : throw new ArgumentException("Response direction not found.");

        public NodeRelativeResponse(NodeResponse nodeRes, NodeResponse referenceNodeRes)
        {
            if (nodeRes.ResponseType == referenceNodeRes.ResponseType)
            {
                Node = nodeRes.Node;
                ReferenceNode = referenceNodeRes.Node;
                ResponseType = nodeRes.ResponseType switch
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
                throw new ArgumentException("Response types must match.");
            }
        }
    }


    public class NodeDriftRatio
    {
        public Node Node { get; set; }
        public Node ReferenceNode { get; set; }
        public Direction NormalDirection { get; set; }
        private double NormalizationConstant
            => NormalDirection switch
            {
                Direction.X => StructureFunc.LocationDirDistance(Node, ReferenceNode, Direction.X),
                Direction.Y => StructureFunc.LocationDirDistance(Node, ReferenceNode, Direction.Y),
                Direction.Z => StructureFunc.LocationDirDistance(Node, ReferenceNode, Direction.Z),
                _ => throw new ArgumentException("Direction can only be X, Y, or Z.")
            };
        public NodeRelativeResponseType DriftRatioType => NodeRelativeResponseType.RelativeDisplacementRatio;
        
        private readonly Dictionary<Direction, double> _values;
        public double GetDriftRatio(Direction dir)
            => _values.TryGetValue(dir, out double value)
               ? value
               : throw new ArgumentException("Response direction not found.");

        public NodeDriftRatio(NodeResponse nodeRes, NodeResponse referenceNodeRes, Direction normDir)
        {
            Node = nodeRes.Node;
            ReferenceNode = referenceNodeRes.Node;
            NormalDirection = normDir;
            var relRes = new NodeRelativeResponse(nodeRes, referenceNodeRes);
            _values = new Dictionary<Direction, double>
            {
                {Direction.X, relRes.GetDrift(Direction.X) / NormalizationConstant },
                {Direction.Y, relRes.GetDrift(Direction.Y) / NormalizationConstant },
                {Direction.Z, relRes.GetDrift(Direction.Z) / NormalizationConstant },
            };
        }

        public NodeDriftRatio(Node node, Node refNode, Direction normDir,
            double relDispX, double relDispY, double relDispZ)
        {
            Node = node;
            ReferenceNode = refNode;
            NormalDirection = normDir;
            _values = new Dictionary<Direction, double>
            {
                {Direction.X, relDispX / NormalizationConstant},
                {Direction.Y, relDispY / NormalizationConstant },
                {Direction.Z, relDispZ / NormalizationConstant },
            };
        }
    }
}
