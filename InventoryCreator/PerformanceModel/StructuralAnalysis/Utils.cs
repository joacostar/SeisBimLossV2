using CsvHelper.Configuration;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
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
            => new(0, inputLoc.X + offsetX, inputLoc.Y + offsetY, inputLoc.Z + offsetZ);

        public static Node OffsetNode(Node inputNode, double offsetX, double offsetY, double offsetZ)
        {
            var node = OffsetLocation(inputNode, offsetX, offsetY, offsetZ);
            node.NodeNumber = inputNode.NodeNumber;
            return node;
        }

        public static List<Node> OffsetNodes(IEnumerable<Node> inputNodes, double offsetX, double offsetY, double offsetZ)
            => inputNodes.Select(n => OffsetNode(n, offsetX, offsetY, offsetZ)).ToList();
    }

    public class NodeMap : ClassMap<Node>
    {
        public NodeMap()
        {
            Map(m => m.NodeNumber).Name("numb");
            Map(m => m.X).Name("x");
            Map(m => m.Y).Name("y");
            Map(m => m.Z).Name("z");
        }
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
                    csv.Context.RegisterClassMap<NodeMap>();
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
}
