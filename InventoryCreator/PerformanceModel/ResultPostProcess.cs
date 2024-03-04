using InventoryCreator.PerformanceModel.Functions;
using PactHelper.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryCreator.PerformanceModel
{
    public record LossStatistics(double[] LossRange, double[] LossCdf, double MeanRepairCost, double MedianRepairCost);

    public record LossRangeCdf(double[] LossRange, double[] LossCdf);

    public record LossRangeMafe(double[] LossRange, double[] LossMafe);

    public record LossRangeStackedMafe(double[] LossRange, double[] LossStackedMafe);

    public record LossRangeMafes(double[] LossRange, List<double[]> LossMafes);

    public static class ResultPostProcess
    {
        public static double[] ComputeRealizationsTotalRepairCost(
            AnalysisRunResult analysisRunResult,
            Dictionary<int, List<PerformanceGroupRealizationResult>> realDict,
            double adjustmentFactor)
        {
            double[] realizationRepairCosts = realDict.Select(e => (e.Value.Select(pg => pg.RepairCost).Sum() * adjustmentFactor))
                                                      .Take(analysisRunResult.NumberOfRealizations)
                                                      .ToArray();

            for (int i = 0; i < analysisRunResult.NumberOfRealizations; i++)
            {
                if (analysisRunResult.TotalRepairCost[i] > 0)
                {
                    realizationRepairCosts[i] = analysisRunResult.TotalRepairCost[i];
                }
            }
            return realizationRepairCosts;
        }

        public static LossStatistics ComputeRepairCostCdf(
            AnalysisRunResult analysisRunResult,
            Dictionary<int, List<PerformanceGroupRealizationResult>> realDict,
            double adjustmentFactor,
            double normalizingConstant,
            int numBins)
        {
            double[] realizationRepairCosts = ComputeRealizationsTotalRepairCost(analysisRunResult, realDict, adjustmentFactor);

            return ComputeRepairCostCdf(realizationRepairCosts, normalizingConstant, numBins);
        }


        public static LossStatistics ComputeRepairCostCdf(double[] realizationRepairCosts, double normalizingConstant, int numBins)
        {
            double meanRepairCost = realizationRepairCosts.Sum() / realizationRepairCosts.Length;
            double medianRepairCost = MathFunctions.Median(realizationRepairCosts);
            var lossRangeCdf = MathFunctions.ComputeCDF(realizationRepairCosts, numBins, normalizingConstant);

            return new LossStatistics(lossRangeCdf.Range, lossRangeCdf.RelativeFrequency, meanRepairCost, medianRepairCost);
        }

        /// <summary>
        /// Compute the mean annual rate of exceedance of repair cost.
        /// </summary>
        /// <param name="analysisRuns">Dictionary of analysis runs results. Each result is a dictionary with realizations as the keys, and performance groups results as the values</param>
        /// <param name="numberOfRealizations"></param>
        /// <param name="adjustmentFactor"></param>
        /// <param name="mafeIntervals"></param>
        /// <param name="numBins"></param>
        /// <param name="normalizingConstant"></param>
        /// <returns></returns>
        public static LossRangeMafes ComputeLossMafe(
            Dictionary<AnalysisRunResult, Dictionary<int, List<PerformanceGroupRealizationResult>>> analysisRuns,
            double adjustmentFactor,
            Dictionary<AnalysisRunResult, double> mafeIntervals,
            int numBins,
            double normalizingConstant = 0.0)
        {
            double[] realizationRepairCosts;
            double[] lossCdf;
            double[] lossMafe;
            double maxRepairCost = analysisRuns.Keys.Select(a => a.TotalRepairCost.Max()).Max(); //Assumes replacement cost is the largest repair cost number

            double[] ranges;
            if (normalizingConstant != 0)
            {
                ranges = MathFunctions.GeomSpace(0.0, maxRepairCost / normalizingConstant, numBins + 1);
            }
            else
            {
                ranges = MathFunctions.GeomSpace(0.0, maxRepairCost, numBins + 1);
            }
            List<double[]> lossMafes = new();

            foreach (var analysisRunResult in analysisRuns)
            {
                realizationRepairCosts = ComputeRealizationsTotalRepairCost(analysisRunResult.Key, analysisRunResult.Value, adjustmentFactor)
                                        .OrderBy(c => c)
                                        .ToArray();
                if (normalizingConstant != 0)
                {
                    realizationRepairCosts = realizationRepairCosts.Select(c => c / normalizingConstant).ToArray();
                }
                lossCdf = MathFunctions.ComputeCdf(ranges, realizationRepairCosts);
                mafeIntervals.TryGetValue(analysisRunResult.Key, out double deltaMafe);
                lossMafe = MathFunctions.ComputeLossMafe(lossCdf, deltaMafe);
                lossMafes.Add(lossMafe);
            }
            return new LossRangeMafes(ranges, lossMafes);
        }

        public static List<LossRangeStackedMafe> StackLossMafes(double[] lossRange, List<double[]> lossMafes)
        {
            lossMafes.Reverse();
            double[] previousMafe = lossMafes.First().Select(l => 0.0).ToArray();
            List<LossRangeStackedMafe> lossMafesStacked = new();
            foreach (double[] lossMafe in lossMafes)
            {
                double[] lossMafeStacked = lossMafe.Zip(previousMafe, (x, y) => x + y).ToArray();
                lossMafesStacked.Add(new LossRangeStackedMafe(lossRange, lossMafeStacked));
                previousMafe = lossMafeStacked;
            }
            lossMafesStacked.Reverse();
            return lossMafesStacked;
        }

        public static List<double> ComputeMafeIntervals(List<double> analysisMafe, double startMafe, double endMafe)
        {
            List<double> mafeIntervals = new();

            double dMafe = (analysisMafe[0] - analysisMafe[1]) * 0.5;
            double lastMidPoint = Math.Min(analysisMafe[0] + dMafe, startMafe);
            double nextMidPoint;
            double interval;
            for (int i = 0; i < analysisMafe.Count - 1; i++)
            {
                nextMidPoint = (analysisMafe[i] + analysisMafe[i + 1]) * 0.5;
                interval = Math.Abs(nextMidPoint - lastMidPoint);
                mafeIntervals.Add(interval);
                lastMidPoint = nextMidPoint;
            }
            dMafe = lastMidPoint - analysisMafe.Last();
            nextMidPoint = Math.Max(analysisMafe.Last() - dMafe, endMafe);
            interval = Math.Abs(nextMidPoint - lastMidPoint);
            mafeIntervals.Add(interval);

            return mafeIntervals;
        }


        public static List<double> ComputeMafeIntervals(PactResultMatrix pactResultMatrix)
        {
            double startMafe = pactResultMatrix!.PerformanceGroupResultMatrix.StartMAFE;
            double endMafe = pactResultMatrix!.PerformanceGroupResultMatrix.EndMAFE;

            List<double> analysisMAFE = pactResultMatrix.AnalysisSeries.Select(a => a.MAFE).ToList();
            
            return ComputeMafeIntervals(analysisMAFE, startMafe, endMafe);
        }


        public static Dictionary<AnalysisRunResult, double> ComputeMafeIntervalsDict(PactResultMatrix pactResultMatrix)
        {
            double startMafe = pactResultMatrix!.PerformanceGroupResultMatrix.StartMAFE;
            double endMafe = pactResultMatrix!.PerformanceGroupResultMatrix.EndMAFE;
            IEnumerable<AnalysisRunResult> analysisSeries = pactResultMatrix.AnalysisSeries;
            List<double> analysisMAFE = pactResultMatrix.AnalysisSeries.Select(a => a.MAFE).ToList();
            List<double> intervals = ComputeMafeIntervals(analysisMAFE, startMafe, endMafe);

            return analysisSeries.Zip(intervals, (a, i) => (a, i)).ToDictionary(t => t.a, t => t.i);
        }
    }
}
