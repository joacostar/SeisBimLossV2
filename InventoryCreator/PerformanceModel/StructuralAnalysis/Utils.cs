using CsvHelper;
using CsvHelper.Configuration;
using InventoryCreator.PerformanceModel.InventoryClasses;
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

        public static double LocationDistanceComponent(IStructureLocation location, IStructureLocation otherLocation, Direction dir)
            => dir switch
            {
                Direction.X => Math.Abs(location.X - otherLocation.X),
                Direction.Y => Math.Abs(location.Y - otherLocation.Y),
                Direction.Z => Math.Abs(location.Z - otherLocation.Z),
                _ => throw new ArgumentException("Direction can only be X, Y, or Z")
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
            => inputNodes.Select(n => OffsetNode(n, offsetX, offsetY, offsetZ))
                         .ToList();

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
        
        //private static Func<Node, bool> FilterNodesHigherThanItem(double zcoord) => node => node.Z >= zcoord;

        
        public static IEnumerable<InventoryItem> AddClosestNodeNumber(IEnumerable<InventoryItem> items, StructuralAnalysisModel structModel,
            StructuralAnalysisResults analysisResults)
        {
            List<InventoryItem> newItems = items.ToList();            
            var nodesWithResponse = analysisResults.NodesOutput.Select(no => no.NodeId)
                                                               .Distinct()
                                                               .Select(structModel.GetNodeById)
                                                               .OfType<Node>()
                                                               .ToList();
            var nodesWithDrift = analysisResults.DriftsOutput.Select(no => no.TopNodeId)
                                                             .Distinct()
                                                             .Select(structModel.GetNodeById)
                                                             .OfType<Node>()
                                                             .ToList();
            var directionalItems = newItems.Where(InventoryItem.ItemIsDirectional)
                                           .ToList();
            var nonDirectionalItems = newItems.Where(i => !InventoryItem.ItemIsDirectional(i))
                                              .ToList();

            foreach (InventoryItem item in directionalItems)
            {
                item.NodeNumber = GetClosestNodeNumb(item, nodesWithDrift);
            }
            foreach (InventoryItem item in nonDirectionalItems)
            {
                item.NodeNumber = GetClosestNodeNumb(item, nodesWithResponse);
            }
            return directionalItems.Concat(nonDirectionalItems);
        }

        public static int GetClosestNodeNumb(InventoryItem item, IEnumerable<Node> nodes)
        {
            IEnumerable<Node> sortedNodes = nodes.OrderBy(node => ItemNodeDistance(item, node));
            IEnumerable<Node>? higherNodes = sortedNodes.Where(node => node.Z >= item.Zcoord);
            return (higherNodes is not null && higherNodes.Any())
                   ? higherNodes.First().NodeNumber
                   : sortedNodes.First().NodeNumber;
        }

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

    public class StructuralAnalysisResults
    {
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

        public static List<NodeOutput> GetNodeOutputFromCsv(string path)
            => ReadNodeOutputCsv(path);
        public static List<DriftOutput> GetDriftOutputFromCsv(string path)
            => ReadDriftOutputCsv(path);

        public StructuralAnalysisResults(string nodeOutputFile, string driftOutputFile)
        {
            NodesOutput = GetNodeOutputFromCsv(nodeOutputFile);
            DriftsOutput = GetDriftOutputFromCsv(driftOutputFile);
        }

        public int GetNumberOfLoadCases(string? analysisSeriesName = null)
        {
            if (NodesOutput != null)
            {
                if (!string.IsNullOrWhiteSpace(analysisSeriesName))
                {
                    var seriesResults = NodesOutput.Where(no => no.AnalysisSeriesName == analysisSeriesName);

                    if (seriesResults.Any())
                    {
                        return seriesResults.Select(no => no.LoadCaseName).Distinct().Count();
                    }
                    return 0; //No load cases under the given series name
                }
                else // No analysis series name is given, it is assumed all series have same number of load cases
                {
                    return NodesOutput.GroupBy(no => no.AnalysisSeriesName)
                                      .FirstOrDefault()!
                                      .Select(no => no.LoadCaseName)
                                      .Distinct()
                                      .Count();
                }
            }
            return 0; // There were no results.
        }

    }
    
    
    public class DriftOutput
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

    public class NodeOutput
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
