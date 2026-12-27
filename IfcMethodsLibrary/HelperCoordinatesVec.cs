using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Xbim.Common.Geometry;
using Xbim.Ifc4.Interfaces;

namespace IfcMethodsLibrary
{
    public class HelperCoordinatesVec
    {
        #region MethodsForCoordinateTransformation

        //TODO: Function to return the CM or any point in a given 3D representation. It's not that easy because only the swept area solid has the "Position" atribute. I'd have to learn more about the other types of representations.

        /// <summary>
        /// A function to get the coordinates of the four vertices defining a rectangle profile, with respect to the solid element placement.
        /// </summary>
        /// <param name="profile">Rectangular cross section defining an extrusion.</param>
        /// <returns>A list with the x and y coordinates as nested lists.</returns>
        public static List<double[]> GetProfileCoordinates(IIfcRectangleProfileDef profile)
        {
            // Order of vertices
            // (4)-------------------(3)
            //  |                     |
            //  |                     |
            // (1)-------------------(2)
            double xdim = profile.XDim;
            double ydim = profile.YDim;
            
            double[] xs = new double[] { -xdim / 2, xdim / 2, xdim / 2, -xdim / 2 };
            double[] ys = new double[] { -ydim / 2, -ydim / 2, ydim / 2, ydim / 2 };
            //int numVer = xs.Length; //4 vertices

            double x0 = profile.Position.Location.Coordinates[0];
            double y0 = profile.Position.Location.Coordinates[1];
            XbimVector3D p1 = profile.Position.P[0];
            XbimVector3D p2 = profile.Position.P[1];

            //double[] xt = new double[numVer];
            //double[] yt = new double[numVer];
            //for (int i = 0; i < numVer; i++)
            //{
            //    xt[i] = x0 + xs[i] * p1.X + ys[i] * p2.X;
            //    yt[i] = y0 + xs[i] * p1.Y + ys[i] * p2.Y;
            //}

            var xt = xs.Zip(ys, (xsi, ysi) => x0 + xsi * p1.X + ysi * p2.X);
            var yt = xs.Zip(ys, (xsi, ysi) => y0 + xsi * p1.Y + ysi * p2.Y);

            return new List<double[]> { xt.ToArray(), yt.ToArray() };
        }
        /// <summary>
        /// Function to transform the coordinates of the section of an extruded area solid into the coordinate system defined by the solid. It can only be used with a rectangular section.
        /// </summary>
        /// <param name="solid"></param>
        /// <returns>A list with 3 nested lists, with the x, y, and z coordinates of the vertices of the rectangle section of the solid.</returns>
        public static List<double[]> GetExtrudedAreaProfileCoordinates(IIfcExtrudedAreaSolid solid)
        {//TODO: adapt the remaining functions to use array and Zip method            

            List<double[]> output;

            if (solid.SweptArea is IIfcRectangleProfileDef rectangle)
            {
                var localCoordinates = GetProfileCoordinates(rectangle);
                double[] xs = localCoordinates[0];
                double[] ys = localCoordinates[1];
                double[] zs = new double[] { 0, 0, 0, 0 };

                XbimVector3D p1 = solid.Position.P[0];
                XbimVector3D p2 = solid.Position.P[1];
                XbimVector3D p3 = solid.Position.P[2];

                double x0 = solid.Position.Location.Coordinates[0];
                double y0 = solid.Position.Location.Coordinates[1];
                double z0 = solid.Position.Location.Coordinates[2];

                //double[] xt = new double[xs.Length];
                //double[] yt = new double[xs.Length];
                //double[] zt = new double[xs.Length];

                //for (int i = 0; i < xs.Length; i++)
                //{
                //    xt[i] = x0 + xs[i] * p1.X + ys[i] * p2.X + zs[i] * p3.X;
                //    yt[i] = y0 + xs[i] * p1.Y + ys[i] * p2.Y + zs[i] * p3.Y;
                //    zt[i] = z0 + xs[i] * p1.Z + ys[i] * p2.Z + zs[i] * p3.Z;
                //}
                var xt = xs.Zip(ys, (xsi, ysi) => x0 + xsi * p1.X + ysi * p2.X).Zip(zs, (xti, zsi) => xti + zsi * p3.X);
                var yt = xs.Zip(ys, (xsi, ysi) => y0 + xsi * p1.Y + ysi * p2.Y).Zip(zs, (xti, zsi) => xti + zsi * p3.Y);         
                var zt = xs.Zip(ys, (xsi, ysi) => z0 + xsi * p1.Z + ysi * p2.Z).Zip(zs, (xti, zsi) => xti + zsi * p3.Z);

                output = new List<double[]> { xt.ToArray(), yt.ToArray(), zt.ToArray() };
            }
            else
            {
                double[] dummy = new double[] { 0, 0, 0, 0 };
                output = new List<double[]> { dummy, dummy, dummy };
            }

            return output;
        }
        /// <summary>
        /// Function to transform the coordinates of a point to global coordinates.
        /// </summary>
        /// <param name="product">IfcProduct or derived object.</param>
        /// <param name="coords1">Coordinates of a point referred to the local coordinate system defined by "product".</param>
        /// <returns>Return the coordinates referred to global or world coordinates.</returns>
        public static double[] GetTransformedCoordinates(IIfcProduct product, double[] coords1)
        {
            // Initialize reference placement and relative placement from the product.
            var objectPlacement = product.ObjectPlacement as IIfcLocalPlacement;
            var relativePlacement = objectPlacement.RelativePlacement as IIfcAxis2Placement3D;

            // In this list I will store the chain of relative placement objects starting from the ones directly associated with the product.            
            List<IIfcAxis2Placement3D> chainOfRelPlacements = new List<IIfcAxis2Placement3D>();

            // Loop to find all the chain of placements up to a placement that is not relative to any placement object.
            //TODO: USe TakeWhile Extension method on IEnumerable
            while (objectPlacement.PlacementRelTo != null)
            {
                chainOfRelPlacements.Add(relativePlacement);
                objectPlacement = objectPlacement.PlacementRelTo as IIfcLocalPlacement;
                relativePlacement = objectPlacement.RelativePlacement as IIfcAxis2Placement3D;
            }
            chainOfRelPlacements.Add(objectPlacement.RelativePlacement as IIfcAxis2Placement3D);

            //List<double> coords = new List<double>(coords1);

            //foreach (var chainedRelPlacement in chainOfRelPlacements) // Could I do this with an accumulator function and LINQ? This class needs better performance -> Parallel LINQ
            //{
            //    XbimVector3D p1 = chainedRelPlacement.P[0];
            //    XbimVector3D p2 = chainedRelPlacement.P[1];
            //    XbimVector3D p3 = chainedRelPlacement.P[2];

            //    double x0 = chainedRelPlacement.Location.Coordinates[0];
            //    double y0 = chainedRelPlacement.Location.Coordinates[1];
            //    double z0 = chainedRelPlacement.Location.Coordinates[2];

            //    coords[0] = x0 + coords1[0] * p1.X + coords1[1] * p2.X + coords1[2] * p3.X;
            //    coords[1] = y0 + coords1[0] * p1.Y + coords1[1] * p2.Y + coords1[2] * p3.Y;
            //    coords[2] = z0 + coords1[0] * p1.Z + coords1[1] * p2.Z + coords1[2] * p3.Z;

            //    coords1 = new List<double>(coords);
            //}
            //Here the output is {{x's}, {y's}, {z's}}

            //var coords2 = chainOfRelPlacements.Aggregate(coords1, TransformCoordinates);
            return chainOfRelPlacements.Aggregate(coords1, TransformCoordinates);
        }

        /// <summary>
        /// Return the coordinates of the vertices of the solid's rectangle profile in world coordinates.
        /// </summary>
        /// <param name="product">Ifc product instance.</param>
        /// <param name="solid">Solid shape representation of product.</param>
        /// <returns>A list of lists, where each item is a list with the x, y, and z coordinates of each vertex.</returns>
        public static List<double[]> GetRectProfileGlobalCoordinates(IIfcProduct product, IIfcExtrudedAreaSolid solid)
        {
            //Coordinates of the four vertices of the rectangle profile referred to the extruded area solid local coordinates.
            List<double[]> localCoords = GetExtrudedAreaProfileCoordinates(solid);

            List<double[]> coords = new List<double[]>();
            double[] auxCoords = new double[] { 0, 0, 0 };

            for (int i = 0; i < localCoords[0].Length; i++)
            {
                auxCoords[0] = localCoords[0][i];
                auxCoords[1] = localCoords[1][i];
                auxCoords[2] = localCoords[2][i];
                coords.Add(GetTransformedCoordinates(product, auxCoords));
            }
            //Here the output is different from the previous functions, is {{x,y,z}_1, {x,y,z}_2,...}
            //TODO: USE THE SAME CONVENTION IN ALL THE FUNCTIONS
            return coords;
        }
        #endregion

        /// <summary>
        /// Return the given coordinates but referenced to the given placement object.
        /// </summary>
        readonly static Func<double[], IIfcAxis2Placement3D, double[]> TransformCoordinates = (coords, reference) =>
        {
            //XbimVector3D p1 = reference.P[0];
            //XbimVector3D p2 = reference.P[1];
            //XbimVector3D p3 = reference.P[2];
            //double p1X = reference.P[0].X;
            //double p1Y = reference.P[0].Y;
            //double p1Z = reference.P[0].Z;
            //double p2X = reference.P[1].X;
            //double p2Y = reference.P[1].Y;
            //double p2Z = reference.P[1].Z;
            //double p3X = reference.P[2].X;
            //double p3Y = reference.P[2].Y;
            //double p3Z = reference.P[2].Z;
            //double coords0 = coords[0];
            //double coords1 = coords[1];
            //double coords2 = coords[2];

            //double x0 = reference.Location.Coordinates[0];
            //double y0 = reference.Location.Coordinates[1];
            //double z0 = reference.Location.Coordinates[2];
            //TODO: use some sort of matrix multiplication for this
            return new double[]
            {
                //reference.Location.Coordinates[0] + coords[0] * p1.X + coords[1] * p2.X + coords[2] * p3.X,
                //reference.Location.Coordinates[1] + coords[0] * p1.Y + coords[1] * p2.Y + coords[2] * p3.Y,
                //reference.Location.Coordinates[2] + coords[0] * p1.Z + coords[1] * p2.Z + coords[2] * p3.Z
                //reference.Location.Coordinates[0] + coords0 * p1X + coords1 * p2X + coords2 * p3X,
                //reference.Location.Coordinates[1] + coords0 * p1Y + coords1 * p2Y + coords2 * p3Y,
                //reference.Location.Coordinates[2] + coords0 * p1Z + coords1 * p2Z + coords2 * p3Z
                reference.Location.Coordinates[0] + coords[0] * reference.P[0].X + coords[1] * reference.P[1].X + coords[2] * reference.P[2].X,
                reference.Location.Coordinates[1] + coords[0] * reference.P[0].Y + coords[1] * reference.P[1].Y + coords[2] * reference.P[2].Y,
                reference.Location.Coordinates[2] + coords[0] * reference.P[0].Z + coords[1] * reference.P[1].Z + coords[2] * reference.P[2].Z
            };
            //Do something like below and see if it's faster
            //var xt = xs.Zip(ys, (xsi, ysi) => x0 + xsi * p1.X + ysi * p2.X).Zip(zs, (xti, zsi) => xti + zsi * p3.X) as double[];
            //var yt = xs.Zip(ys, (xsi, ysi) => y0 + xsi * p1.Y + ysi * p2.Y).Zip(zs, (xti, zsi) => xti + zsi * p3.Y) as double[];
            //var zt = xs.Zip(ys, (xsi, ysi) => z0 + xsi * p1.Z + ysi * p2.Z).Zip(zs, (xti, zsi) => xti + zsi * p3.Z) as double[];
        };

        //TODO: Write a function or file to manage the correspondence between IFC entities and FEMA P-58 units and other properties. It might be useful to remember how to get a type from a string: https://docs.microsoft.com/en-us/dotnet/api/system.type.gettype?view=net-6.0
    }
}
