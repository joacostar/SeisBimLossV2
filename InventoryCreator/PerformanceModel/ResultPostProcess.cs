using InventoryCreator.PerformanceModel.Functions;
using PactHelper.Classes;
//using PactHelper.ResultsClasses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryCreator.PerformanceModel
{
    public class IntensityAnalysisRealizations //TODO: finish developing these classes and try using them instead of those long dictionaries there are right now in the VM.
    {
        public AnalysisRunResult Analysis { get; set; }
        private Dictionary<int, List<IPerformanceGroupResult>> RealizationsResults { get; set; }
        public IntensityAnalysisRealizations(AnalysisRunResult analysis, Dictionary<int, List<IPerformanceGroupResult>> realizationsResults)
        {
            Analysis = analysis;
            RealizationsResults = realizationsResults;
        }

        public List<IPerformanceGroupResult>? GetSingleRealizationResults(int realizationNumber)
        {
            return RealizationsResults.TryGetValue(realizationNumber, out var results) ? results : null;
        }

        public List<IPerformanceGroupResult>? GetSingleRealizationResults(AnalysisRunResult analysis, int realizationNumber)
        {
            return (Analysis == analysis) ? GetSingleRealizationResults(realizationNumber) : null;
        }
    }

    public class IntensityAnalysisSeriesRealizations
    {
        public List<AnalysisRunResult> AnalysisSeries { get; set; }
        public List<IntensityAnalysisRealizations> RealizationsResults { get; set; }
        public IntensityAnalysisSeriesRealizations(List<AnalysisRunResult> analysisSeries, List<IntensityAnalysisRealizations> realizationsResults)
        {
            AnalysisSeries = analysisSeries;
            RealizationsResults = realizationsResults;
        }

        public List<IPerformanceGroupResult>? GetSingleRealizationResults(AnalysisRunResult analysis, int realizationNumber)
        {
            IntensityAnalysisRealizations? matchingAnalysis = RealizationsResults.Where(r => r.Analysis == analysis).FirstOrDefault();
            if (matchingAnalysis is not null)
            {
                return matchingAnalysis.GetSingleRealizationResults(realizationNumber);
            }
            return null;
        }

        public List<IPerformanceGroupResult>? GetAllRealizationResults(AnalysisRunResult analysis, int realizationNumber)
        {
            throw new NotImplementedException();
        }

    }


    public record LossStatistics(double[] LossRange, double[] LossCdf, double MeanRepairCost, double MedianRepairCost);

    public record LossRangeCdf(double[] LossRange, double[] LossCdf);

    public record LossRangeMafe(double[] LossRange, double[] LossMafe);

    public record LossRangeStackedMafe(double[] LossRange, double[] LossStackedMafe);

    public record LossRangeMafes(double[] LossRange, List<double[]> LossMafes);

    public static class ResultPostProcess
    {
        public static Dictionary<AnalysisRunResult, Dictionary<int, List<IPerformanceGroupResult>>> GetPactResultObjects(PactResultMatrix pactResultMatrix, bool includeMean = false)
        {
            List<string> pgIds = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Select(id => id.Key).ToList();

            Dictionary<AnalysisRunResult, Dictionary<int, List<IPerformanceGroupResult>>> pactPerformanceGroupsResults = new();

            foreach (AnalysisRunResult analysis in pactResultMatrix.AnalysisSeries)
            {
                pactPerformanceGroupsResults.TryAdd(analysis, new Dictionary<int, List<IPerformanceGroupResult>>());

                pactResultMatrix.PerformanceGroupResultMatrix.DamageStates.TryGetValue(analysis, out DamageState[,]? damageStates);

                pactResultMatrix.PerformanceGroupResultMatrix.RepairCosts.TryGetValue(analysis, out float[,]? repairCosts);

                if (damageStates is not null && repairCosts is not null)
                {
                    //TODO: write function to compute expected contribution of PGs (mean value of loss)
                    int pgCount = damageStates.GetLength(0);
                    int realizationsCount = damageStates.GetLength(1);
                    int[] realizationNumber = Enumerable.Range(1, realizationsCount).ToArray();
                    double replacementCost = pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost;

                    for (int j = 0; j < realizationsCount; j++)
                    {
                        float totalRepairCost = Enumerable.Range(0, pgCount).Select(i => repairCosts[i, j]).Sum();
                        float repairCostRatio = (totalRepairCost == 0.0f) ? 0.0f : 1 / totalRepairCost;

                        List<IPerformanceGroupResult> pgResults = new();

                        foreach (string pgId in pgIds)
                        {
                            int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                            string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                            var (Storey, Dir) = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                            float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                            pgResults.Add(new PerformanceGroupRealizationResult
                            {
                                RealizationNumber = realizationNumber[j],
                                Id = pgId,
                                FragilityId = pgFragility,
                                AnalysisStorey = Storey,
                                Direction = PerformanceGroupResultMatrix.NumberToDirection(Dir),
                                DamageState = damageStates[pgIndex, j],
                                UnitRepairCost = repairCosts[pgIndex, j] / quantity,
                                RepairCost = repairCosts[pgIndex, j],
                                TotalRepairCostContribution = repairCosts[pgIndex, j] * repairCostRatio,
                                ReplacementCostContribution = (float)(repairCosts[pgIndex, j] / replacementCost)
                            });
                        }
                        pactPerformanceGroupsResults[analysis].TryAdd(realizationNumber[j], pgResults);
                    }
                    if (includeMean)
                    {
                        //Mean cost
                        List<IPerformanceGroupResult>? pgMeanResults = GetPactMeanAnalysisResultObjects(pactResultMatrix, analysis);
                        //List<IPerformanceGroupResult> pgMeanResults = new();
                        //List<DamageState> pgDamageStates = new();

                        //foreach (string pgId in pgIds)
                        //{
                        //    int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                        //    string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                        //    var (Storey, Dir) = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                        //    float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                        //    float meanRepairCost = 0.0f;
                        //    float meanRepairCostContribution = 0.0f;
                        //    float totalRepairCost;
                        //    float repairCostRatio;

                        //    for (int j = 0; j < realizationsCount; j++)
                        //    {
                        //        totalRepairCost = Enumerable.Range(0, pgCount).Select(i => repairCosts[i, j]).Sum();
                        //        repairCostRatio = (totalRepairCost == 0.0f) ? 0.0f : 1 / totalRepairCost;

                        //        meanRepairCost += repairCosts[pgIndex, j] / realizationsCount;
                        //        meanRepairCostContribution += repairCosts[pgIndex, j] * repairCostRatio / realizationsCount;

                        //        pgDamageStates.Add(damageStates[pgIndex, j]);
                        //    }
                        //    DamageState mostFrequentDamageState = pgDamageStates.GroupBy(d => d)
                        //                                                        .OrderByDescending(grp => grp.Count())
                        //                                                        .Select(grp => grp.Key)
                        //                                                        .First();

                        //    pgMeanResults.Add(new PerformanceGroupMeanResult
                        //    {
                        //        Id = pgId,
                        //        FragilityId = pgFragility,
                        //        AnalysisStorey = Storey,
                        //        Direction = PerformanceGroupResultMatrix.NumberToDirection(Dir),
                        //        DamageState = mostFrequentDamageState,
                        //        UnitRepairCost = meanRepairCost / quantity,
                        //        RepairCost = meanRepairCost,
                        //        TotalRepairCostContribution = meanRepairCostContribution,
                        //        RCpercent = (float)(meanRepairCost / replacementCost)
                        //    });
                        //    pgDamageStates.Clear();
                        //}
                        if (pgMeanResults is not null)
                        {
                            pactPerformanceGroupsResults[analysis].TryAdd(0, pgMeanResults);
                        }
                    }
                    
                }
            }
            return pactPerformanceGroupsResults;
        }

        public static List<IPerformanceGroupResult>? GetPactMeanAnalysisResultObjects(PactResultMatrix pactResultMatrix, AnalysisRunResult analysis)
        {
            List<string> pgIds = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Select(id => id.Key).ToList();
            pactResultMatrix.PerformanceGroupResultMatrix.DamageStates.TryGetValue(analysis, out DamageState[,]? damageStates);
            pactResultMatrix.PerformanceGroupResultMatrix.RepairCosts.TryGetValue(analysis, out float[,]? repairCosts);
            List<IPerformanceGroupResult> pgMeanResults = new();
            List<DamageState> pgDamageStates = new();

            if (damageStates is not null && repairCosts is not null)
            {
                //TODO: write function to compute expected contribution of PGs (mean value of loss)
                int pgCount = damageStates.GetLength(0);
                int realizationsCount = damageStates.GetLength(1);
                int[] realizationNumber = Enumerable.Range(1, realizationsCount).ToArray();
                double replacementCost = pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost;

                foreach (string pgId in pgIds)
                {
                    int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                    string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                    var (Storey, Dir) = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                    float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                    float meanRepairCost = 0.0f;
                    float meanRepairCostContribution = 0.0f;
                    float realizationTotalRepairCost;
                    float realizationTotalRepairCostRatio;

                    for (int j = 0; j < realizationsCount; j++)
                    {
                        realizationTotalRepairCost = Enumerable.Range(0, pgCount).Select(i => repairCosts[i, j]).Sum();
                        realizationTotalRepairCostRatio = (realizationTotalRepairCost == 0.0f) ? 0.0f : 1 / realizationTotalRepairCost;

                        meanRepairCost += repairCosts[pgIndex, j] / realizationsCount;
                        meanRepairCostContribution += repairCosts[pgIndex, j] * realizationTotalRepairCostRatio / realizationsCount;

                        pgDamageStates.Add(damageStates[pgIndex, j]);
                    }
                    DamageState mostFrequentDamageState = pgDamageStates.GroupBy(d => d)
                                                                        .OrderByDescending(grp => grp.Count())
                                                                        .Select(grp => grp.Key)
                                                                        .First();

                    pgMeanResults.Add(new PerformanceGroupAnalysisMeanResult
                    {
                        Id = pgId,
                        FragilityId = pgFragility,
                        AnalysisStorey = Storey,
                        Direction = PerformanceGroupResultMatrix.NumberToDirection(Dir),
                        DamageState = mostFrequentDamageState,
                        UnitRepairCost = meanRepairCost / quantity,
                        RepairCost = meanRepairCost,
                        TotalRepairCostContribution = meanRepairCostContribution,
                        ReplacementCostContribution = (float)(meanRepairCost / replacementCost)
                    });
                    pgDamageStates.Clear();
                }
                return pgMeanResults;
            }
            return null;
        }

        public static double[] ComputeRealizationsTotalRepairCost(
            AnalysisRunResult analysisRunResult,
            Dictionary<int, List<IPerformanceGroupResult>> realDict,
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
            Dictionary<int, List<IPerformanceGroupResult>> realDict,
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
            Dictionary<AnalysisRunResult, Dictionary<int, List<IPerformanceGroupResult>>> analysisRuns,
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
            double startMafe = pactResultMatrix!.PerformanceGroupResultMatrix.MaxMafe;
            double endMafe = pactResultMatrix!.PerformanceGroupResultMatrix.MinMafe;

            List<double> analysisMAFE = pactResultMatrix.AnalysisSeries.Select(a => a.Mafe).ToList();
            
            return ComputeMafeIntervals(analysisMAFE, startMafe, endMafe);
        }

        public static Dictionary<AnalysisRunResult, double> ComputeMafeIntervalsDict(PactResultMatrix pactResultMatrix)
        {
            double startMafe = pactResultMatrix!.PerformanceGroupResultMatrix.MaxMafe;
            double endMafe = pactResultMatrix!.PerformanceGroupResultMatrix.MinMafe;
            IEnumerable<AnalysisRunResult> analysisSeries = pactResultMatrix.AnalysisSeries;
            List<double> analysisMAFE = pactResultMatrix.AnalysisSeries.Select(a => a.Mafe).ToList();
            List<double> intervals = ComputeMafeIntervals(analysisMAFE, startMafe, endMafe);

            return analysisSeries.Zip(intervals, (a, i) => (a, i)).ToDictionary(t => t.a, t => t.i);
        }
    }
}
