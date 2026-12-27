using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using Xbim.Common;
using Xbim.Common.Geometry;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;
//using static MyIfcMethodsLibrary.ModelGeometryScan;

namespace IfcMethodsLibrary
{
    public static class ExtrudedElements
    {
        /// <summary>
        /// Function returns a sequence with all the IfcElements with a 3D representation.
        /// If the element is an IfcExtrudedAreaSolid with an IfcRectangularProfileDef, it gives also the length and thickness of the cross-section, and the portions of the length along global X and Y directions.
        /// </summary>
        /// <param name="model">IfcStore instance</param>
        /// <returns>Sequence of (IfcElement, list of numbers)</returns>
        //TODO: This does not consider the orientation that a mapped item can have, possibly giving the wrong orientation.
        //Need to use the cartesian operation that comes with mapped items.
        //TODO: Some wall elements might have an arbitrary polygon defining their cross-section,
        //even though they are essentially rectangular. this happens when walls meeting at non rectangular angles
        //are exported from revit.
        //Need to write a function that finds the largest segment of the polygon and identify it as the length, with its orientation.
        public static IEnumerable<(IIfcElement Element, BoundingBoxGeometry BoundingBox)> Get3DRepresentationPlanBounds(this IfcStore model)
        {
            var productsAndSolidModels = ModelGeometryScan.ParametricIfcGeometryInModel(model);
            var elementsAndExtrudedRectangles = productsAndSolidModels
                                                    .Where(IsExtrudedRectangle)
                                                    .Select(GetRectangleBounds);
            var otherSolids = productsAndSolidModels
                                .Where(er => !er.IsExtrudedRectangle());

            IEnumerable<(IIfcElement, BoundingBoxGeometry)> elementsAndOtherSolids;
            IEnumerable<(IIfcElement, BoundingBoxGeometry)> curtainWallsAndPlates;
            IEnumerable<(IIfcElement, BoundingBoxGeometry)> correctedWalls;
            var curtainWalls = model.Instances.OfType<IIfcCurtainWall>();

            //If representation is not an extruded area solid with rectangular profile
            //we use the geometry created for visualization, if it exists
            //TODO: the bounding boxes do not account for global position and rotation of the shape!!
            using (var geom = model.GeometryStore.BeginRead())
            {
                var shapesDict = geom.ShapeInstances
                                        .GroupBy(s => s.IfcProductLabel)
                                        .ToDictionary(group => group.Key, group => group.ToList());

                elementsAndOtherSolids = otherSolids
                                            .Select(er => ElementGeometry.GetShapeInstanceBounds(er, shapesDict));

                //Curtain walls are treated differently because they are an assembly
                //They are not in the first enumerable because they do not have a 3D representation directly
                //associated to the semantic entity IfcCurtainWall.
                curtainWallsAndPlates = curtainWalls
                                            .Select(cw => ElementGeometry.GetCurtainWallBounds(cw, shapesDict));
                //NOTE: this is a quick and dirty solution to quickly get the height of
                //walls. I should armonize this later.
                correctedWalls = elementsAndExtrudedRectangles
                                                        .Where(e => ElementGeometry.IsWall(e.Element));
                                                        //.Select(er => ElementGeometry.AddLengthZFromShapeInstance(er, shapesDict));
            }
            return elementsAndExtrudedRectangles
                                    .Where(e => !e.Element.IsWall() && !e.Element.IsCurtainWall())
                                    .Concat(correctedWalls)
                                    //.Concat(elementsAndOtherSolids)
                                    .Concat(curtainWallsAndPlates);
        }

        static bool IsExtrudedRectangle(this ModelGeometryScan.ElementRepresentation e)
            => e.RepresentationItem is IIfcExtrudedAreaSolid extrudedAreaSolid
                && extrudedAreaSolid.SweptArea is IIfcRectangleProfileDef;

        static (IIfcElement Element, BoundingBoxGeometry BoundingBox) GetRectangleBounds(this ModelGeometryScan.ElementRepresentation e)
        {
            double Lx, Ly, thickness, length;
            var extrudedAreaSolid = e.RepresentationItem as IIfcExtrudedAreaSolid;
            if (extrudedAreaSolid is not null)
            {
                var coordinates = HelperCoordinates.GetRectProfileGlobalCoordinates(e.Element, extrudedAreaSolid);
                var coords_1 = coordinates[0];
                var coords_2 = coordinates[1];
                //var coords_3 = coordinates[2];
                var coords_4 = coordinates[3];
                double dx14 = coords_1[0] - coords_4[0];
                double dy14 = coords_1[1] - coords_4[1];
                double dx12 = coords_1[0] - coords_2[0];
                double dy12 = coords_1[1] - coords_2[1];
                double side14 = Math.Sqrt(Math.Pow(dx14, 2) + Math.Pow(dy14, 2));
                double side12 = Math.Sqrt(Math.Pow(dx12, 2) + Math.Pow(dy12, 2));
                length = Math.Max(side14, side12);
                thickness = Math.Min(side14, side12);
                double costheta = side14 > side12
                                ? Math.Abs(dx14) / side14
                                : Math.Abs(dx12) / side12;
                Lx = length * Math.Pow(costheta, 2);
                Ly = length * (1 - Math.Pow(costheta, 2));
                //return (e.Element, new List<double> { length, thickness, Lx, Ly });
                return (e.Element, new BoundingBoxGeometry
                {
                    Xcg = -1,
                    Ycg = -1,
                    Zcg = -1,
                    LengthX = Lx,
                    LengthY = Ly,
                    LengthZ = -1
                });
            }
            else
            {
                return (e.Element, new BoundingBoxGeometry
                {
                    Xcg = -1,
                    Ycg = -1,
                    Zcg = -1,
                    LengthX = -1,
                    LengthY = -1,
                    LengthZ = -1
                });
            }
        }
                       

    }
}
