//https://www.codeproject.com/Articles/33893/WPF-Creation-of-Text-Labels-for-3D-Scene

using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace InventoryCreator.PerformanceModel
{
    public class TextTag3D
    {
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
    }
}
