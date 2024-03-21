//https://www.codeproject.com/Articles/33893/WPF-Creation-of-Text-Labels-for-3D-Scene

using System.Collections.Generic;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Xbim.Common.Geometry;
using Xbim.Presentation;
using System.Linq;
using InventoryCreator.PerformanceModel.InventoryClasses;

namespace InventoryCreator.PerformanceModel
{
    public class TextTag3D
    {
        public static readonly Vector3D GlobalX = new(1, 0, 0);
        public static readonly Vector3D GlobalY = new(0, 1, 0);
        public static readonly Vector3D GlobalZ = new(0, 0, 1);
        public static readonly Vector3D GlobalZneg = new(0, 0, -1);

        /// <summary> 
        /// Creates a ModelVisual3D containing a text label. 
        /// </summary> 
        /// <param name="text">The string to be drawn</param>
        /// <param name="textColor">The color of the text.</param> 
        /// <param name="isDoubleSided">Visible from both sides?</param> 
        /// <param name="height">Height of the characters</param> 
        /// <param name="basePoint">The base point of the label</param> 
        /// <param name="isBasePointCenterPoint">if set to <c>true</c> the base point 
        /// is center point of the label.</param> 
        /// <param name="vectorOver">Horizontal direction of the label</param>  
        /// <param name="vectorUp">Vertical direction of the label</param>  
        /// <returns>Suitable for adding to your Viewport3D</returns>
        /// <remarks>Two vectors: vectorOver and vectorUp are creating the surface
        /// on which we are drawing the text. Both those vectors are used for 
        /// calculation of label size, so it is reasonable that each co-ordinate 
        /// should be 0 or 1. e.g. [1,1,0] or [1,0,1], etc...</remarks> 
        public static ModelVisual3D CreateTextLabel3D(string text, Brush textColor, bool isDoubleSided, double height, Point3D basePoint, bool isBasePointCenterPoint, Vector3D vectorOver, Vector3D vectorUp, double X, double Y, double Z)
        {
            TextBlock textblock = new(new Run(text))
            {
                Foreground = textColor, // setting the text color
                FontFamily = new FontFamily("Arial") // setting the font to be used
            };

            DiffuseMaterial mataterialWithLabel = new()
            {
                // Allows the application of a 2-D brush,
                // like a SolidColorBrush or TileBrush, to a diffusely-lit 3-D model.
                // we are creating the brush from the TextBlock
                Brush = new VisualBrush(textblock),
                AmbientColor = Colors.White,
               
            };
            //mataterialWithLabel.Freeze();


            //calculation of text width (assuming that characters are square):
            double width = text.Length * height;
            // we need to find the four corners
            // p0: the lower left corner; p1: the upper left
            // p2: the lower right; p3: the upper right
            Point3D p0 = basePoint;
            // when the base point is the center point we have to set it up in different way
            if (isBasePointCenterPoint)
                p0 = basePoint - width / 2 * vectorOver - height / 2 * vectorUp;
            Point3D p1 = p0 + vectorUp * 1 * height;
            Point3D p2 = p0 + vectorOver * width;
            Point3D p3 = p0 + vectorUp * 1 * height + vectorOver * width;
            // we are going to create object in 3D now:
            // this object will be painted using the (text) brush created before
            // the object is rectangle made of two triangles (on each side).
            MeshGeometry3D mg_RestangleIn3D = new()
            {
                Positions = new Point3DCollection
                {
                    p0, // 0
                    p1, // 1
                    p2, // 2
                    p3 // 3
                }
            };
            // when we want to see the text on both sides:
            if (isDoubleSided)
            {
                mg_RestangleIn3D.Positions.Add(p0); // 4
                mg_RestangleIn3D.Positions.Add(p1); // 5
                mg_RestangleIn3D.Positions.Add(p2); // 6
                mg_RestangleIn3D.Positions.Add(p3); // 7
            }
            mg_RestangleIn3D.TriangleIndices.Add(0);
            mg_RestangleIn3D.TriangleIndices.Add(3);
            mg_RestangleIn3D.TriangleIndices.Add(1);
            mg_RestangleIn3D.TriangleIndices.Add(0);
            mg_RestangleIn3D.TriangleIndices.Add(2);
            mg_RestangleIn3D.TriangleIndices.Add(3);
            // when we want to see the text on both sides:
            if (isDoubleSided)
            {
                mg_RestangleIn3D.TriangleIndices.Add(4);
                mg_RestangleIn3D.TriangleIndices.Add(5);
                mg_RestangleIn3D.TriangleIndices.Add(7);
                mg_RestangleIn3D.TriangleIndices.Add(4);
                mg_RestangleIn3D.TriangleIndices.Add(7);
                mg_RestangleIn3D.TriangleIndices.Add(6);
            }

            // texture coordinates must be set to
            // stretch the TextBox brush to cover
            // the full side of the 3D label.
            mg_RestangleIn3D.TextureCoordinates.Add(new Point(0, 1));
            mg_RestangleIn3D.TextureCoordinates.Add(new Point(0, 0));
            mg_RestangleIn3D.TextureCoordinates.Add(new Point(1, 1));
            mg_RestangleIn3D.TextureCoordinates.Add(new Point(1, 0));
            // when the label is double sided:
            if (isDoubleSided)
            {
                mg_RestangleIn3D.TextureCoordinates.Add(new Point(1, 1));
                mg_RestangleIn3D.TextureCoordinates.Add(new Point(1, 0));
                mg_RestangleIn3D.TextureCoordinates.Add(new Point(0, 1));
                mg_RestangleIn3D.TextureCoordinates.Add(new Point(0, 0));
            }
            
            ModelVisual3D result = new()
            {
                // we are setting the content:
                // our 3D rectangle object covered with material that is made of label 
                // (TextBox with text)
                Content = new GeometryModel3D(mg_RestangleIn3D, mataterialWithLabel)
            };
            result.Content.Transform = new TranslateTransform3D(X, Y, Z);
            return result;
        }

        public static List<ModelVisual3D> Get3DTagsAligned(XbimPoint3D graphicalOffset, Brush TagsColorBrush, List<InventoryItem?> visibleBuildingComponents, double minVerticalTextSize = 0.1, double MaxVerticalTextSize = 0.75, bool isDoubleSided = true)
        {
            var output = new List<ModelVisual3D>();

            if (visibleBuildingComponents.Count > 0)
            {
                var verticalComponents = visibleBuildingComponents.Where(InventoryItem.ItemIsVertical);
                var nonVerticalComponents = visibleBuildingComponents.Where(c => !verticalComponents.Contains(c));
                

                if (verticalComponents.Any())
                {
                    foreach (var vc in verticalComponents)
                    {
                        output.Add(
                            CreateTextLabel3D($"{vc.PerformanceGroup}",
                                TagsColorBrush,
                                isDoubleSided,
                                Math.Min(MaxVerticalTextSize, Math.Max(minVerticalTextSize, 0.125 * vc.LengthZ)),
                                new Point3D(vc.Xcoord, vc.Ycoord, vc.Zcoord + 0.501 * vc.LengthZ),
                                false,
                                vc.BBoxLongSideVector != null ? new Vector3D(vc.BBoxLongSideVector[0], vc.BBoxLongSideVector[1], vc.BBoxLongSideVector[2])
                                                              : GlobalX,
                                GlobalZ,
                                -graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z));
                    }
                }
                if (nonVerticalComponents.Any())
                {
                    double slendernessThreshold = 3;
                    foreach (var nvc in nonVerticalComponents)
                    {
                        Vector3D longSideVec = nvc.BBoxLongSideVector != null ? new Vector3D(nvc.BBoxLongSideVector[0], nvc.BBoxLongSideVector[1], nvc.BBoxLongSideVector[2])
                                                                              : GlobalX;
                        Vector3D perpSideVec = Vector3D.CrossProduct(longSideVec, GlobalZneg);

                        var vecLong = nvc.LengthX / nvc.LengthY >= slendernessThreshold || nvc.LengthY / nvc.LengthX >= slendernessThreshold ? longSideVec : GlobalX;
                        var vecShort = nvc.LengthX / nvc.LengthY >= slendernessThreshold || nvc.LengthY / nvc.LengthX >= slendernessThreshold ? perpSideVec : GlobalY;

                        output.Add(
                            CreateTextLabel3D($"{nvc.PerformanceGroup}",
                                TagsColorBrush,
                                isDoubleSided,
                                Math.Min(MaxVerticalTextSize, Math.Max(minVerticalTextSize, 0.25 * Math.Min(nvc.LengthX, nvc.LengthY))),
                                new Point3D(nvc.Xcoord, nvc.Ycoord, nvc.Zcoord + 0.501 * nvc.LengthZ),
                                false,
                                vecLong, vecShort, -graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z));
                    }
                }

            }
            return output;
        }

        //TODO: some tags are written upside down. It should be along the positive directions of the bbox
        public static List<ModelVisual3D> Get3DTagsHorizontal(XbimPoint3D graphicalOffset, Brush tagsColorBrush, List<InventoryItem?> visibleBuildingComponents, double minVerticalTextSize = 0.2, double MaxVerticalTextSize = 0.75, bool isDoubleSided = true)
        {
            var output = new List<ModelVisual3D>();

            if (visibleBuildingComponents.Count > 0)
            {
                double slendernessThreshold = 3;
                foreach (var visibleComp in visibleBuildingComponents)
                {
                    Vector3D longSideVec = visibleComp.BBoxLongSideVector != null
                        ? new Vector3D(visibleComp.BBoxLongSideVector[0], visibleComp.BBoxLongSideVector[1], visibleComp.BBoxLongSideVector[2])
                        : GlobalX;
                    Vector3D perpSideVec = Vector3D.CrossProduct(longSideVec, GlobalZneg);

                    var vecLong = visibleComp.LengthX / visibleComp.LengthY >= slendernessThreshold || visibleComp.LengthY / visibleComp.LengthX >= slendernessThreshold ? longSideVec : GlobalX;
                    var vecShort = visibleComp.LengthX / visibleComp.LengthY >= slendernessThreshold || visibleComp.LengthY / visibleComp.LengthX >= slendernessThreshold ? perpSideVec : GlobalY;

                    output.Add(
                        CreateTextLabel3D($"{visibleComp.PerformanceGroup}",
                            tagsColorBrush,
                            isDoubleSided,
                            Math.Min(MaxVerticalTextSize, Math.Max(minVerticalTextSize, 0.25 * Math.Min(visibleComp.LengthX, visibleComp.LengthY))),
                            new Point3D(visibleComp.Xcoord, visibleComp.Ycoord, visibleComp.Zcoord + 0.501 * visibleComp.LengthZ),
                            false,
                            vecLong, vecShort, -graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z));
                }

            }
            return output;
        }
    }
}
