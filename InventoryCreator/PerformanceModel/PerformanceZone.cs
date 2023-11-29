using HelixToolkit.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Xbim.Common.Geometry;

namespace InventoryCreator.PerformanceModel
{
    public class PerformanceZone
    {
        public int ZoneNumber { get; set; }
        public string ZoneDescription { get; set; } = String.Empty;
        public double Xcg { get; set; }
        public double Ycg { get; set; }
        public double Zcg { get; set; }
        public double LengthX { get; set; }
        public double LengthY { get; set; }
        public double LengthZ { get; set; }
        public List<InventoryItem> ContainedInventoryItems { get; set; } = new();

        public void AddInventoryItem(InventoryItem item)
        {
            if (ContainedInventoryItems.Contains(item))
            {
                return;
            }
            else
            {
                ContainedInventoryItems.Add(item);
            }
        }

        public void RemoveInventoryItem(InventoryItem item)
        {
            if (ContainedInventoryItems.Contains(item))
            {
                ContainedInventoryItems.Remove(item);
            }
            else
            {
                return;
            }
        }

        public void AddInventoryItems(List<InventoryItem> items)
        {
            foreach (InventoryItem item in items.Where(i => IsItemWithinPerformanceZone(i, this)))
            {
                AddInventoryItem(item);
            }
        }

        public static bool IsItemWithinPerformanceZone(InventoryItem item, PerformanceZone zone)
        {
            return ((item.Xcoord <= zone.Xcg + zone.LengthX / 2) && (item.Xcoord >= zone.Xcg - zone.LengthX / 2))
                && ((item.Ycoord <= zone.Ycg + zone.LengthY / 2) && (item.Ycoord >= zone.Ycg - zone.LengthY / 2))
                && ((item.Zcoord <= zone.Zcg + zone.LengthZ / 2) && (item.Zcoord >= zone.Zcg - zone.LengthZ / 2));
        }


    }

    public class PerformanceZoneVisual
    {
        public PerformanceZone PerformanceZone { get; set; }
        public Rect3D Rectangle3D { get; set; }
        public ModelVisual3D? Rectangle3DVisual { get; set; }

        public PerformanceZoneVisual(PerformanceZone pZ)
        {
            PerformanceZone = pZ;
            Rectangle3D = new Rect3D(pZ.Xcg, pZ.Ycg, pZ.Zcg, pZ.LengthX, pZ.LengthY, pZ.LengthZ);
        }

        public static ModelVisual3D MakeRectangle3DVisual(Rect3D rect, XbimPoint3D graphicalOffset)
        {
            MeshBuilder boxMeshBuilder = new();
            boxMeshBuilder.AddBox(rect);

            ModelVisual3D boxVisual = new();
            
            MeshGeometry3D boxMeshGeometry = boxMeshBuilder.ToMesh();            

            DiffuseMaterial boxMat = new()
            {
                Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 0, 255))
            };

            Transform3D transform = new TranslateTransform3D(-graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z);

            GeometryModel3D boxGeom = new()
            {
                Material = boxMat,
                Transform = transform,
                Geometry = boxMeshGeometry
            };

            boxVisual.Content = boxGeom;

            return boxVisual;
            
        }
    }
}
