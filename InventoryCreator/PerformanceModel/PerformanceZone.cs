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
        public double LowerYbound { get; set; }
        public double UpperYbound { get; set; }
        public double LeftXbound { get; set; }
        public double RightXbound { get; set; }
        public Color ZoneColour { get; set; }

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

        public void RecomputeXBounds()
        {
            LeftXbound = Xcg - LengthX / 2;
            RightXbound = Xcg + LengthX / 2;
        }

        public void RecomputeYBounds()
        {
            LowerYbound = Ycg - LengthY / 2;
            UpperYbound = Ycg + LengthY / 2;
        }

        public void ModifyLengthX(double lengthX)
        {
            LengthX = lengthX;
            RecomputeXBounds();
        }

        public void ModifyLengthY(double lengthY)
        {
            LengthY = lengthY;
            RecomputeYBounds();
        }

        public void ModifyXcg(double xcg)
        {
            Xcg = xcg;
            RecomputeXBounds();
        }

        public void ModifyYcg(double ycg)
        {
            Ycg = ycg;
            RecomputeYBounds();
        }

        public void ModifyLeftXBound(double leftXbound)
        {
            Xcg = (RightXbound - leftXbound) / 2;
        }

        public void ModifyRightXBound(double rightXbound)
        {
            Xcg = (rightXbound - LeftXbound) / 2;
        }

        public void ModifyLowerYBound(double lowerYbound)
        {
            Ycg = (UpperYbound - lowerYbound) / 2;
        }

        public void ModifyUpperYBound(double upperYbound)
        {
            Ycg = (upperYbound - LowerYbound) / 2;
        }

        public void ModifyDimensions(PerformanceZoneDimension dim, double newValue)
        {
            switch (dim)
            {
                case PerformanceZoneDimension.LengthX:
                    ModifyLengthX(newValue);
                    break;
                case PerformanceZoneDimension.LengthY:
                    ModifyLengthY(newValue);
                    break;
                case PerformanceZoneDimension.Xcg:
                    ModifyXcg(newValue);
                    break;
                case PerformanceZoneDimension.Ycg:
                    ModifyYcg(newValue);
                    break;
                case PerformanceZoneDimension.LowerYBound:
                    ModifyLowerYBound(newValue);
                    break;
                case PerformanceZoneDimension.UpperYBound:
                    ModifyUpperYBound(newValue);
                    break;
                case PerformanceZoneDimension.LeftXBound:
                    ModifyLeftXBound(newValue);
                    break;
                case PerformanceZoneDimension.RightXBound:
                    ModifyRightXBound(newValue);
                    break;
                default: return;
            }
        }

        public static bool IsItemWithinPerformanceZone(InventoryItem item, PerformanceZone zone)
        {
            return ((item.Xcoord <= zone.Xcg + zone.LengthX / 2) && (item.Xcoord >= zone.Xcg - zone.LengthX / 2))
                && ((item.Ycoord <= zone.Ycg + zone.LengthY / 2) && (item.Ycoord >= zone.Ycg - zone.LengthY / 2))
                && ((item.Zcoord <= zone.Zcg + zone.LengthZ / 2) && (item.Zcoord >= zone.Zcg - zone.LengthZ / 2));
        }


    }

    public enum PerformanceZoneDimension
    {
        Xcg,
        Ycg,
        Zcg,
        LengthX,
        LengthY,
        LengthZ,
        LowerYBound,
        UpperYBound,
        LeftXBound,
        RightXBound,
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
