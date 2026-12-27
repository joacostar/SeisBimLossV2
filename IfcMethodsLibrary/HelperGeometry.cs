using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Common.Geometry;
using Xbim.Ifc4.Interfaces;
using Xbim.Tessellator;

namespace IfcMethodsLibrary
{
    public class HelperGeometry
    {
        public static List<double> ComputeFaceArea(IIfcFace face)
        {
            List<double> areas = new List<double>();

            IEnumerable<IIfcFaceOuterBound> bounds = face.Bounds.Cast<IIfcFaceOuterBound>();

            foreach (IIfcFaceOuterBound bound in bounds)
            {
                if (bound.Bound is IIfcPolyLoop polyLoop)
                {
                    IEnumerable<IIfcCartesianPoint> cartesianPoints = polyLoop.Polygon;

                    List<XbimVector3D> vectors = 
                        cartesianPoints.Select(
                        p => new XbimVector3D (
                            (double)(p.Coordinates[0].Value),
                            (double)(p.Coordinates[1].Value),
                            (double)(p.Coordinates[2].Value)))
                        .ToList();

                    double area = 0;

                    for (int i = 0; i < vectors.Count - 1; i++)
                    {
                        area += 1/2 * (vectors[i].CrossProduct(vectors[i + 1])).Length;
                    }
                    area += 1 / 2 * (vectors.Last().CrossProduct(vectors[0])).Length;
                    areas.Add(area);
                }
            }
            return areas;
        }
    }
}
