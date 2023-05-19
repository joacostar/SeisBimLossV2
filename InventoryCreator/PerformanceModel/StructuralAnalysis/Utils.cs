using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    public static class Utils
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

    public class ModelCsvReader
    {
        public string NodesFileAddress { get; set; }
        public string ElementsFileAddress { get; set; }

        public ModelCsvReader(string nodes, string elements)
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

    public class OpenSeesResults
    {
        //private readonly static string resultsFolder = @"C:\\Users\\Joaquin\\Dropbox\\BuildingProjects\\FEMAP58_Test_2\\sframe\\v2_B\\v5\\opensees\\NLTHA";
        //public static string[] GetOutPutFiles(string path)
        //{
        //    string[] allfiles = Directory.GetFiles(path, "*.out", SearchOption.AllDirectories);
        //    return allfiles;
        //}
        private static readonly string nodeOutputFile = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\python\node_output_df.csv";
        private static readonly string driftOutputFile = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\python\drift_output_df.csv";

        public List<NodeOutput> NodesOutput { get; set; }
        public List<DriftOutput> DriftsOutput { get; set; }

        public static List<NodeOutput> ReadNodeOutputCsv(string nodeOutputFile)
        {
            List<NodeOutput> nodeOutput;
            using (var reader = new StreamReader(nodeOutputFile))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    csv.Context.RegisterClassMap<NodeOutputMap>();
                    nodeOutput = csv.GetRecords<NodeOutput>().ToList();
                }
            };
            return nodeOutput;
        }

        public static List<DriftOutput> ReadDriftOutputCsv(string driftOutputFile)
        {
            List<DriftOutput> driftOutput;
            using (var reader = new StreamReader(driftOutputFile))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    csv.Context.RegisterClassMap<DriftOutputMap>();
                    driftOutput = csv.GetRecords<DriftOutput>().ToList();
                }
            };
            return driftOutput;
        }

        public static List<NodeOutput> GetNodeOutputFromCsv()
        {
            return ReadNodeOutputCsv(nodeOutputFile);
        }
        public static List<DriftOutput> GetDriftOutputFromCsv()
        {
            return ReadDriftOutputCsv(driftOutputFile);
        }

        public OpenSeesResults()
        {
            NodesOutput = GetNodeOutputFromCsv();
            DriftsOutput = GetDriftOutputFromCsv();
        }

    }

    public interface IOpenSeesResult
    {
        string AnalysisSeriesName { get; set; }
        string LoadCaseName { get; set; }
    }
    public class DriftOutput : IOpenSeesResult
    {
        public int BottomNodeId { get; set; }
        public int TopNodeId { get; set; }
        public double MaxDriftX { get; set; }
        public double MaxDriftY { get; set; }
        public string AnalysisSeriesName { get; set; }
        public string LoadCaseName { get; set; }
    }
    public class DriftOutputMap : ClassMap<DriftOutput>
    {
        public DriftOutputMap()
        {
            Map(m => m.BottomNodeId).Name("UserINode");
            Map(m => m.TopNodeId).Name("UserJNode");
            Map(m => m.MaxDriftX).Name("Max Drift X");
            Map(m => m.MaxDriftY).Name("Max Drift Y");
            Map(m => m.AnalysisSeriesName).Name("Series");
            Map(m => m.LoadCaseName).Name("LoadCase");
        }
    }

    public class NodeOutput : IOpenSeesResult
    {
        public int NodeId { get; set; }
        public double MaxAccX { get; set; }
        public double MaxDispX { get; set; }
        public double MaxVelX { get; set; }
        public double MaxAccY { get; set; }
        public double MaxDispY { get; set; }
        public double MaxVelY { get; set; }
        public double MaxDispZ { get; set; }
        public string AnalysisSeriesName { get; set; }
        public string LoadCaseName { get; set; }

    }
    public class NodeOutputMap : ClassMap<NodeOutput>
    {
        public NodeOutputMap()
        {
            Map(m => m.NodeId).Name("UserNode");
            Map(m => m.MaxAccX).Name("Max ACC X");
            Map(m => m.MaxDispX).Name("Max DISP X");
            Map(m => m.MaxVelX).Name("Max VEL X");
            Map(m => m.MaxAccY).Name("Max ACC Y");
            Map(m => m.MaxDispY).Name("Max DISP Y");
            Map(m => m.MaxVelY).Name("Max VEL Y");
            Map(m => m.MaxDispZ).Name("Max DISP Z");
            Map(m => m.AnalysisSeriesName).Name("Series");
            Map(m => m.LoadCaseName).Name("LoadCase");
        }
    }
    
}
