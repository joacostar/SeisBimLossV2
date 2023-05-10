using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel
{
    public class StructuralAnalysisModel
    {
        public List<Node> Nodes { get; set; }
        public List<LineElement> LineElements { get; set; }

        public StructuralAnalysisModel(List<Node> nodesFromCsv, List<LineElement> linesFromCsv)
        {
            Nodes = nodesFromCsv;
            LineElements = linesFromCsv;
        }

        public void Transform(double offsetX, double offsetY, double offsetZ)
        {
            foreach (Node node in Nodes)
            {
                node.X += offsetX;
                node.Y += offsetY;
                node.Z += offsetZ;
            }
        }
    }

    public class Node
    {
        public int NodeNumber { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

    public class LineElement
    {
        public int ElementNumber { get; set; }
        public int EndI { get; set; }
        public int EndJ { get; set; }
    }

    public class NodeResponse
    {
        public Node Node { get; set; }
        public NodeResponseType ResponseType { get; set; }
        public ResponseDirection Direction { get; set; }
        public double Magnitude { get; set; }
    }

    public enum NodeResponseType
    {
        Displacement,
        Velocity,
        Acceleration
    }

    public enum ResponseDirection
    {
        X,
        Y,
        Z,
        RX,
        RY,
        RZ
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
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                nodesFromCsv = csv.GetRecords<Node>().ToList();
            }

            using (var reader = new StreamReader(ElementsFileAddress))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                linesFromCsv = csv.GetRecords<LineElement>().ToList();
            }

            return new StructuralAnalysisModel(nodesFromCsv, linesFromCsv);
        }
    }
}
