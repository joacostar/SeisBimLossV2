using InventoryCreator.PerformanceModel.Functions;
using PactHelper.Classes;
//using PactHelper.ResultsClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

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
                        List<IPerformanceGroupResult>? pgMeanResults = GetPactMeanAnalysisResultObjects(pactResultMatrix, analysis);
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
                int pgCount = damageStates.GetLength(0);
                int realizationsCount = damageStates.GetLength(1);
                int[] realizationNumber = Enumerable.Range(1, realizationsCount).ToArray();
                double replacementCost = pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost;
                float analysisMeanTotalRepairCost = 0f;
                for (int pgInd = 0; pgInd < pgCount; pgInd++)
                {
                    for (int realizationInd = 0; realizationInd < realizationsCount; realizationInd++)
                    {
                        analysisMeanTotalRepairCost += repairCosts[pgInd, realizationInd] / realizationsCount;
                    }
                }
                foreach (string pgId in pgIds)
                {
                    int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                    string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                    var (Storey, Dir) = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                    float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                    float meanRepairCost = 0.0f;
                    float realizationTotalRepairCost;

                    for (int j = 0; j < realizationsCount; j++)
                    {
                        realizationTotalRepairCost = Enumerable.Range(0, pgCount).Select(i => repairCosts[i, j]).Sum();
                        meanRepairCost += repairCosts[pgIndex, j] / realizationsCount;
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
                        TotalRepairCostContribution = meanRepairCost/ analysisMeanTotalRepairCost,
                        ReplacementCostContribution = (float)(meanRepairCost / replacementCost)
                    });
                    pgDamageStates.Clear();
                }
                return pgMeanResults;
            }
            return null;
        }

        //TODO: this is slow. Consider computing this from the matrix repr of the results. Maybe array[pg][analysis][real]
        public static List<IPerformanceGroupResult>? GetPactTimeBasedAnalysisResultsObjects(PactResultMatrix pactResultMatrix)
        {
            static Dictionary<string, IPerformanceGroupResult> PgResultListToDict(List<IPerformanceGroupResult> list){
                return list.ToDictionary(pgr => pgr.Id, pgr => pgr);
            }
            Dictionary<AnalysisRunResult, Dictionary<string, IPerformanceGroupResult>> meanResults = new();
            List<string> pgs = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Select(e => e.Key).ToList();
            Dictionary<string, double> pgEal = new();
            foreach (AnalysisRunResult analysis in pactResultMatrix.AnalysisSeries)
            {
                meanResults.Add(analysis, PgResultListToDict(GetPactMeanAnalysisResultObjects(pactResultMatrix, analysis)));
            }
            var analysisMafe = ComputeMafeIntervalsDict(pactResultMatrix);
            foreach (string pg in pgs)
            {
                double eal = 0;
                foreach (AnalysisRunResult analysis in pactResultMatrix.AnalysisSeries)
                {
                    var pgResultsDict = meanResults[analysis];
                    double mafeInterval = analysisMafe[analysis];
                    eal += pgResultsDict[pg].RepairCost * mafeInterval;
                }
                pgEal.Add(pg, eal);
            }
            double totalEal = pgEal.Select(e => e.Value).Sum();
            List<IPerformanceGroupResult> output = new();
            foreach (var pgr in meanResults.First().Value.Select(e => e.Value))
            {
                pgr.RepairCost = (float)pgEal[pgr.Id];
                output.Add(new PerformanceGroupTimeBasedResult
                {
                    Id = pgr.Id,
                    FragilityId = pgr.FragilityId,
                    AnalysisStorey = pgr.AnalysisStorey,
                    Direction = pgr.Direction,
                    Eal = (float)pgEal[pgr.Id],
                    EalContribution = (float)(pgEal[pgr.Id] / totalEal)
                });
            }
            return output;
        }

        public static double[] ComputeRealizationsTotalRepairCost(AnalysisRunResult analysisRunResult, Dictionary<int, List<IPerformanceGroupResult>> realDict, double adjustmentFactor)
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
            double r,
            double normalizingConstant,
            int numBins)
        {
            double[] realizationRepairCosts = ComputeRealizationsTotalRepairCost(analysisRunResult, realDict, adjustmentFactor);

            return ComputeRepairCostCdf(realizationRepairCosts, r, normalizingConstant, numBins);
        }


        public static LossStatistics ComputeRepairCostCdf(double[] realizationRepairCosts, double r, double normalizingConstant, int numBins)
        {
            double meanRepairCost = realizationRepairCosts.Sum() / realizationRepairCosts.Length;
            double medianRepairCost = MathFunctions.Median(realizationRepairCosts);
            var lossRangeCdf = MathFunctions.ComputeCDF(realizationRepairCosts, numBins, r, normalizingConstant);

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
            double r,
            double normalizingConstant)
        {
            LossMetric[] realizationRepairCosts;
            RelativeFrequency[] lossCdf;
            double[] lossMafe;
            double maxRepairCost = analysisRuns.Keys.Select(a => a.TotalRepairCost.Max()).Max(); //Assumes replacement cost is the largest repair cost number

            LossMetric[] ranges;
            if (normalizingConstant != 0)
            {
                ranges = MathFunctions.GeomSpace(0.0, maxRepairCost / normalizingConstant, numBins + 1, r).ToLossMetric();
            }
            else
            {
                ranges = MathFunctions.GeomSpace(0.0, maxRepairCost, numBins + 1, r).ToLossMetric();
            }
            List<double[]> lossMafes = new();

            foreach (var analysisRunResult in analysisRuns)
            {
                realizationRepairCosts = ComputeRealizationsTotalRepairCost(analysisRunResult.Key, analysisRunResult.Value, adjustmentFactor)
                                        .OrderBy(c => c)
                                        .ToArray()
                                        .ToLossMetric();
                if (normalizingConstant != 0)
                {
                    realizationRepairCosts = realizationRepairCosts.Select(c => c / new LossMetric(normalizingConstant)).ToArray();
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

            List<double> analysisMafe = pactResultMatrix.AnalysisSeries.Select(a => a.Mafe).ToList();
            
            return ComputeMafeIntervals(analysisMafe, startMafe, endMafe);
        }

        public static Dictionary<AnalysisRunResult, double> ComputeMafeIntervalsDict(PactResultMatrix pactResultMatrix)
        {
            double startMafe = pactResultMatrix!.PerformanceGroupResultMatrix.MaxMafe;
            double endMafe = pactResultMatrix!.PerformanceGroupResultMatrix.MinMafe;
            IEnumerable<AnalysisRunResult> analysisSeries = pactResultMatrix.AnalysisSeries;
            List<double> analysisMafes = pactResultMatrix.AnalysisSeries.Select(a => a.Mafe).ToList();
            List<double> intervals = ComputeMafeIntervals(analysisMafes, startMafe, endMafe);

            return analysisSeries.Zip(intervals, (a, i) => (a, i)).ToDictionary(t => t.a, t => t.i);
        }

        public static T GetMostCommonValue<T>(this IEnumerable<IPerformanceGroupResult> results, Func<IPerformanceGroupResult, T> getProp)
        {
            return results.GroupBy(getProp).OrderByDescending(grp => grp.Count()).First().Key;
        }

        public static double ComputeMean(this IEnumerable<IPerformanceGroupResult> results, Func<IPerformanceGroupResult, double> getProp)
        {
            return results.Select(getProp).Sum() / results.Count();
        }

        public static IEnumerable<IPerformanceGroupResult> GroupPgResultObjects(this IEnumerable<IPerformanceGroupResult> results, PgResultGroupCriterion criterion)
        {
            Func<IPerformanceGroupResult, string> selector = criterion switch
            {
                PgResultGroupCriterion.ByFragilityId => p => p.FragilityId,
                PgResultGroupCriterion.ByFragilityIdAndDir => p => p.FragilityId + "_" + p.Direction,
                PgResultGroupCriterion.ByFragilityIdAndStorey => p => p.FragilityId + "_" + p.AnalysisStorey,
                PgResultGroupCriterion.ByFragilityIdAndDirAndStorey => p => p.FragilityId + "_" + p.Direction + "_" + p.AnalysisStorey,
                PgResultGroupCriterion.ByStorey => p => $"{p.AnalysisStorey}",
                _ => p => p.Id
            };
            return results.First() switch
            {
                PerformanceGroupRealizationResult
                => results.GroupBy(selector).Select(grp => grp.Cast<PerformanceGroupRealizationResult>().ToList().AggregateResults()),
                PerformanceGroupAnalysisMeanResult
                => results.GroupBy(selector).Select(grp => grp.Cast<PerformanceGroupAnalysisMeanResult>().ToList().AggregateResults()),
                PerformanceGroupTimeBasedResult
                => results.GroupBy(selector).Select(grp => grp.Cast<PerformanceGroupTimeBasedResult>().ToList().AggregateResults()),
                _ => throw new NotImplementedException("IPerformanceGroupResult type not recognized.")
            };
        }

        
        public static IPerformanceGroupResult AggregateResults(this IEnumerable<PerformanceGroupRealizationResult> results)
        {
            return new PerformanceGroupRealizationResultGroup
            {
                RealizationNumber = results.First().RealizationNumber,
                Id = results.Select(i => i.Id).Aggregate("", (s, t) => s + " " + t),
                FragilityId = results.GetMostCommonValue(p => p.FragilityId),
                AnalysisStorey = results.GetMostCommonValue(p => p.AnalysisStorey),
                Direction = results.GetMostCommonValue(p => p.Direction),
                DamageState = results.GetMostCommonValue(p => p.DamageState),
                UnitRepairCost = (float)results.ComputeMean(p => p.UnitRepairCost),
                RepairCost = results.Select(p => p.RepairCost).Sum(),
                TotalRepairCostContribution = results.Select(p => p.TotalRepairCostContribution).Sum(),
                ReplacementCostContribution = results.Select(p => p.ReplacementCostContribution).Sum(),
                Ids = results.Select(i => i.Id).ToList()
            };
        }

        public static IPerformanceGroupResult AggregateResults(this IEnumerable<PerformanceGroupAnalysisMeanResult> results)
        {
            return new PerformanceGroupAnalysisMeanResultGroup
            {
                Id = results.Select(i => i.Id).Aggregate("", (s, t) => s + " " + t),
                FragilityId = results.GetMostCommonValue(p => p.FragilityId),
                AnalysisStorey = results.GetMostCommonValue(p => p.AnalysisStorey),
                Direction = results.GetMostCommonValue(p => p.Direction),
                DamageState = results.GetMostCommonValue(p => p.DamageState),
                UnitRepairCost = (float)results.ComputeMean(p => p.UnitRepairCost),
                RepairCost = results.Select(p => p.RepairCost).Sum(),
                TotalRepairCostContribution = results.Select(p => p.TotalRepairCostContribution).Sum(),
                ReplacementCostContribution = results.Select(p => p.ReplacementCostContribution).Sum(),
                Ids = results.Select(i => i.Id).ToList()
            };
        }

        public static IPerformanceGroupResult AggregateResults(this IEnumerable<PerformanceGroupTimeBasedResult> results)
        {
            return new PerformanceGroupTimeBasedResultGroup
            {
                Id = results.Select(i => i.Id).Aggregate("", (s, t) => s + " " + t),
                FragilityId = results.GetMostCommonValue(p => p.FragilityId),
                AnalysisStorey = results.GetMostCommonValue(p => p.AnalysisStorey),
                Direction = results.GetMostCommonValue(p => p.Direction),
                Eal = results.Select(p => p.Eal).Sum(),
                EalContribution = results.Select(p => p.EalContribution).Sum(),
                Ids = results.Select(i => i.Id).ToList()
            };
        }

        public static void AddMafeIntervalsToAnalysisRunResult(this PactResultMatrix pactResultMatrix)
        {
            if (pactResultMatrix is not null)
            {
                List<double> mafeIntervals = ComputeMafeIntervals(pactResultMatrix);
                int analysisNum = 0;
                foreach (double deltaLambda in mafeIntervals)
                {
                    var analysis = pactResultMatrix.AnalysisSeries[analysisNum];
                    analysis.MafeInterval = deltaLambda;
                    analysisNum++;
                }
            }
        }
        public enum PgResultGroupCriterion
        {
            None,
            ByFragilityId,
            ByFragilityIdAndDir,
            ByFragilityIdAndStorey,
            ByFragilityIdAndDirAndStorey,
            ByStorey
        }
    }
}
