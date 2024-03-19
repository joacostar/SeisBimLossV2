using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel.Functions
{
    public static class MathFunctions
    {
        public static double Median(float[] points)
        {
            return Median(points.Select(p => (double)p).ToArray());
        }

        public static double Median(double[] points)
        {
            int N = points.Length;
            double[] sortedPoints = points.OrderBy(p => p).ToArray();
            return (N % 2 == 0) ? (sortedPoints[N / 2 - 1] + sortedPoints[N / 2]) / 2 : sortedPoints[(int)Math.Floor((double)(N / 2)) - 1];
        }

        public static double[] GeomSpace(double startX, double endX, int numPoints, double r)
        {
            int numSpaces = numPoints - 1;
            double deltaXbase;
            double[] deltaXgeom;
            if (r == 1.0)
            { //Just linspace
                deltaXbase = (endX - startX) / numSpaces;
                deltaXgeom = Enumerable.Range(0, numPoints)
                                       .Select(i => deltaXbase)
                                       .ToArray();
            }
            else
            {
                double rToNumSpaces = Math.Pow(r, numSpaces);
                deltaXbase = (endX - startX) / ((1 - rToNumSpaces) / (1 - r));
                deltaXgeom = Enumerable.Range(0, numPoints)
                                       .Select(i => deltaXbase * Math.Pow(r, i))
                                       .ToArray();
            }

            double[] partition = new double[numPoints];
            partition[0] = startX;

            for (int i = 1; i < numPoints - 1; i++)
            {
                partition[i] = partition[i - 1] + deltaXgeom[i - 1];
            }
            partition[numPoints - 1] = endX;

            return partition;
        }


        public static double[] ComputeCdf(double[] ranges, double[] sortedPoints)
        {
            double[] relFrequencies = new double[ranges.Length];
            int counter;
            for (int i = 0; i < ranges.Length; i++)
            {
                counter = 0;
                foreach (double p in sortedPoints)
                {
                    if (p <= ranges[i])
                    {
                        counter++;
                    }
                    if (p > ranges[i])
                    {
                        break;
                    }
                }
                relFrequencies[i] = counter / ((double)(sortedPoints.Length));
            }
            return relFrequencies;
        }

        public static double[] ComputeCdf(double[] ranges, double[] sortedPoints, double normalizer = 0.0)
        {
            if (normalizer != 0.0)
            {
                double[] normalizedRanges = ranges.Select(r => r / normalizer).ToArray();
                double[] normalizedSortedPoints = sortedPoints.Select(p => p / normalizer).ToArray();
                return ComputeCdf(normalizedRanges, normalizedSortedPoints);
            }

            return ComputeCdf(ranges, sortedPoints);
        }

        public static double[] SortAndNormalizeArray(double[] points, double normalizer = 0.0)
        {
            if (normalizer > 0.0)
            {
                return points.OrderBy(p => p).Select(p => p / normalizer).ToArray();
            }
            else
            {
                return points.OrderBy(p => p).ToArray();
            }
        }

        public static (double[] Range, double[] RelativeFrequency) ComputeCDF(double[] points, int numBins, double r, double normalizer)
        {
            double[] sortedPoints = SortAndNormalizeArray(points, normalizer);

            int N = sortedPoints.Length;
            double minPoint = sortedPoints[0];
            double maxPoint = sortedPoints[N - 1];

            double[] ranges1 = GeomSpace(minPoint, maxPoint, numBins, r);
            double[] ranges0 = new double[] { 0.0, minPoint / 4, 2 * minPoint / 4, 3 * minPoint / 4 };
            double[] ranges = new double[ranges0.Length + ranges1.Length];
            ranges0.CopyTo(ranges, 0);
            ranges1.CopyTo(ranges, ranges0.Length);

            double[] relFrequencies = ComputeCdf(ranges, sortedPoints);

            return (ranges, relFrequencies);
        }

        public static (double[] Range, double[] RelativeFrequency) ComputeCDF(float[] points, int numBins, double r, double normalizer)
        {
            return ComputeCDF(points.Select(p => (double)p).ToArray(), numBins, r, normalizer);
        }


        /// <summary>
        /// Return the Mean Annual Rate of Exceedance of loss L (or loss MAFE). It does not need the range of losses, but only the ordinates of loss cumulative distribution function, CDF.
        /// </summary>
        /// <param name="lossCdf">Array with the ordinates of the loss CDF, for a given seismic intensity.</param>
        /// <param name="deltaMafe">Absoulute value of interval of seismic intensity MAFE around the seismic intensity for which the loss CDF was computed.</param>
        /// <returns>An array with the values of loss MAFE.</returns>
        public static double[] ComputeLossMafe(double[] lossCdf, double deltaMafe)
        {
            double LossCCdf(double Fx) => (1 - Fx); //Complementary Cumulative Distribution Function, or CCDF
            double LossMafe(double Fx) => LossCCdf(Fx) * deltaMafe;
            return lossCdf.Select(LossMafe).ToArray();
        }


        public static double[] ComputeCurveCumulativeArea(double[] x, double[] y)
        {
            if (x.Length != y.Length)
            {
                throw new ArgumentException("Range and ordinates must have the same length.");
            }
            double area = 0.0;
            double deltaArea;
            double[] cumulativeArea = new double[x.Length - 1];
            for (int i = 0; i < x.Length - 1; i++)
            {
                deltaArea = (y[i] + y[i + 1]) * 0.5 * (x[i + 1] - x[i]);
                area += deltaArea;
                cumulativeArea[i] = area;
            }
            return cumulativeArea;
        }

        public static double ComputeCurveArea(double[] x, double[] y)
        {
            return ComputeCurveCumulativeArea(x, y).Last();
        }

        public static (double Area, double XAtFraction) ComputeCurveAreaAndFraction(double[] x, double[] y, double fraction)
        {
            if (x.Length != y.Length)
            {
                throw new ArgumentException("Range and ordinates must have the same length.");
            }

            double[] cumulativeArea = ComputeCurveCumulativeArea(x, y);
            double area = cumulativeArea.Last();
            double xAtFraction = x.Last();
            for (int j = 0; j < cumulativeArea.Length; j++)
            {
                if (cumulativeArea[j] / area >= fraction)
                {
                    xAtFraction = x[j + 1];
                    break;
                }
            }
            return (area, xAtFraction);
        }
    }

}
