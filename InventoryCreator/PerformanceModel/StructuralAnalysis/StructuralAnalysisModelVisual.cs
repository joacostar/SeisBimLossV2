using HelixToolkit.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using System.Windows.Media;
using Xbim.Common.Geometry;
using Xbim.Presentation;
using InventoryCreator.ViewModel;
using Xbim.Presentation.Overlay;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
{
    public class StructuralAnalysisModelVisual
    {
        public static StructuralAnalysisVisual GetStructuralAnalysisVisual(string nodesFilePath, string elementsFilePath, InventoryCreatorViewModel VM)
        {
            var modelReader = new ModelCsvReader(nodesFilePath, elementsFilePath);
            var structuralAnalysisModel = modelReader.ReadModelFromCsv();

            //Offset between the IFC models and the analysis _model in S-FRAME
            double offsetX = -51.9;
            double offsetY = 0;
            double offsetZ = -0.6;
            structuralAnalysisModel.Translate(offsetX, offsetY, offsetZ);

            var points = structuralAnalysisModel.Nodes.ToDictionary(n => n.NodeNumber, n => new Point3D(n.X, n.Y, n.Z));

            MeshBuilder nodesMeshBuilder = new();
            MeshBuilder linesMeshBuilder = new();

            double nodeSide = 0.3;
            double lineDiam = 0.2;
            int lineThetaDiv = 18;
            foreach (var point in points.Keys)
            {
                nodesMeshBuilder.AddBox(points[point], nodeSide, nodeSide, nodeSide);
            }

            foreach (var line in structuralAnalysisModel.LineElements)
            {
                int endI = line.EndI;
                int endJ = line.EndJ;
                if ((points.TryGetValue(endI, out var endIpoint)) && (points.TryGetValue(endJ, out var endJpoint)))
                {
                    linesMeshBuilder.AddCylinder(endIpoint, endJpoint, lineDiam, lineThetaDiv);
                }

            }

            ModelVisual3D nodesMvisual = new();
            ModelVisual3D linesMvisual = new();
            MeshGeometry3D nodesMeshGeometry = nodesMeshBuilder.ToMesh();
            MeshGeometry3D linesMeshGeometry = linesMeshBuilder.ToMesh();

            DiffuseMaterial linesMat = new()
            {
                Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 0, 255))
            };

            DiffuseMaterial nodesMat = new()
            {
                Brush = new SolidColorBrush(System.Windows.Media.Colors.Yellow)
            };

            XbimPoint3D graphicalOffset = VM.DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            Transform3D transform = new TranslateTransform3D(-graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z);

            GeometryModel3D nodesGeom = new()
            {
                Material = nodesMat,
                Transform = transform,
                Geometry = nodesMeshGeometry
            };

            GeometryModel3D linesGeom = new()
            {
                Material = linesMat,
                Transform = transform,
                Geometry = linesMeshGeometry
            };

            nodesMvisual.Content = nodesGeom;
            linesMvisual.Content = linesGeom;            
            return new StructuralAnalysisVisual { StructuralAnalysisModel=structuralAnalysisModel, NodesVisual=nodesMvisual, LinesVisual=linesMvisual };
        }

        public static IEnumerable<TextOverlay> GetStructuralAnalysisNodeTags(StructuralAnalysisModel structuralAnalysisModel)
        {
            var textStyle = new TextOverlayStyle();
            return structuralAnalysisModel.Nodes.Select(n => new TextOverlay($"{n.NodeNumber}", new XbimPoint3D(n.X, n.Y, n.Z), textStyle));
        }

        //public static IEnumerable<TextOverlay> GetStructuralAnalysisNodeTags(StructuralAnalysisModel structuralAnalysisModel)
        //{
        //    var textStyle = new TextOverlayStyle();
        //    return structuralAnalysisModel.Nodes.Select(n => new TextOverlay($"{n.NodeNumber}", new XbimPoint3D(n.X, n.Y, n.Z), textStyle));
        //}

        //private static Func<Node, bool> FilterNodesHigherThanItem(double zcoord) => node => node.Z >= zcoord;

        //public static IEnumerable<InventoryItem> AddClosesNodeNumber(IEnumerable<InventoryItem> items, StructuralAnalysisModel structModel)
        //{
        //    IEnumerable<InventoryItem> newItems = items.ToArray();
        //    foreach (InventoryItem item in newItems)
        //    {
        //        item.NodeNumber = GetItemClosestNodeNumber(item, structModel, FilterNodesHigherThanItem(item.Zcoord));
        //    }
        //    return newItems;
        //}

        //private static int GetItemClosestNodeNumber(InventoryItem item, StructuralAnalysisModel structModel, Func<Node, bool> nodeFilter)
        //{
        //    Dictionary<int, double> distance = ItemDistanceToNodesDict(item, structModel, nodeFilter);
        //    if (distance is not null && distance.Values.Count > 0)
        //    {
        //        double minDistance = distance.Values.Min();
        //        return distance.FirstOrDefault(nodeNumb => nodeNumb.Value == minDistance).Key;
        //    }
        //    else
        //    {
        //        return int.MinValue;
        //    }
        //}

        //private static Dictionary<int, double> ItemDistanceToNodesDict(InventoryItem item, StructuralAnalysisModel structModel, Func<Node, bool> nodeFilter)
        //    => structModel.Nodes.Where(nodeFilter)
        //                        .ToDictionary(n => n.NodeNumber, n => ItemNodeDistance(item, n));

        //private static double ItemNodeDistance(InventoryItem item, Node node)
        //    => Math.Sqrt(Math.Pow(item.Xcoord - node.X, 2) +
        //                 Math.Pow(item.Ycoord - node.Y, 2) +
        //                 Math.Pow(item.Zcoord - node.Z, 2));
    }

    public class StructuralAnalysisVisual
    {
        public StructuralAnalysisModel StructuralAnalysisModel { get; set; }
        public ModelVisual3D NodesVisual { get; set; }
        public ModelVisual3D LinesVisual { get; set; }
    }
}
