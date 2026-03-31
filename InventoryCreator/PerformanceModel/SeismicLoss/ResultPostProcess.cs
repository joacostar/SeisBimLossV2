using InventoryCreator.PerformanceModel.Functions;
using InventoryCreator.PerformanceModel.SeismicLoss;
using PactHelper.Classes;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;

namespace InventoryCreator.PerformanceModel.SeismicLoss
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
            return Analysis == analysis ? GetSingleRealizationResults(realizationNumber) : null;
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


    public record LossStatistics(LossMetric[] LossRange, CumulativeFrequency[] LossCdf, LossMetric MeanRepairCost, LossMetric MedianRepairCost);

    public record LossRangeCdf(LossMetric[] LossRange, CumulativeFrequency[] LossCdf);

    public record LossRangeMafe(LossMetric[] LossRange, AnnualFrequency[] LossMafe);

    public record LossRangeStackedMafe(LossMetric[] LossRange, AnnualFrequency[] LossStackedMafe);

    public record LossRangeMafes(LossMetric[] LossRange, List<AnnualFrequency[]> LossMafes);

    public static class ResultPostProcess
    {
        public static Dictionary<AnalysisRunResult, Dictionary<int, IPerformanceGroupResult[]>> GetPactResultObjects(this PactResultMatrix pactResultMatrix, bool includeMean = false)
        {
            List<string> pgIds = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Select(id => id.Key).ToList();

            Dictionary<AnalysisRunResult, Dictionary<int, IPerformanceGroupResult[]>> pactPerformanceGroupsResults = [];

            foreach (AnalysisRunResult analysis in pactResultMatrix.AnalysisSeries)
            {
                pactPerformanceGroupsResults.TryAdd(analysis, []);

                pactResultMatrix.PerformanceGroupResultMatrix.DamageStates.TryGetValue(analysis, out DamageState[,]? damageStates);

                pactResultMatrix.PerformanceGroupResultMatrix.RepairCosts.TryGetValue(analysis, out float[,]? repairCosts);
                pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities.TryGetValue(analysis, out float[,]? pgQuantities);

                if (damageStates is not null && repairCosts is not null && pgQuantities is not null)
                {
                    int pgCount = damageStates.GetLength(0);
                    int realizationsCount = damageStates.GetLength(1);
                    int[] realizationNumber = Enumerable.Range(1, realizationsCount).ToArray();
                    double replacementCost = pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost;
                    int pgIdCounter;
                    for (int j = 0; j < realizationsCount; j++)
                    {
                        float totalRepairCost = Enumerable.Range(0, pgCount).Select(i => repairCosts[i, j]).Sum();
                        float repairCostRatio = totalRepairCost == 0.0f ? 0.0f : 1 / totalRepairCost;

                        IPerformanceGroupResult[] pgResults = new IPerformanceGroupResult[pgCount];

                        pgIdCounter = 0;
                        foreach (string pgId in pgIds)
                        {
                            int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                            string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                            var (Storey, Dir) = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                            //float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                            pgResults[pgIdCounter] = new PerformanceGroupRealizationResult
                            {
                                RealizationNumber = realizationNumber[j],
                                Id = pgId,
                                FragilityId = pgFragility,
                                AnalysisStorey = Storey,
                                Direction = PerformanceGroupResultMatrix.NumberToDirection(Dir),
                                NumUnits = pgQuantities[pgIndex, j],
                                DamageState = damageStates[pgIndex, j],
                                UnitRepairCost = repairCosts[pgIndex, j] / pgQuantities[pgIndex, j],
                                RepairCost = repairCosts[pgIndex, j],
                                TotalRepairCostContribution = repairCosts[pgIndex, j] * repairCostRatio,
                                ReplacementCostContribution = (float)(repairCosts[pgIndex, j] / replacementCost)
                            };
                            pgIdCounter++;
                        }
                        pactPerformanceGroupsResults[analysis].TryAdd(realizationNumber[j], pgResults);
                    }
                    if (includeMean)
                    {
                        IPerformanceGroupResult[]? pgMeanResults = pactResultMatrix.GetPactMeanAnalysisResultObjects(analysis);
                        if (pgMeanResults is not null)
                        {
                            pactPerformanceGroupsResults[analysis].TryAdd(0, pgMeanResults);
                        }
                    }

                }
            }
            return pactPerformanceGroupsResults;
        }

        public static IPerformanceGroupResult[]? GetPactMeanAnalysisResultObjects(this PactResultMatrix pactResultMatrix, AnalysisRunResult analysis)
        {
            List<string> pgIds = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Select(id => id.Key)
                                                                                                        .ToList();
            pactResultMatrix.PerformanceGroupResultMatrix.DamageStates.TryGetValue(analysis, out DamageState[,]? damageStates);
            pactResultMatrix.PerformanceGroupResultMatrix.RepairCosts.TryGetValue(analysis, out float[,]? repairCosts);
            pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities.TryGetValue(analysis, out float[,]? pgQuantities);

            IPerformanceGroupResult[] pgMeanResults = new IPerformanceGroupResult[pgIds.Count];
            DamageState[] currentPgDamageStates = new DamageState[analysis.NumberOfRealizations];

            if (damageStates is not null && repairCosts is not null && pgQuantities is not null)
            {
                int pgCount = damageStates.GetLength(0);
                int realizationsCount = damageStates.GetLength(1);
                float replacementCost = (float)pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost;
                float analysisMeanTotalRepairCost = 0f;

                for (int pgInd = 0; pgInd < pgCount; pgInd++)
                {
                    for (int realizationInd = 0; realizationInd < realizationsCount; realizationInd++)
                    {
                        analysisMeanTotalRepairCost += repairCosts[pgInd, realizationInd] / realizationsCount;
                    }
                }

                int pgIdCounter = 0;
                float pgMeanRepairCost;
                float pgMeanQuantity;

                foreach (string pgId in pgIds)
                {
                    int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                    string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                    var (Storey, Dir) = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                    //float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                    pgMeanRepairCost = 0.0f;
                    pgMeanQuantity = 0.0f;

                    for (int j = 0; j < realizationsCount; j++)
                    {
                        pgMeanRepairCost += repairCosts[pgIndex, j] / realizationsCount;
                        pgMeanQuantity += pgQuantities[pgIndex, j] / realizationsCount;
                        currentPgDamageStates[j] = damageStates[pgIndex, j];
                    }

                    DamageState mostFrequentDamageState = currentPgDamageStates.GroupBy(d => d)
                                                                               .OrderByDescending(grp => grp.Count())
                                                                               .Select(grp => grp.Key)
                                                                               .First();

                    pgMeanResults[pgIdCounter] = new PerformanceGroupAnalysisMeanResult
                    {
                        Id = pgId,
                        FragilityId = pgFragility,
                        AnalysisStorey = Storey,
                        Direction = PerformanceGroupResultMatrix.NumberToDirection(Dir),
                        NumUnits = pgMeanQuantity,
                        DamageState = mostFrequentDamageState,
                        UnitRepairCost = pgMeanRepairCost / pgMeanQuantity,
                        RepairCost = pgMeanRepairCost,
                        TotalRepairCostContribution = pgMeanRepairCost / analysisMeanTotalRepairCost,
                        ReplacementCostContribution = pgMeanRepairCost / replacementCost
                    };

                    pgIdCounter++;
                }
                return pgMeanResults;
            }
            return null;
        }

        
        static Dictionary<string, IPerformanceGroupResult> PgResultListToDict(this List<IPerformanceGroupResult> list)
            => list.ToDictionary(pgr => pgr.Id, pgr => pgr);

        static Dictionary<string, IPerformanceGroupResult> PgResultListToDict(this IPerformanceGroupResult[] array)
            => array.ToDictionary(pgr => pgr.Id, pgr => pgr);

        public static List<IPerformanceGroupResult>? GetPactTimeBasedAnalysisResultsObjects(this PactResultMatrix pactResultMatrix)
        {
            Dictionary<AnalysisRunResult, Dictionary<string, IPerformanceGroupResult>> meanResultsDict = new(pactResultMatrix.AnalysisSeries.Count);
            List<string> pgs = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Select(e => e.Key)
                                                                                                      .ToList();
            Dictionary<string, double> pgEal = new(pgs.Count);

            foreach (AnalysisRunResult analysis in pactResultMatrix.AnalysisSeries)
            {
                var intensityMeanResultsDict = pactResultMatrix.GetPactMeanAnalysisResultObjects(analysis)!
                                                               .PgResultListToDict();
                meanResultsDict.Add(analysis, intensityMeanResultsDict);
            }

            Dictionary<AnalysisRunResult, AnnualFrequencyInterval>  analysisMafeDict = ComputeMafeIntervalsDict(pactResultMatrix);
            double eal;

            foreach (string pg in pgs)
            {
                eal = 0.0;

                foreach (AnalysisRunResult analysis in pactResultMatrix.AnalysisSeries)
                {
                    eal += meanResultsDict[analysis][pg].RepairCost * analysisMafeDict[analysis].Value;
                }
                pgEal.Add(pg, eal);
            }

            float totalEal = (float)pgEal.Select(e => e.Value)
                                         .Sum();

            List<IPerformanceGroupResult> output = new(pgs.Count);
            float thisEal;

            foreach (var pgr in meanResultsDict.First().Value.Select(e => e.Value))
            {
                thisEal = (float)pgEal[pgr.Id];

                output.Add(new PerformanceGroupTimeBasedResult
                {
                    Id = pgr.Id,
                    FragilityId = pgr.FragilityId,
                    AnalysisStorey = pgr.AnalysisStorey,
                    Direction = pgr.Direction,
                    NumUnits = pgr.NumUnits,
                    Eal = thisEal,
                    EalContribution = thisEal / totalEal
                });
            }
            return output;
        }

        public static LossMetric[] ComputeRealizationsTotalRepairCost(this AnalysisRunResult analysisRunResult, Dictionary<int, IPerformanceGroupResult[]> realDict, double adjustmentFactor, bool ignoreReplacementCostWhenCollapsed = false)
        {
            LossMetric[] realizationRepairCosts = realDict.Select(e => e.Value.RepairCostSum(adjustmentFactor))
                                                          .Take(analysisRunResult.NumberOfRealizations)
                                                          .ToLossMetric();
            if (ignoreReplacementCostWhenCollapsed)
            {
                return realizationRepairCosts;
            }
            else
            {
                for (int i = 0; i < analysisRunResult.NumberOfRealizations; i++)
                {
                    if (analysisRunResult.TotalRepairCost[i] > 0) //Replace by Replacement Cost in cases where collapse was determined
                    {
                        realizationRepairCosts[i] = new(analysisRunResult.TotalRepairCost[i]);
                    }
                }
                return realizationRepairCosts;
            }
        }

        public static LossStatistics ComputeRepairCostCdf(
            this AnalysisRunResult analysisRunResult,
            Dictionary<int, IPerformanceGroupResult[]> realDict,
            double adjustmentFactor,
            double r,
            LossMetric normalizingConstant,
            int numBins)
        {
            LossMetric[] realizationRepairCosts = analysisRunResult.ComputeRealizationsTotalRepairCost(realDict, adjustmentFactor);

            return realizationRepairCosts.ComputeRepairCostCdf(r, normalizingConstant, numBins);
        }


        public static LossStatistics ComputeRepairCostCdf(this LossMetric[] realizationRepairCosts, double r, LossMetric normalizingConstant, int numBins)
        {
            LossMetric meanRepairCost = realizationRepairCosts.Sum() / realizationRepairCosts.Length;
            LossMetric medianRepairCost = realizationRepairCosts.Median();
            var lossRangeCdf = realizationRepairCosts.ComputeCDF(numBins, r, normalizingConstant);

            return new LossStatistics(lossRangeCdf.Range, lossRangeCdf.CumulativeFrequency, meanRepairCost, medianRepairCost);
        }

        public static LossMetric Sum(this IEnumerable<LossMetric> losses) => new(losses.Select(l => l.Value).Sum());

        public static double RepairCostSum(this IEnumerable<IPerformanceGroupResult> results, double adjustmentFactor)
            => results.Select(pg => pg.RepairCost).Sum() * adjustmentFactor;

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
            Dictionary<AnalysisRunResult, Dictionary<int, IPerformanceGroupResult[]>> analysisRuns,
            double adjustmentFactor,
            Dictionary<AnalysisRunResult, AnnualFrequencyInterval> mafeIntervals,
            int numBins,
            double r,
            LossMetric normalizingConstant)
        {
            LossMetric[] realizationRepairCosts;
            CumulativeFrequency[] lossCdf;
            AnnualFrequency[] lossMafe;
            LossMetric maxRepairCost = new(analysisRuns.Keys.Select(a => a.TotalRepairCost.Max()).Max()); //Assumes replacement cost is the largest repair cost number

            LossMetric[] ranges;
            if (normalizingConstant.IsNonZero())
            {
                ranges = LossComputation.GeomSpace(0.0, (maxRepairCost / normalizingConstant).Value, numBins + 1, r).ToLossMetric();
            }
            else
            {
                ranges = LossComputation.GeomSpace(0.0, maxRepairCost.Value, numBins + 1, r).ToLossMetric();
            }
            List<AnnualFrequency[]> lossMafes = [];

            foreach (var analysisRunResult in analysisRuns)
            {
                realizationRepairCosts = analysisRunResult.Key.ComputeRealizationsTotalRepairCost(analysisRunResult.Value, adjustmentFactor)
                                        .OrderBy(c => c)
                                        .ToArray();
                if (normalizingConstant.IsNonZero())
                {
                    realizationRepairCosts = realizationRepairCosts.Select(c => c / normalizingConstant).ToArray();
                }
                lossCdf = realizationRepairCosts.ComputeCdf(ranges);
                mafeIntervals.TryGetValue(analysisRunResult.Key, out AnnualFrequencyInterval deltaMafe);
                lossMafe = lossCdf.ComputeLossMafe(deltaMafe);
                lossMafes.Add(lossMafe);
            }
            return new LossRangeMafes(ranges, lossMafes);
        }

        public static List<LossRangeStackedMafe> StackLossMafes(LossMetric[] lossRange, List<AnnualFrequency[]> lossMafes)
        {
            lossMafes.Reverse();
            AnnualFrequency[] previousMafe = lossMafes.First()
                                                      .Select(l => new AnnualFrequency(0.0))
                                                      .ToArray();
            List<LossRangeStackedMafe> lossMafesStacked = [];
            foreach (AnnualFrequency[] lossMafe in lossMafes)
            {
                AnnualFrequency[] lossMafeStacked = lossMafe.Zip(previousMafe, (x, y) => x + y).ToArray();
                lossMafesStacked.Add(new LossRangeStackedMafe(lossRange, lossMafeStacked));
                previousMafe = lossMafeStacked;
            }
            lossMafesStacked.Reverse();
            return lossMafesStacked;
        }

        public static List<AnnualFrequencyInterval> ComputeMafeIntervals(List<AnnualFrequency> analysisMafe, AnnualFrequency startMafe, AnnualFrequency endMafe)
        {
            List<AnnualFrequencyInterval> mafeIntervals = [];

            if (analysisMafe.Count > 1)
            {
                AnnualFrequency mafeStep = (analysisMafe[0] - analysisMafe[1]) * 0.5;
                AnnualFrequency lastMidPoint = AnnualFrequency.GetMin(startMafe, analysisMafe[0] + mafeStep);
                AnnualFrequency nextMidPoint;
                AnnualFrequencyInterval interval;

                for (int i = 0; i < analysisMafe.Count - 1; i++)
                {
                    nextMidPoint = (analysisMafe[i] + analysisMafe[i + 1]) * 0.5;
                    interval = new AnnualFrequencyInterval(nextMidPoint, lastMidPoint);
                    mafeIntervals.Add(interval);
                    lastMidPoint = nextMidPoint;
                }

                mafeStep = lastMidPoint - analysisMafe.Last();

                if (analysisMafe.Last().Value - mafeStep.Value > 0)
                {
                    nextMidPoint = AnnualFrequency.GetMax(endMafe, analysisMafe.Last() - mafeStep);
                }
                else
                {
                    nextMidPoint = endMafe;
                }

                interval = new AnnualFrequencyInterval(nextMidPoint, lastMidPoint);
                mafeIntervals.Add(interval);
            }
            return mafeIntervals;
        }

        public static List<AnnualFrequencyInterval> ComputeMafeIntervals(this PactResultMatrix pactResultMatrix)
        {
            AnnualFrequency startMafe = new(pactResultMatrix!.PerformanceGroupResultMatrix.MaxMafe);
            AnnualFrequency endMafe = new(pactResultMatrix!.PerformanceGroupResultMatrix.MinMafe);

            List<AnnualFrequency> analysisMafe = pactResultMatrix.AnalysisSeries.Select(a => new AnnualFrequency(a.Mafe)).ToList();

            return ComputeMafeIntervals(analysisMafe, startMafe, endMafe);
        }

        public static Dictionary<AnalysisRunResult, AnnualFrequencyInterval> ComputeMafeIntervalsDict(PactResultMatrix pactResultMatrix)
            => pactResultMatrix.AnalysisSeries.Zip(pactResultMatrix.ComputeMafeIntervals(), (a, i) => (a, i))
                                              .ToDictionary(t => t.a, t => t.i);

        public static T GetMostCommonValue<T>(this IEnumerable<IPerformanceGroupResult> results, Func<IPerformanceGroupResult, T> getProp)
            => results.GroupBy(getProp)
                      .OrderByDescending(grp => grp.Count())
                      .First()
                      .Key;

        public static double ComputeMean(this IEnumerable<IPerformanceGroupResult> results, Func<IPerformanceGroupResult, double> getProp)
            => results.Select(getProp)
                      .Sum() / results.Count();

        public static (LossMetric Mean, LossMetric StdDev) ComputeMeanAndStdDev(this IEnumerable<LossMetric> costs)
        {
            int N = costs.Count();
            var sum = costs.Sum();
            LossMetric mean = sum / N;
            var squareDiffs = costs.Select(c => (c - mean) * (c - mean));
            var stdDevSquare = squareDiffs.Sum() / (N - 1);
            LossMetric stdDev = new (Math.Sqrt(stdDevSquare.Value));
            return (mean, stdDev);
        }

        public static IEnumerable<IPerformanceGroupResult> GroupPgResultObjects(this IEnumerable<IPerformanceGroupResult> results, PgResultGroupCriterion criterion)
        {
            Func<IPerformanceGroupResult, string> selector = criterion switch
            {
                PgResultGroupCriterion.ByFragilityId => (p => p.FragilityId),
                PgResultGroupCriterion.ByFragilityIdAndDir => (p => $"{p.FragilityId}_{p.Direction}"),
                PgResultGroupCriterion.ByFragilityIdAndStorey => (p => $"{p.FragilityId}_{p.AnalysisStorey}"),
                PgResultGroupCriterion.ByFragilityIdAndDirAndStorey => (p => $"{p.FragilityId}_{p.Direction}_{p.AnalysisStorey}"),
                PgResultGroupCriterion.ByStorey => (p => $"{p.AnalysisStorey}"),
                PgResultGroupCriterion.ByEdpSensitivity => (p => $"{FragilityUtils.GetFragilityDemandDirectionality(p.FragilityId)}"),
                _ => p => p.Id
            };
            return results.First() switch
            {
                PerformanceGroupRealizationResult => results.GroupBy(selector)
                                                            .Select(grp => grp.ToList().Cast<PerformanceGroupRealizationResult>().AggregateResults()),
                PerformanceGroupAnalysisMeanResult => results.GroupBy(selector)
                                                             .Select(grp => grp.ToList().Cast<PerformanceGroupAnalysisMeanResult>().AggregateResults()),
                PerformanceGroupTimeBasedResult => results.GroupBy(selector)
                                                          .Select(grp => grp.ToList().Cast<PerformanceGroupTimeBasedResult>().AggregateResults()),
                _ => throw new NotImplementedException("IPerformanceGroupResult type not recognized.")
            };
        }


        public static IPerformanceGroupResult AggregateResults(this IEnumerable<PerformanceGroupRealizationResult> results)
        {
            return new PerformanceGroupRealizationResultGroup
            {
                RealizationNumber = results.First().RealizationNumber,
                Id = results.Select(i => i.Id).Aggregate("", (s, t) => $"{s} {t}"),
                FragilityId = results.GetMostCommonValue(p => p.FragilityId),
                AnalysisStorey = results.GetMostCommonValue(p => p.AnalysisStorey),
                Direction = results.GetMostCommonValue(p => p.Direction),
                NumUnits = results.Select(p => p.NumUnits).Sum(),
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
                Id = results.Select(i => i.Id).Aggregate("", (s, t) => $"{s} {t}"),
                FragilityId = results.GetMostCommonValue(p => p.FragilityId),
                AnalysisStorey = results.GetMostCommonValue(p => p.AnalysisStorey),
                Direction = results.GetMostCommonValue(p => p.Direction),
                NumUnits = results.Select(p => p.NumUnits).Sum(),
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
                Id = results.Select(i => i.Id).Aggregate("", (s, t) => $"{s} {t}"),
                FragilityId = results.GetMostCommonValue(p => p.FragilityId),
                AnalysisStorey = results.GetMostCommonValue(p => p.AnalysisStorey),
                Direction = results.GetMostCommonValue(p => p.Direction),
                NumUnits = results.Select(p => p.NumUnits).Sum(),
                Eal = results.Select(p => p.Eal).Sum(),
                EalContribution = results.Select(p => p.EalContribution).Sum(),
                Ids = results.Select(i => i.Id).ToList()
            };
        }

        public static void AddMafeIntervalsToAnalysisRunResult(this PactResultMatrix pactResultMatrix)
        {
            if (pactResultMatrix is not null)
            {
                List<double> mafeIntervals = pactResultMatrix.ComputeMafeIntervals().Select(l => l.Value).ToList();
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
            ByStorey,
            ByEdpSensitivity
        }
    }
}
