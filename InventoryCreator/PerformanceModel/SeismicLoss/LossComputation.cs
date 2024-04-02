using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryCreator.PerformanceModel.SeismicLoss
{
    public static class LossComputation
    {
        public static double Median(float[] points)
            => points.Select(p => (double)p)
                     .ToArray()
                     .Median();

        public static LossMetric Median(this IEnumerable<LossMetric> losses)
            => new(losses.Select(l => l.Value).Median());

        public static double Median(this IEnumerable<double> points)
        {
            int N = points.Count();
            double[] sortedPoints = points.OrderBy(p => p).ToArray();
            return N % 2 == 0 ? (sortedPoints[N / 2 - 1] + sortedPoints[N / 2]) / 2 : sortedPoints[(int)Math.Floor((double)(N / 2)) - 1];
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



        public static CumulativeFrequency[] ComputeCdf(this LossMetric[] sortedPoints, LossMetric[] ranges)
        {
            CumulativeFrequency[] relFrequencies = new CumulativeFrequency[ranges.Length];
            int counter;
            for (int i = 0; i < ranges.Length; i++)
            {
                counter = 0;
                foreach (LossMetric p in sortedPoints)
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
                relFrequencies[i] = new(counter / (double)sortedPoints.Length);
            }
            return relFrequencies;
        }

        public static CumulativeFrequency[] ComputeCdf(LossMetric[] ranges, LossMetric[] sortedPoints, LossMetric normalizer)
        {
            if (normalizer.IsNonZero())
            {
                LossMetric[] normalizedRanges = ranges.Select(r => r / normalizer).ToArray();
                LossMetric[] normalizedSortedPoints = sortedPoints.Select(p => p / normalizer).ToArray();
                return normalizedSortedPoints.ComputeCdf(normalizedRanges);
            }

            return sortedPoints.ComputeCdf(ranges);
        }

        public static LossMetric[] SortAndNormalizeArray(LossMetric[] points, LossMetric normalizer)
        {
            if (normalizer.IsNonZero())
            {
                return points.OrderBy(p => p).Select(p => p / normalizer).ToArray();
            }
            else
            {
                return points.OrderBy(p => p).ToArray();
            }
        }

        public static (LossMetric[] Range, CumulativeFrequency[] CumulativeFrequency) ComputeCDF(this LossMetric[] points, int numBins, double r, LossMetric normalizer)
        {
            LossMetric[] sortedPoints = SortAndNormalizeArray(points, normalizer);

            int N = sortedPoints.Length;
            LossMetric minPoint = sortedPoints[0];
            LossMetric maxPoint = sortedPoints[N - 1];

            LossMetric[] ranges1 = GeomSpace(minPoint.Value, maxPoint.Value, numBins, r).ToLossMetric();
            //Add additional points within min and zero (4, arbitrarily)
            LossMetric[] ranges0 = (new double[] { 0.0, minPoint.Value / 4, 2 * minPoint.Value / 4, 3 * minPoint.Value / 4 }).ToLossMetric();
            LossMetric[] ranges = new LossMetric[ranges0.Length + ranges1.Length];
            ranges0.CopyTo(ranges, 0);
            ranges1.CopyTo(ranges, ranges0.Length);

            CumulativeFrequency[] relFrequencies = sortedPoints.ComputeCdf(ranges);

            return (ranges, relFrequencies);
        }

        public static LossMetric[] ToLossMetric(this IEnumerable<double> doubles)
            => doubles.Select(d => new LossMetric(d))
                      .ToArray();

        public static (LossMetric[] Range, CumulativeFrequency[] CumulativeFrequency) ComputeCDF(float[] points, int numBins, double r, double normalizer)
            => points.Select(p => (double)p)
                     .ToLossMetric()
                     .ComputeCDF(numBins, r, new LossMetric(normalizer));


        /// <summary>
        /// Return the Mean Annual Rate of Exceedance of loss L (or loss MAFE). It does not need the range of losses, but only the ordinates of loss cumulative distribution function, CDF.
        /// </summary>
        /// <param name="lossCdf">Array with the ordinates of the loss CDF, for a given seismic intensity.</param>
        /// <param name="deltaMafe">Absoulute value of interval of seismic intensity MAFE around the seismic intensity for which the loss CDF was computed.</param>
        /// <returns>An array with the values of loss MAFE.</returns>
        public static AnnualFrequency[] ComputeLossMafe(this CumulativeFrequency[] lossCdf, AnnualFrequencyInterval deltaMafe)
        {
            CumulativeFrequency LossCCdf(CumulativeFrequency Fx) => Fx.Complimentary(); //Complementary Cumulative Distribution Function, or CCDF
            AnnualFrequency LossMafe(CumulativeFrequency Fx) => LossCCdf(Fx) * deltaMafe;
            return lossCdf.Select(LossMafe)
                          .ToArray();
        }

        public static CumulativeFrequency Complimentary(this CumulativeFrequency fx)
            => new CumulativeFrequency(1.0) - fx; //TODO: define cumulativeFrequency or rename it to just frequency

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
            => ComputeCurveCumulativeArea(x, y).Last();

        public static double ComputeCurveArea(LossMetric[] x, AnnualFrequency[] y)
            => ComputeCurveCumulativeArea(x.ToDouble(), y.ToDouble()).Last();

        public static double[] ToDouble(this IEnumerable<LossMetric> losses)
            => losses.Select(l => l.Value).ToArray();
        public static double[] ToDouble(this IEnumerable<AnnualFrequency> losses)
            => losses.Select(l => l.Value).ToArray();
        public static List<double[]> ToDouble(this List<AnnualFrequency[]> mafes)
            => mafes.Select(mafeArray => mafeArray.ToDouble()).ToList();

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

        public static (double Area, double XAtFraction) ComputeCurveAreaAndFraction(LossMetric[] x, AnnualFrequency[] y, double fraction)
            => ComputeCurveAreaAndFraction(x.ToDouble(), y.ToDouble(), fraction);
    }

}
