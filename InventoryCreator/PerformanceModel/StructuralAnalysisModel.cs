using CsvHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;
using System.Linq;

namespace InventoryCreator.PerformanceModel
{
    public class StructuralAnalysisModel
    {
        public List<Node> Nodes { get; set; }
        public List<LineElement> LineElements { get; set; }
        public List<StructureStorey>? Storeys { get; set; }

        public StructuralAnalysisModel(List<Node> nodesFromCsv, List<LineElement> linesFromCsv)
        {
            Nodes = nodesFromCsv;
            LineElements = linesFromCsv;
        }

        public void Translate(double offsetX, double offsetY, double offsetZ)
        {
            var offsetNodes = StructureFunc.OffsetNodes(Nodes, offsetX, offsetY, offsetZ);
            Nodes.Clear();
            Nodes.AddRange(offsetNodes);
        }
    }

    public class StructureStorey
    {
        public string Name { get; set; }
        public double TopLevel { get; set; }
        public double BottomLevel { get; set; }
        public List<Node>? StoreyNodes { get; set; }
        public StructureStorey(string name, double topLevel, double bottomLevel)
        {
            if (topLevel > bottomLevel)
            {
                Name = name;
                TopLevel = topLevel;
                BottomLevel = bottomLevel;
            }
            else
            {
                throw new ArgumentException("Toplevel must be larger than BottomLevel.");
            }
        }

        public StructureStorey(string name, double topLevel, double bottomLevel, List<Node> nodes)
            : this(name, topLevel, bottomLevel)
        {
            this.StoreyNodes = nodes;
        }
    }

    
        
    public class Node : IStructureLocation
    {
        public int NodeNumber { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public Node(int numb, double x, double y, double z)
        {
            NodeNumber = numb;
            X = x;
            Y = y;
            Z = z;
        }
        public Node(double x, double y, double z)
        {
            NodeNumber = 0; //0 is not valid in S-FRAME
            X = x;
            Y = y;
            Z = z;
        }
        public double Distance(IStructureLocation otherLocation)
            => StructureFunc.LocationDistance(this, otherLocation);
    }

    

        
    public class NodeResponse : IStructureResponse
    {
        public Node Node { get; set; }
        public NodeResponseType ResponseType { get; set; }
        private Dictionary<Direction, double> _values;
        public IStructureLocation Location { get => Node; set => value = Node; }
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
        //public NodeResponseType WhichNodeResponseType
        //{
        //    get => StructureResponseToNodeMotion(ResponseType);
        //}

        //public static StructureResponseType NodeMotionToStructureResponseType(NodeResponseType nodeMotion)
        //    => nodeMotion switch
        //    {
        //        NodeResponseType.Displacement => StructureResponseType.NodeDisplacement,
        //        NodeResponseType.Velocity => StructureResponseType.NodeVelocity,
        //        NodeResponseType.Acceleration => StructureResponseType.NodeAcceleration,
        //        _ => throw new ArgumentException("Not a node motion type")
        //    };

        //public static NodeResponseType StructureResponseToNodeMotion(StructureResponseType response)
        //    => response switch
        //    {
        //        StructureResponseType.NodeDisplacement => NodeResponseType.Displacement,
        //        StructureResponseType.NodeVelocity => NodeResponseType.Velocity,
        //        StructureResponseType.NodeAcceleration => NodeResponseType.Acceleration,
        //        _ => throw new ArgumentException("Not a node motion type")
        //    };
    }

    public class NodeDrift
    {
        public NodeResponse NodeResponse { get; set; }
        public NodeResponse ReferenceNodeResponse { get; set; }
        public NodeResponseType DriftType { get; set; }
        private Dictionary<Direction, double> _values { get; set; }

        public double GetDrift(Direction dir)
            => _values.TryGetValue(dir, out double value) ? value : throw new ArgumentException("Response direction not found.");

        public NodeDrift(NodeResponse nodeRes, NodeResponse referenceNodeRes)
        {
            if (nodeRes.ResponseType == referenceNodeRes.ResponseType)
            {
                if (nodeRes.ResponseType == NodeResponseType.Displacement) //May want to account for velocity too in the future
                {
                    NodeResponse = nodeRes;
                    ReferenceNodeResponse = referenceNodeRes;
                    DriftType = NodeResponse.ResponseType;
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

    public class NodeDriftRatio : NodeDrift
    {
        public Direction NormalDirection { get; set; }
        public double NormalizationConstant { get; set; }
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
        }
    }

    //public enum StructureResponseType
    //{
    //    Force,
    //    Moment,
    //    NodeDisplacement,
    //    NodeVelocity,
    //    NodeAcceleration,
    //    NodeRelativeDisplacement
    //}

    public enum NodeResponseType
    {
        Force,
        Moment,
        Displacement,
        Velocity,
        Acceleration
    }

    public enum NodeRelativeResponseType
    {
        RelativeDisplacement,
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

    public class LineElement
    {
        public int ElementNumber { get; set; }
        public int EndI { get; set; }
        public int EndJ { get; set; }
    }

    #region Utils
    public static class StructureFunc
    {
        public static double LocationDistance(IStructureLocation location, IStructureLocation otherLocation)
            => Math.Sqrt(Math.Pow(location.X - otherLocation.X, 2) +
                         Math.Pow(location.Y - otherLocation.Y, 2) +
                         Math.Pow(location.Z - otherLocation.Z, 2));

        public static double LocationDirDistance(IStructureLocation location, IStructureLocation otherLocation, Direction dir)
            => dir switch
            {
                Direction.X => Math.Abs(location.X - otherLocation.X),
                Direction.Y => Math.Abs(location.Y - otherLocation.Y),
                Direction.Z => Math.Abs(location.Z - otherLocation.Z),
                _ => throw new ArgumentException(" Direction can only be X, Y, or Z")
            };

        public static Node OffsetLocation(IStructureLocation inputLoc, double offsetX, double offsetY, double offsetZ)
            => new(inputLoc.X + offsetX, inputLoc.Y + offsetY, inputLoc.Z + offsetZ);

        public static Node OffsetNode(Node inputNode, double offsetX, double offsetY, double offsetZ)
        {
            var node = OffsetLocation(inputNode, offsetX, offsetY, offsetZ);
            node.NodeNumber = inputNode.NodeNumber;
            return node;
        }

        public static List<Node> OffsetNodes(IEnumerable<Node> inputNodes, double offsetX, double offsetY, double offsetZ)
            => inputNodes.Select(n => OffsetNode(n, offsetX, offsetY, offsetZ)).ToList();
    }

    public class SAMReader
    {
        public string NodesFileAddress { get; set; }
        public string ElementsFileAddress { get; set; }

        public SAMReader(string nodes, string elements)
        {
            NodesFileAddress = nodes;
            ElementsFileAddress = elements;
        }
        public StructuralAnalysisModel ReadModelFromCsv()
        {
            List<Node> nodesFromCsv;
            List<LineElement> linesFromCsv;

            using (var reader = new StreamReader(NodesFileAddress))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    nodesFromCsv = csv.GetRecords<Node>().ToList();
                }
            }

            using (var reader = new StreamReader(ElementsFileAddress))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    linesFromCsv = csv.GetRecords<LineElement>().ToList();
                }
            }

            return new StructuralAnalysisModel(nodesFromCsv, linesFromCsv);
        }

        
    }

    #endregion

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
