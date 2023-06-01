using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Markup;

namespace InventoryCreator.PerformanceModel.StructuralAnalysis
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
            var offsetNodes = Utils.OffsetNodes(Nodes, offsetX, offsetY, offsetZ);
            Nodes.Clear();
            Nodes.AddRange(offsetNodes);
        }

        public Node? GetNodeById(int id)
        {
            var matchingNodes = Nodes.Where(n => n.NodeNumber == id);
            return matchingNodes.Any() ? matchingNodes.FirstOrDefault() : null;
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
            StoreyNodes = nodes;
        }
    }


    public class Node : IStructureLocation
    {
        public int NodeNumber { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public bool HasResponse { get; set; } = false;
        public bool HasDrift { get; set; } = false;
        public Node() { }
        public Node(int numb, double x, double y, double z)
        {
            NodeNumber = numb;
            X = x;
            Y = y;
            Z = z;
        }

        public double Distance(IStructureLocation otherLocation)
            => Utils.LocationDistance(this, otherLocation);
    }


    public class LineElement
    {
        public int ElementNumber { get; set; }
        public int EndI { get; set; }
        public int EndJ { get; set; }
    }

    
}
