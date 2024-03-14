using HelixToolkit.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    public record AnalysisSeriesNameMap(string StructuralAnalysisName, string PactSeriesName);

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

    public enum Direction
    {
        X,
        Y,
        Z,
        RX,
        RY,
        RZ
    }

    public class StructureResponse
    {
        public string LoadCaseName { get; set; }
        public List<NodeResponse> NodesResponse { get; set; }
        public List<NodeRelativeResponse> NodesRelativeResponse { get; set; }
        public List<NodeDriftRatio> NodesDriftRatio { get; set; }
    }

    public class NodeResponse
    {
        public Node Node { get; set; }
        public NodeResponseType ResponseType { get; set; }

        private readonly Dictionary<Direction, double> _values;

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

        public double GetResponse(Direction dir)
            => _values.TryGetValue(dir, out double value)
               ? value
               : throw new ArgumentException("Response direction not found.");
    }

    public class NodeRelativeResponse
    {
        public Node Node { get; set; }
        public Node ReferenceNode { get; set; }
        public NodeResponseType ResponseType { get; set; }

        private readonly Dictionary<Direction, double> _values;
        
        public NodeRelativeResponse(NodeResponse nodeRes, NodeResponse referenceNodeRes)
        {
            if (nodeRes.ResponseType == referenceNodeRes.ResponseType)
            {
                Node = nodeRes.Node;
                ReferenceNode = referenceNodeRes.Node;
                ResponseType = nodeRes.ResponseType switch
                {
                    NodeResponseType.Displacement => NodeResponseType.RelativeDisplacement,
                    NodeResponseType.Velocity => NodeResponseType.RelativeVelocity,
                    NodeResponseType.Acceleration => NodeResponseType.RelativeAcceleration,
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

        public double GetResponse(Direction dir)
            => _values.TryGetValue(dir, out double value)
               ? value
               : throw new ArgumentException("Response direction not found.");
    }

    public class NodeDriftRatio
    {
        public Node Node { get; set; }
        public Node ReferenceNode { get; set; }
        public Direction NormalDirection { get; set; }
        private double NormalizationConstant => ComputeNormalizationConstant();
        public NodeResponseType DriftRatioType => NodeResponseType.RelativeDisplacementRatio;
        
        private readonly Dictionary<Direction, double> _values;

        public NodeDriftRatio(NodeResponse nodeRes, NodeResponse referenceNodeRes, Direction normDir)
        {
            Node = nodeRes.Node;
            ReferenceNode = referenceNodeRes.Node;
            NormalDirection = normDir;
            var relRes = new NodeRelativeResponse(nodeRes, referenceNodeRes);
            _values = new Dictionary<Direction, double>
            {
                {Direction.X, relRes.GetResponse(Direction.X) / NormalizationConstant },
                {Direction.Y, relRes.GetResponse(Direction.Y) / NormalizationConstant },
                {Direction.Z, relRes.GetResponse(Direction.Z) / NormalizationConstant },
            };
        }

        public NodeDriftRatio(Node node, Node refNode, Direction normDir,
            double relDispX, double relDispY, double relDispZ, bool isNormalized = false)
        {
            Node = node;
            ReferenceNode = refNode;
            NormalDirection = normDir;
            double dx, dy, dz;
            if (isNormalized)
            {
                dx = relDispX;
                dy = relDispY;
                dz = relDispZ;
            }
            else
            {
                dx = relDispX / NormalizationConstant;
                dy = relDispY / NormalizationConstant;
                dz = relDispZ / NormalizationConstant;
            }
            _values = new Dictionary<Direction, double>
            {
                {Direction.X, dx},
                {Direction.Y, dy},
                {Direction.Z, dz},
            };
        }

        private double ComputeNormalizationConstant()
        {
            double normConst = NormalDirection switch
            {
                Direction.X => Utils.LocationDistanceComponent(Node, ReferenceNode, Direction.X),
                Direction.Y => Utils.LocationDistanceComponent(Node, ReferenceNode, Direction.Y),
                Direction.Z => Utils.LocationDistanceComponent(Node, ReferenceNode, Direction.Z),
                _ => throw new ArgumentException("Direction can only be X, Y, or Z.")
            };
            return normConst > 0
                   ? normConst
                   : throw new ArithmeticException("Normalization constant must be positive.");
    }

        public double GetDriftRatio(Direction dir)
            => _values.TryGetValue(dir, out double value)
               ? value
               : throw new ArgumentException("Response direction not found.");
    }
}
