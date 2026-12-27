using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Xbim.Common;
using Xbim.Common.Geometry;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace IfcMethodsLibrary
{
    public class BoundingBoxGeometry
    {
        public double Xcg { get; set; }
        public double Ycg { get; set; }
        public double Zcg { get; set; }
        public double LengthX { get; set; }
        public double LengthY { get; set; }
        public double LengthZ { get; set; }
        public double[] LengthVec { get; set; }

        //TODO: fix these to return the actual length and thickness
        public double Length => Math.Max(LengthX, LengthY);
        public double Thickness => Math.Min(LengthX, LengthY);
    }
    public static class ElementGeometry
    {
        /// <summary>
        /// Function returns a sequence with all the IfcElements with minVx 3D representation.
        /// If the element is an IfcExtrudedAreaSolid with an IfcRectangularProfileDef, it gives also the length and thickness of the cross-section, and the portions of the length along global X and Y directions.
        /// </summary>
        /// <param name="model">IfcStore instance</param>
        /// <returns>Sequence of (IfcElement, list of numbers)</returns>        
        public static IEnumerable<(IIfcElement Element, BoundingBoxGeometry BoundingBox)> Get3DRepresentationPlanBoundsGeometric(this IfcStore model)
        {
            var productsAndSolidModels = ModelGeometryScan.ParametricIfcGeometryInModel(model);

            IEnumerable<(IIfcElement, BoundingBoxGeometry)> elementsAndSolids;
            IEnumerable<(IIfcElement, BoundingBoxGeometry)> curtainWallsAndPlates;
            IEnumerable<(IIfcElement, BoundingBoxGeometry)> correctedWalls;
            var curtainWalls = model.Instances.OfType<IIfcCurtainWall>();

            //If representation is not an extruded area solid with rectangular profile
            //we use the geometry created for visualization, if it exists
            //TODO: the bounding boxes do not account for global position and rotation of the shape!!
            using (var geom = model.GeometryStore.BeginRead())
            {
                Dictionary<int, List<XbimShapeInstance>> shapesDict =
                    geom.ShapeInstances.GroupBy(s => s.IfcProductLabel)
                                       .ToDictionary(group => group.Key,
                                                     group => group.ToList());

                elementsAndSolids = productsAndSolidModels
                                            //.AsParallel()
                                            .Select(er => GetShapeInstanceBounds(er, shapesDict));

                //Curtain walls are treated differently because they are an assembly
                //They are not in 'elementsAndSolids' because they do not have minVx 3D representation directly
                //associated to the semantic entity IfcCurtainWall.
                curtainWallsAndPlates = curtainWalls
                                            //.AsParallel()
                                            .Select(cw => GetCurtainWallBounds(cw, shapesDict));
                //NOTE: this is a quick and dirty solution to quickly get the height of
                //walls. I should armonize this later.
                correctedWalls = elementsAndSolids
                                            //.AsParallel()
                                            .Where(e => IsWall(e.Item1));
                                            //.Select(er => AddLengthZFromShapeInstance(er, shapesDict));
            }
            return elementsAndSolids
                                    .Where(e => !e.Item1.IsCurtainWall())
                                    //.Concat(correctedWalls)
                                    .Concat(curtainWallsAndPlates);
        }

        public static (IIfcElement Element, BoundingBoxGeometry? BoundingBox) GetShapeInstanceBounds(this ModelGeometryScan.ElementRepresentation e, Dictionary<int, List<XbimShapeInstance>> shapesDict)
        {
            //double Lx, Ly, Lz, thickness, length;
            //List<XbimShapeInstance> shapes = shapesDict[e.Element.EntityLabel];
            shapesDict.TryGetValue(e.Element.EntityLabel, out List<XbimShapeInstance>? shapes);

            if (shapes is not null)
            {//CAUTION: These Lx and Ly are not exactly the same as those above. TODO: harmonize this using projections
                //Maybe create new properties: proportionX and proportionY
                BoundingBoxGeometry bbox =
                    (shapes.Count == 1)
                    ? GetEquivalentCentroidAndProjectionsFromSingleShape(shapes[0])
                    : GetEquivalentCentroidAndProjectionsFromShapes(shapes);

                return (e.Element, bbox);
            }
            else
            {
                return (e.Element, null);
            }
        }

        public static (IIfcElement, BoundingBoxGeometry) AddLengthZFromShapeInstance
            ((IIfcElement, BoundingBoxGeometry) productsAndSolid, Dictionary<int, List<XbimShapeInstance>> shapesDict)
        {
            var element = productsAndSolid.Item1;

            if (!IsWall(element))
            {
                return productsAndSolid;
            }
            else
            {
                var shapes = shapesDict[element.EntityLabel];

                if (shapes is not null && shapes.Count != 0)
                {//CAUTION: These Lx and Ly are not exactly the same as those above. TODO: harmonize this
                    BoundingBoxGeometry bbox;
                    if (shapesDict.Count == 1)
                    {
                        bbox = GetEquivalentCentroidAndProjectionsFromSingleShape(shapes.FirstOrDefault());
                    }
                    else
                    {
                        bbox = GetEquivalentCentroidAndProjectionsFromShapes(shapes);
                    }

                    //double Lz = bbox.LengthZ;
                    //List<double> dataList = productsAndSolid.Item2;
                    //dataList.Add(Lz);
                    return (element, bbox);
                }
                else
                {
                    return productsAndSolid;
                }
            }
        }

        public static bool IsWall(this IIfcElement element)
        => ((element is IIfcWall) || (element is IIfcWallStandardCase));

        public static bool IsCurtainWall(this IIfcElement element)
        => (element is IIfcCurtainWall);

        public static IEnumerable<IIfcPlate>? GetIfcCurtainWallPlates(this IIfcCurtainWall curtainWall)
        {
            return curtainWall.IsDecomposedBy
                              .FirstOrDefault()?
                              .RelatedObjects
                              .OfType<IIfcPlate>();
        }

        public static IIfcCurtainWall? GetIfcCurtainWallFromIfcPlate(this IIfcPlate plate)
        {
            return plate.Decomposes.FirstOrDefault()?.RelatingObject as IIfcCurtainWall;
        }

        public static IEnumerable<IIfcElement>? GetCurtainWallFromPlate(this IPersistEntity? entity)
        {
            if (entity is IIfcPlate plate)
            {
                return new List<IIfcElement> { plate.GetIfcCurtainWallFromIfcPlate() };
            }
            return null;
        }

        /// <summary>
        /// Return the X, Y, Z coordinates of minVx curtain wall's center of gravity,
        /// computed from the center of its constituents plate elements, plus the
        /// distance between min and max coordinates along X, Y, and Z axes.
        /// </summary>
        /// <param name="curtainWall"></param>
        /// <returns></returns>
        public static BoundingBoxGeometry? GetIfcCurtainWallCentroidAndProjections(this IIfcCurtainWall curtainWall, Dictionary<int, List<XbimShapeInstance>> shapesDict)
        {
            //List<XbimShapeInstance> shapes;

            var plates = curtainWall.GetIfcCurtainWallPlates();

            //List<XbimShapeInstance> plateShapes = new List<XbimShapeInstance>();

            //foreach (var plate in plates)
            //{
            //    shapes = shapesDict[plate.EntityLabel];
            //    plateShapes.Concat(shapes);
            //}
            if (plates is not null && plates.Any()) {
                var plateShapes = plates.SelectMany(p => shapesDict[p.EntityLabel]);
                return GetEquivalentCentroidAndProjectionsFromShapes(plateShapes);
            }
            return null;
        }

        /// <summary>
        /// Return the World coordinates of the centroid and the cumulative
        /// length along X, Y, and Z of a sequence of shapes, based on their bounding boxes.
        /// </summary>
        /// <param name="shapes">IEnumerable of XbimShapeInstance</param>
        /// <returns>A list of 6 doubles: 3 for the centroid coordinates, plus 3 for the lengths.</returns>
        public static BoundingBoxGeometry GetEquivalentCentroidAndProjectionsFromShapes(IEnumerable<XbimShapeInstance> shapes)
        {
            double Xmin = double.PositiveInfinity;
            double Xmax = double.NegativeInfinity;
            double Ymin = double.PositiveInfinity;
            double Ymax = double.NegativeInfinity;
            double Zmin = double.PositiveInfinity;
            double Zmax = double.NegativeInfinity;

            var vertices = shapes.Select(GetTransformedCorners);

            foreach (var (minVx, maxVx, vecLen) in vertices)
            {
                Xmin = Math.Min(Xmin, Math.Min(minVx.X, maxVx.X));
                Xmax = Math.Max(Xmax, Math.Max(minVx.X, maxVx.X));
                Ymin = Math.Min(Ymin, Math.Min(minVx.Y, maxVx.Y));
                Ymax = Math.Max(Ymax, Math.Max(minVx.Y, maxVx.Y));
                Zmin = Math.Min(Zmin, Math.Min(minVx.Z, maxVx.Z));
                Zmax = Math.Max(Zmax, Math.Max(minVx.Z, maxVx.Z));
            }

            double lengthX = Xmax - Xmin;
            double lengthY = Ymax - Ymin;
            double lengthZ = Zmax - Zmin;
            double Xcg = (Xmin + Xmax) / 2;
            double Ycg = (Ymin + Ymax) / 2;
            double Zcg = (Zmin + Zmax) / 2;

            return new BoundingBoxGeometry
            {
                Xcg = Xcg,
                Ycg = Ycg,
                Zcg = Zcg,
                LengthX = lengthX,
                LengthY = lengthY,
                LengthZ = lengthZ,
                LengthVec = [vertices.Last().VecLen.X, vertices.Last().VecLen.Y, vertices.Last().VecLen.Z]
            };
        }

        /// <summary>
        /// Return the World coordinates of the centroid and the
        /// length along X, Y, and Z of minVx shape, based on its bounding box.
        /// </summary>
        /// <param name="shape">Instance of XbimShapeInstance</param>
        /// <returns>A list of 6 doubles: 3 for the centroid coordinates, plus 3 for the lengths.</returns>
        public static BoundingBoxGeometry GetEquivalentCentroidAndProjectionsFromSingleShape(XbimShapeInstance shape)
        {
            (XbimPoint3D, XbimPoint3D, XbimVector3D) vertices = GetTransformedCorners(shape);

            XbimPoint3D a = vertices.Item1;
            XbimPoint3D b = vertices.Item2;
            XbimVector3D lengthVec = vertices.Item3;

            double Xmin = Math.Min(a.X, b.X);
            double Xmax = Math.Max(a.X, b.X);
            double Ymin = Math.Min(a.Y, b.Y);
            double Ymax = Math.Max(a.Y, b.Y);
            double Zmin = Math.Min(a.Z, b.Z);
            double Zmax = Math.Max(a.Z, b.Z);

            double lengthX = Xmax - Xmin;
            double lengthY = Ymax - Ymin;
            double lengthZ = Zmax - Zmin;
            double Xcg = (Xmin + Xmax) / 2;
            double Ycg = (Ymin + Ymax) / 2;
            double Zcg = (Zmin + Zmax) / 2;

            return new BoundingBoxGeometry
            {
                Xcg = Xcg,
                Ycg = Ycg,
                Zcg = Zcg,
                LengthX = lengthX,
                LengthY = lengthY,
                LengthZ = lengthZ,
                LengthVec = new double[] {lengthVec.X, lengthVec.Y, lengthVec.Z}
                
            };
        }

        /// <summary>
        /// Return the min and max vertices of minVx shape's bounding box in
        /// World coordinates, using the shape's transformation.
        /// </summary>
        /// <param name="shape"></param>
        /// <returns></returns>
        public static (XbimPoint3D MinVx, XbimPoint3D MaxVx, XbimVector3D VecLen) GetTransformedCorners(XbimShapeInstance shape)
        {
            XbimMatrix3D transformation = shape.Transformation;
            XbimPoint3D centroid = shape.BoundingBox.Centroid();
            double Lx = shape.BoundingBox.SizeX;
            double Ly = shape.BoundingBox.SizeY;
            double Lz = shape.BoundingBox.SizeZ;
            double Xmin = centroid.X - Lx / 2;
            double Xmax = centroid.X + Lx / 2;
            double Ymin = centroid.Y - Ly / 2;
            double Ymax = centroid.Y + Ly / 2;
            double Zmin = centroid.Z - Lz / 2;
            double Zmax = centroid.Z + Lz / 2;
            XbimPoint3D minVertex = XbimPoint3D.Multiply(new XbimPoint3D(Xmin, Ymin, Zmin), transformation);
            XbimPoint3D maxVertex = XbimPoint3D.Multiply(new XbimPoint3D(Xmax, Ymax, Zmax), transformation);
            var vec0 = XbimPoint3D.Multiply(XbimPoint3D.Zero, transformation);
            XbimVector3D lengthVec = Lx >= Ly ? XbimPoint3D.Subtract(XbimPoint3D.Multiply(new XbimPoint3D(Lx, 0, 0), transformation), vec0)
                                              : XbimPoint3D.Subtract(XbimPoint3D.Multiply(new XbimPoint3D(0, Ly, 0), transformation), vec0);

            return (minVertex, maxVertex, lengthVec);
        }

        public static (IIfcElement, BoundingBoxGeometry) GetCurtainWallBounds(IIfcCurtainWall cw, Dictionary<int, List<XbimShapeInstance>> shapesDict)
        {
            BoundingBoxGeometry bbox = GetIfcCurtainWallCentroidAndProjections(cw, shapesDict);
            //double length = Math.Max(bbox.LengthX, bbox.LengthY);
            //double thickness = Math.Min(bbox.LengthX, bbox.LengthY);
            //double Lx = bbox.LengthX;
            //double Ly = bbox.LengthY;
            //double Lz = bbox.LengthZ;
            //double Xcg = bbox.Xcg;
            //double Ycg = bbox.Ycg;
            return (cw, bbox);
        }
    }
}
