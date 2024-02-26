using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel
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
            return (N % 2 == 0) ? (points[N / 2 - 1] + points[N / 2]) / 2 : points[(int)Math.Floor((double)(N / 2)) - 1];
        }

        public static double[] GeomSpace(double start, double end, int numPoints)
        {
            // Based on https://stackoverflow.com/questions/16490594/logarithmic-space
            double d = (double)(numPoints - 1);
            double p = end / start;
            return Enumerable.Range(0, numPoints).Select(i => start * Math.Pow(p, i / d)).ToArray();
        }

        public static (double[], double[]) ComputeCDF(double[] points, int numBins, double normalizer = 0.0)
        {
            double[] sortedPoints;
            if (normalizer > 0.0)
            {
                sortedPoints = points.OrderBy(p => p).Select(p => p / normalizer).ToArray();
            }
            else
            {
                sortedPoints = points.OrderBy(p => p).ToArray();
            }
            int N = sortedPoints.Length;
            double minPoint = sortedPoints[0];
            double maxPoint = sortedPoints[N - 1];
            double[] ranges1;

            ranges1 = GeomSpace(minPoint, maxPoint, numBins);
            double[] ranges0 = new double[] { 0.0, minPoint/4, 2*minPoint / 4, 3*minPoint / 4 };
            double[] ranges = new double[ranges0.Length + ranges1.Length];
            ranges0.CopyTo(ranges, 0);
            ranges1.CopyTo(ranges, ranges0.Length);

            double[] relFrequencies = new double[ranges.Length];

            for (int i = 0; i < ranges.Length; i++)
            {
                int counter = 0;
                foreach (var p in sortedPoints)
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
                relFrequencies[i] = counter / ((double)N);
            }
            return (ranges, relFrequencies);
        }

        public static (double[], double[]) ComputeCDF(float[] points, int numBins, double normalizer = 0.0)
        {
            return ComputeCDF(points.Select(p => (double)p).ToArray(), numBins, normalizer);
        }
    }
}
