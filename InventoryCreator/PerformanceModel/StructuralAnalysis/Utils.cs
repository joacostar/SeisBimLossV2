using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using Xbim.Common.Geometry;
using Xbim.Presentation.Overlay;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    public static class Utils
    {
        public static double LocationDistance(IStructureLocation location, IStructureLocation otherLocation)
            => Math.Sqrt(Math.Pow(location.X - otherLocation.X, 2) +
                         Math.Pow(location.Y - otherLocation.Y, 2) +
                         Math.Pow(location.Z - otherLocation.Z, 2));

        public static double LocationDistanceComponent(IStructureLocation location, IStructureLocation otherLocation, Direction dir)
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

        public static T ReadTCsv<T>(string Tfile, Func<CsvReader, T> f)
        {
            using (var reader = new StreamReader(Tfile))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    return f(csv);
                }
            }
        }

        #region Nodes Distance
        
        private static Func<Node, bool> FilterNodesHigherThanItem(double zcoord) => node => node.Z >= zcoord;

        //public static IEnumerable<InventoryItem> AddClosesNodeNumber(IEnumerable<InventoryItem> items, StructuralAnalysisModel structModel, OpenSeesResults res)
        //{
        //    IEnumerable<InventoryItem> newItems = items.ToList();

        //    foreach (InventoryItem item in newItems)
        //    {
        //        item.NodeNumber = GetItemClosestNodeNumber(item, structModel, res, FilterNodesHigherThanItem(item.Zcoord));
        //    }
        //    return newItems;
        //}
        public static IEnumerable<InventoryItem> AddClosesNodeNumber(IEnumerable<InventoryItem> items, StructuralAnalysisModel structModel,
            OpenSeesResults analysisResults)
        {
            List<InventoryItem> newItems = items.ToList();
            //Dictionary<InventoryItem, List<Node>>
            var nodesWithResponse = analysisResults.NodesOutput.Select(no => no.NodeId)
                                                               .Distinct()
                                                               .Select(structModel.GetNodeById)
                                                               .Where(n => n is not null)
                                                               .ToList();
            var nodesWithDrift = analysisResults.DriftsOutput.Select(no => no.TopNodeId)
                                                             .Distinct()
                                                             .Select(structModel.GetNodeById)
                                                             .Where(n => n is not null)
                                                             .ToList();

            foreach (InventoryItem item in newItems.Where(i => i.Directionality == FragilityUtils.DemandDirectionality.YES))
            {
                var sortedNodes = nodesWithDrift.OrderBy(n => ItemNodeDistance(item, n));
                var higherNodes = sortedNodes.Where(n => n.Z >= item.Zcoord);
                item.NodeNumber = higherNodes.Any() ? higherNodes.First().NodeNumber : sortedNodes.First().NodeNumber;
            }
            foreach (InventoryItem item in newItems.Where(i => i.Directionality != FragilityUtils.DemandDirectionality.YES))
            {
                var sortedNodes = nodesWithResponse.OrderBy(n => ItemNodeDistance(item, n));
                var higherNodes = sortedNodes.Where(n => n.Z >= item.Zcoord);
                item.NodeNumber = higherNodes.Any() ? higherNodes.First().NodeNumber : sortedNodes.First().NodeNumber;
            }
            return newItems;
        }

        //private static int GetItemClosestNodeNumber(InventoryItem item, StructuralAnalysisModel structModel, Func<Node, bool> nodeFilter)
        //{
        //    Dictionary<int, double> distance =
        //        item.Directionality == FragilityUtils.DemandDirectionality.NO
        //        ? ItemDistanceToNodesWithRespDict(item, structModel, nodeFilter)
        //        : ItemDistanceToNodesWithDriftDict(item, structModel, nodeFilter);

        //    if (distance is not null && distance.Values.Count > 0)
        //    {
        //        double minDistance = distance.Values.Min();
        //        return distance.FirstOrDefault(nodeNumb => nodeNumb.Value == minDistance).Key;
        //    }
        //    else
        //    {
        //        // If the above fails, get rid of the given filter and just pass the closest node
        //        distance = item.Directionality == FragilityUtils.DemandDirectionality.NO
        //            ? ItemDistanceToNodesWithRespDict(item, structModel, n => true)
        //            : ItemDistanceToNodesWithDriftDict(item, structModel, n => true);
        //        double minDistance = distance.Values.Min();
        //        return distance.FirstOrDefault(nodeNumb => nodeNumb.Value == minDistance).Key;
        //    }
        //}
        

        //private static Dictionary<int, double> ItemDistanceToNodesDict(InventoryItem item, List<Node> nodes, Func<Node, bool> nodeFilter)
        //    => nodes.Where(nodeFilter)
        //            .ToDictionary(n => n.NodeNumber, n => ItemNodeDistance(item, n));

        //private static Dictionary<int, double> ItemDistanceToNodesDict(InventoryItem item, StructuralAnalysisModel structModel,
        //    OpenSeesResults analysisResults, Func<Node, bool> nodeFilter)
        //    => structModel.Nodes.Where(n => analysisResults.NodesOutput.Select(no => no.NodeId).Contains(n.NodeNumber))
        //                        .Where(nodeFilter)
        //                        .ToDictionary(n => n.NodeNumber, n => ItemNodeDistance(item, n));
        //private static Dictionary<int, double> ItemDistanceToNodesWithRespDict(InventoryItem item, StructuralAnalysisModel structModel,
        //    Func<Node, bool> nodeFilter)
        //    => structModel.Nodes.Where(n => n.HasResponse)
        //                        .Where(nodeFilter)                                
        //                        .ToDictionary(n => n.NodeNumber, n => ItemNodeDistance(item, n));

        //private static Dictionary<int, double> ItemDistanceToNodesWithDriftDict(InventoryItem item, StructuralAnalysisModel structModel,
        //    Func<Node, bool> nodeFilter)
        //    => structModel.Nodes.Where(n => n.HasDrift)
        //                        .Where(nodeFilter)
        //                        .ToDictionary(n => n.NodeNumber, n => ItemNodeDistance(item, n));

        private static double ItemNodeDistance(InventoryItem item, Node node)
            => Math.Sqrt(Math.Pow(item.Xcoord - node.X, 2) +
                         Math.Pow(item.Ycoord - node.Y, 2) +
                         Math.Pow(item.Zcoord - node.Z, 2));
        #endregion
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

            nodesFromCsv = Utils.ReadTCsv(NodesFileAddress,
                csvReader =>
                {
                    csvReader.Context.RegisterClassMap<NodeMap>();
                    return csvReader.GetRecords<Node>().ToList();
                });

            linesFromCsv = Utils.ReadTCsv(ElementsFileAddress,
                csvReader => csvReader.GetRecords<LineElement>().ToList());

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
            => Utils.ReadTCsv(nodeOutputFile,
                csvReader =>
                {
                    csvReader.Context.RegisterClassMap<NodeOutputMap>();
                    return csvReader.GetRecords<NodeOutput>().ToList();
                });

        public static List<DriftOutput> ReadDriftOutputCsv(string driftOutputFile)
            => Utils.ReadTCsv(driftOutputFile,
                csvReader =>
                {
                    csvReader.Context.RegisterClassMap<DriftOutputMap>();
                    return csvReader.GetRecords<DriftOutput>().ToList();
                });

        public static List<NodeOutput> GetNodeOutputFromCsv()
            => ReadNodeOutputCsv(nodeOutputFile);
        public static List<DriftOutput> GetDriftOutputFromCsv()
            => ReadDriftOutputCsv(driftOutputFile);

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
