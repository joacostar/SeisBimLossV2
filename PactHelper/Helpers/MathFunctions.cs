using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PactHelper.Helpers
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

        public static double[] GeomSpace2(double start, double end, int numPoints)
        {
            // Based on https://stackoverflow.com/questions/16490594/logarithmic-space
            double d = (double)(numPoints - 1);
            double p = end / start;
            return Enumerable.Range(0, numPoints).Select(i => start * Math.Pow(p, i / d)).ToArray();
        }

        public static double[] GeomSpace(double start, double end, int numPoints, double r = 1.02)
        {
            double segment = (end - start) / ((1 - Math.Pow(r, numPoints - 1)) / (1 - r));
            double[] intervals = Enumerable.Range(0, numPoints).Select(i => segment * Math.Pow(r, i)).ToArray();
            double[] partition = new double[numPoints];
            partition[0] = start;
            for (int i = 1; i < numPoints - 1; i++)
            {
                partition[i] = partition[i - 1] + intervals[i - 1];
            }
            partition[numPoints - 1] = end;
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

        public static (double[], double[]) ComputeCDF(double[] points, int numBins, double normalizer = 0.0)
        {
            double[] sortedPoints = SortAndNormalizeArray(points, normalizer);
            
            int N = sortedPoints.Length;
            double minPoint = sortedPoints[0];
            double maxPoint = sortedPoints[N - 1];
            
            double[] ranges1 = GeomSpace(minPoint, maxPoint, numBins);
            double[] ranges0 = new double[] { 0.0, minPoint / 4, 2 * minPoint / 4, 3 * minPoint / 4 };
            double[] ranges = new double[ranges0.Length + ranges1.Length];
            ranges0.CopyTo(ranges, 0);
            ranges1.CopyTo(ranges, ranges0.Length);

            double[] relFrequencies = ComputeCdf(ranges, sortedPoints);

            return (ranges, relFrequencies);
        }

        public static (double[], double[]) ComputeCDF(float[] points, int numBins, double normalizer = 0.0)
        {
            return ComputeCDF(points.Select(p => (double)p).ToArray(), numBins, normalizer);
        }

        public static double ComputeCurveArea(double[] x, double[] y)
        {
            if (x.Length != y.Length)
            {
                throw new ArgumentException("Range and ordinates must have the same length.");
            }
            double area = 0.0;
            for (int i = 0; i < x.Length - 1; i++)
            {
                area += (y[i] + y[i + 1]) * 0.5 * (x[i + 1] - x[i]);
            }
            return area;
        }
    }
}
