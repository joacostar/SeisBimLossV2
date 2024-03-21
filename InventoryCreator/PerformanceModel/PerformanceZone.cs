using HelixToolkit.Wpf;
using InventoryCreator.PerformanceModel.InventoryClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Xbim.Common.Geometry;

namespace InventoryCreator.PerformanceModel
{
    public class PerformanceZone : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public int ZoneNumber { get; set; }
        public string ZoneDescription { get; set; } = String.Empty;

        private double _xcg;
        public double Xcg
        {
            get { return _xcg; }
            set
            {
                if (_xcg != value)
                {
                    _xcg = value;
                    RecomputeXBounds();
                    OnPropertyChanged();
                }                
            }
        }

        private double _ycg;
        public double Ycg
        {
            get { return _ycg; }
            set
            {
                if (_ycg != value)
                {
                    _ycg = value;
                    RecomputeYBounds();
                    OnPropertyChanged();
                }                
            }
        }

        private double _zcg;
        public double Zcg
        {
            get { return _zcg; }
            set
            {
                if (_zcg != value)
                {
                    _zcg = value;
                    RecomputeZBounds();
                    OnPropertyChanged();
                }                
            }
        }

        private double _lengthX;
        public double LengthX
        {
            get { return _lengthX; }
            set
            {
                if (_lengthX != value)
                {
                    _lengthX = value;
                    RecomputeXBounds();
                    OnPropertyChanged();
                }                
            }
        }

        private double _lengthY;
        public double LengthY
        {
            get { return _lengthY; }
            set
            {
                if (_lengthY != value)
                {
                    _lengthY = value;
                    RecomputeYBounds();
                    OnPropertyChanged();
                }                
            }
        }

        private double _lengthZ;
        public double LengthZ
        {
            get { return _lengthZ; }
            set
            {
                if (_lengthZ != value)
                {
                    _lengthZ = value;
                    RecomputeZBounds();
                    OnPropertyChanged();
                }                
            }
        }

        private double _lowerYbound;
        public double LowerYbound
        {
            get { return _lowerYbound; }
            set
            {
                if (_lowerYbound != value)
                {
                    _lowerYbound = value;
                    ModifyDimensions(PerformanceZoneDimension.LowerYbound, value);
                    OnPropertyChanged();
                }                
            }
        }

        private double _upperYbound;
        public double UpperYbound
        {
            get { return _upperYbound; }
            set
            {
                if (_upperYbound != value)
                {
                    _upperYbound = value;
                    ModifyDimensions(PerformanceZoneDimension.UpperYbound, value);
                    OnPropertyChanged();
                }                
            }
        }

        private double _leftXbound;
        public double LeftXbound
        {
            get { return _leftXbound; }
            set
            {
                if (_leftXbound != value)
                {
                    _leftXbound = value;
                    ModifyDimensions(PerformanceZoneDimension.LeftXbound, value);
                    OnPropertyChanged();
                }                
            }
        }

        private double _rightXbound;
        public double RightXbound
        {
            get { return _rightXbound; }
            set
            {
                if (_rightXbound != value)
                {
                    _rightXbound = value;
                    ModifyDimensions(PerformanceZoneDimension.RightXbound, value);
                    OnPropertyChanged();
                }                
            }
        }

        private double _bottomZbound;
        public double BottomZbound
        {
            get { return _bottomZbound; }
            set
            {
                if (_bottomZbound != value)
                {
                    _bottomZbound = value;
                    ModifyDimensions(PerformanceZoneDimension.BottomZbound, value);
                    OnPropertyChanged();
                }                
            }
        }

        private double _topZbound;
        public double TopZbound
        {
            get { return _topZbound; }
            set
            {
                if (_topZbound != value)
                {
                    _topZbound = value;
                    ModifyDimensions(PerformanceZoneDimension.TopZbound, value);
                    OnPropertyChanged();
                }                
            }
        }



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
            _leftXbound = _xcg - _lengthX / 2;
            _rightXbound = _xcg + _lengthX / 2;
            OnPropertyChanged(nameof(LeftXbound));
            OnPropertyChanged(nameof(RightXbound));
        }

        public void RecomputeYBounds()
        {
            _lowerYbound = _ycg - _lengthY / 2;
            _upperYbound = _ycg + _lengthY / 2;
            OnPropertyChanged(nameof(LowerYbound));
            OnPropertyChanged(nameof(UpperYbound));
        }

        public void RecomputeZBounds()
        {
            _bottomZbound = _zcg - _lengthZ / 2;
            _topZbound = _zcg + _lengthZ / 2;
            OnPropertyChanged(nameof(BottomZbound));
            OnPropertyChanged(nameof(TopZbound));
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

        public void ModifyLengthZ(double lengthZ)
        {
            LengthZ = lengthZ;
            RecomputeZBounds();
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

        public void ModifyZcg(double zcg)
        {
            Zcg = zcg;
            RecomputeZBounds();
        }

        public void ModifyLeftXBound(double leftXbound)
        {
            _lengthX = RightXbound - leftXbound;
            _xcg = leftXbound + _lengthX / 2;
            OnPropertyChanged(nameof(Xcg));
            OnPropertyChanged(nameof(LengthX));
        }

        public void ModifyRightXBound(double rightXbound)
        {
            _lengthX = rightXbound - LeftXbound;
            _xcg = LeftXbound + _lengthX / 2;            
            OnPropertyChanged(nameof(Xcg));
            OnPropertyChanged(nameof(LengthX));
        }

        public void ModifyLowerYBound(double lowerYbound)
        {
            _lengthY = UpperYbound - lowerYbound;
            _ycg = lowerYbound + _lengthY / 2;
            OnPropertyChanged(nameof(Ycg));
            OnPropertyChanged(nameof(LengthY));
        }

        public void ModifyUpperYBound(double upperYbound)
        {
            _lengthY = upperYbound - LowerYbound;
            _ycg = LowerYbound + _lengthY / 2;
            OnPropertyChanged(nameof(Ycg));
            OnPropertyChanged(nameof(LengthY));
        }

        public void ModifyBottomZBound(double bottomZbound)
        {
            _lengthZ = TopZbound - bottomZbound;
            _zcg = bottomZbound + _lengthZ / 2;
            OnPropertyChanged(nameof(Zcg));
            OnPropertyChanged(nameof(LengthZ));
        }

        public void ModifyTopZBound(double topZbound)
        {
            _lengthZ = topZbound - BottomZbound;
            _zcg = BottomZbound + _lengthZ / 2;
            OnPropertyChanged(nameof(Zcg));
            OnPropertyChanged(nameof(LengthZ));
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
                case PerformanceZoneDimension.LengthZ:
                    ModifyLengthZ(newValue);
                    break;
                case PerformanceZoneDimension.Xcg:
                    ModifyXcg(newValue);
                    break;
                case PerformanceZoneDimension.Ycg:
                    ModifyYcg(newValue);
                    break;
                case PerformanceZoneDimension.Zcg:
                    ModifyZcg(newValue);
                    break;
                case PerformanceZoneDimension.LowerYbound:
                    ModifyLowerYBound(newValue);
                    break;
                case PerformanceZoneDimension.UpperYbound:
                    ModifyUpperYBound(newValue);
                    break;
                case PerformanceZoneDimension.LeftXbound:
                    ModifyLeftXBound(newValue);
                    break;
                case PerformanceZoneDimension.RightXbound:
                    ModifyRightXBound(newValue);
                    break;
                case PerformanceZoneDimension.BottomZbound:
                    ModifyBottomZBound(newValue);
                    break;
                case PerformanceZoneDimension.TopZbound:
                    ModifyTopZBound(newValue);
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
        LowerYbound,
        UpperYbound,
        LeftXbound,
        RightXbound,
        BottomZbound,
        TopZbound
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
