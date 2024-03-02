using PactHelper.Helpers;
using System.Collections.Generic;
using System.Data;
using System.Net.Http.Headers;
using System.Xml;
using System.Xml.Linq;

namespace PactHelper.Classes
{
    #region Unused
    //public class PactResultSet
    //{
    //    public int AnalysisNumber { get; set; }
    //    public int RealizationNumber { get; set; }
    //    public int FloorNumber { get; set; }
    //    public int Direction { get; set; }
    //    public string PerformanceGroupId { get; set; }
    //    public int DamageState { get; set; }

    //    public static IEnumerable<PactResultSet> ReadResultsFromXmlFile(string xmlFileName)
    //    {
    //        //var results = XDocument.Load(xmlFileName);
    //        var resultsSet = XDocument.Load(xmlFileName).Descendants("ResultSet").FirstOrDefault();
    //        var analysisSeries = resultsSet.Elements("Analysis");
    //        List<PactResultSet> results = new();

    //        foreach (XElement analysis in analysisSeries)
    //        {
    //            int analysisNumb = Int32.Parse(analysis.Element("AnalysisNum").Value);                
    //            List<XElement> analysisRealizations = analysis.Elements("Realization").ToList();
    //            foreach (XElement realization in analysisRealizations)
    //            {
    //                int realNum = Int32.Parse(realization.Element("RealizationNum").Value);                    
    //                var floors = realization.Elements("Floor");
    //                foreach (var floor in floors)
    //                {
    //                    int floorNum = Int32.Parse(floor.Element("FloorNum").Value);                        
    //                    var directions = floor.Elements("Direction");
    //                    foreach (var dir in directions)
    //                    {
    //                        int dirNum = Int32.Parse(dir.Element("DirNum").Value);
    //                        var PGs = dir.Elements("PG");
    //                        foreach (var pg in PGs)
    //                        {
    //                            string fragId = pg.Element("FragID").Value;
    //                            string Id = pg.Element("Id") is XElement pgId ? pgId.Value : $"Id not found ({fragId})";
    //                            XElement firstItemGroup = pg.Element("ItemGroup");
    //                            XElement DSgroup = firstItemGroup.Element("DSGroup");
    //                            XElement damageState = DSgroup.Element("DamageState");
    //                            if (damageState is not null)
    //                            {                                    
    //                                int DSNum = Int32.Parse(damageState.Element("DSNum").Value);
    //                                results.Add(new PactResultSet
    //                                {
    //                                    AnalysisNumber = analysisNumb,
    //                                    RealizationNumber = realNum,
    //                                    FloorNumber = floorNum,
    //                                    Direction = dirNum,
    //                                    PerformanceGroupId = Id,
    //                                    DamageState = DSNum
    //                                });
    //                            }
    //                            else
    //                            {
    //                                results.Add(new PactResultSet
    //                                {
    //                                    AnalysisNumber = analysisNumb,
    //                                    RealizationNumber = realNum,
    //                                    FloorNumber = floorNum,
    //                                    Direction = dirNum,
    //                                    PerformanceGroupId = Id,
    //                                    DamageState = 0
    //                                });
    //                            }

    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        return results;
    //    }

    //    public static IEnumerable<PactResultSet> ReadResultsFromXmlFile(string xmlFileName, int analysisNum)
    //    {
    //        var resultsSet = XDocument.Load(xmlFileName).Descendants("ResultSet").FirstOrDefault();
    //        var analysis = resultsSet.Elements("Analysis").Where(a => Int32.Parse(a.Element("AnalysisNum").Value) == analysisNum).FirstOrDefault();
    //        List<PactResultSet> results = new();

    //        List<XElement> analysisRealizations = analysis.Elements("Realization").ToList();
    //        foreach (XElement realization in analysisRealizations)
    //        {
    //            int realNum = Int32.Parse(realization.Element("RealizationNum").Value);
    //            var floors = realization.Elements("Floor");
    //            foreach (var floor in floors)
    //            {
    //                int floorNum = Int32.Parse(floor.Element("FloorNum").Value);
    //                var directions = floor.Elements("Direction");
    //                foreach (var dir in directions)
    //                {
    //                    int dirNum = Int32.Parse(dir.Element("DirNum").Value);
    //                    var PGs = dir.Elements("PG");
    //                    foreach (var pg in PGs)
    //                    {
    //                        string fragId = pg.Element("FragID").Value;
    //                        string Id = pg.Element("Id") is XElement pgId ? pgId.Value : $"Id not found ({fragId})";
    //                        XElement firstItemGroup = pg.Element("ItemGroup");
    //                        XElement DSgroup = firstItemGroup.Element("DSGroup");
    //                        XElement damageState = DSgroup.Element("DamageState");
    //                        if (damageState is not null)
    //                        {
    //                            int DSNum = Int32.Parse(damageState.Element("DSNum").Value);
    //                            results.Add(new PactResultSet
    //                            {
    //                                AnalysisNumber = analysisNum,
    //                                RealizationNumber = realNum,
    //                                FloorNumber = floorNum,
    //                                Direction = dirNum,
    //                                PerformanceGroupId = Id,
    //                                DamageState = DSNum
    //                            });
    //                        }
    //                        else
    //                        {
    //                            results.Add(new PactResultSet
    //                            {
    //                                AnalysisNumber = analysisNum,
    //                                RealizationNumber = realNum,
    //                                FloorNumber = floorNum,
    //                                Direction = dirNum,
    //                                PerformanceGroupId = Id,
    //                                DamageState = 0
    //                            });
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        return results;
    //    }
    //}


    //public class PactResult
    //{
    //    public List<AnalysisRunResult> AnalysisSeries { get; set; }
    //    public List<PerformanceGroupResult> PerformanceGroupResults { get; set; }
    //    public static PactResult ReadResultsFromXmlFile(string xmlFileName)
    //    {
    //        var resultsSet = XDocument.Load(xmlFileName).Descendants("ResultSet").FirstOrDefault();
    //        var analysisSeries = resultsSet.Elements("Analysis");
    //        List<AnalysisRunResult> analysisCases =
    //            resultsSet.Element("Project")
    //                      .Element("AnalysisCases")
    //                      .Descendants("Analysis")
    //                      .Select((a, index) => new AnalysisRunResult
    //                      {
    //                          AnalysisNumber = (byte)index,
    //                          AnalysisName = a.Element("AnalysisName").Value,
    //                          NumberOfRealizations = Int32.Parse(a.Element("NumRealizations").Value)
    //                      })
    //                      .ToList();

    //        //Initialize PGs from Building object
    //        List<PerformanceGroupResult> performanceGroupResults = new();

    //        foreach (var floor in resultsSet.Element("Project").Element("Building").Descendants("Floor"))
    //        {
    //            byte floorNum = (byte)Int32.Parse(floor.Element("FloorNum").Value);
    //            byte dirNum = 0;
    //            foreach (var dir in floor.Descendants("Direction"))
    //            {
    //                foreach (var pg in dir.Descendants("PerformanceGroup"))
    //                {
    //                    string id = pg.Element("Id").Value;
    //                    performanceGroupResults.Add(new PerformanceGroupResult(id, floorNum, dirNum));
    //                }
    //                dirNum++;
    //            }
    //        }

    //        var performanceGroupsDict = performanceGroupResults.ToDictionary(pg => pg.PerformanceGroupId,
    //                                                                         pg => pg);
    //        //Populate results from the AnalysisCases objects
    //        foreach (XElement analysis in analysisSeries)
    //        {
    //            byte analysisNumb = (byte)Int32.Parse(analysis.Element("AnalysisNum").Value);
    //            AnalysisRunResult analysisObj = analysisCases.Where(a => a.AnalysisNumber == analysisNumb)
    //                                                         .FirstOrDefault();
    //            IEnumerable<XElement> analysisRealizations = analysis.Elements("Realization");
    //            foreach (XElement realization in analysisRealizations)
    //            {
    //                int realNum = Int32.Parse(realization.Element("RealizationNum").Value);
    //                var floors = realization.Elements("Floor");
    //                foreach (var floor in floors)
    //                {
    //                    int floorNum = Int32.Parse(floor.Element("FloorNum").Value);
    //                    var directions = floor.Elements("Direction");
    //                    foreach (var dir in directions)
    //                    {
    //                        int dirNum = Int32.Parse(dir.Element("DirNum").Value);
    //                        var PGs = dir.Elements("PG");
    //                        foreach (var pg in PGs)
    //                        {
    //                            string fragId = pg.Element("FragID").Value;
    //                            string Id = pg.Element("Id") is XElement pgId ? pgId.Value : $"Id not found ({fragId})";
    //                            if (performanceGroupsDict.TryGetValue(Id, out PerformanceGroupResult currentPgRes))
    //                            {
    //                                XElement firstItemGroup = pg.Element("ItemGroup");
    //                                XElement DSgroup = firstItemGroup.Element("DSGroup");
    //                                XElement damageState = DSgroup.Element("DamageState");
    //                                if (damageState is not null)
    //                                {
    //                                    DamageState DSNum = (DamageState)Int32.Parse(damageState.Element("DSNum").Value); //TODO: some safety check here
    //                                    currentPgRes.AddDamageState(analysisObj, realNum, DSNum);
    //                                }
    //                                else
    //                                {
    //                                    currentPgRes.AddDamageState(analysisObj, realNum, DamageState.Unknown);
    //                                }
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        return new PactResult
    //        {
    //            AnalysisSeries = analysisCases,
    //            PerformanceGroupResults = performanceGroupResults
    //        };
    //    }
    //}
    #endregion

    public class PactResultMatrix
    {
        public List<AnalysisRunResult> AnalysisSeries { get; set; } = new();
        public PerformanceGroupResultMatrix PerformanceGroupResultMatrix { get; set; } = new();
        

        public static PactResultMatrix ReadResultsFromXmlFile(string xmlFilePath, IProgress<int> progress)
        {
            var matrix = PerformanceGroupResultMatrix.ReadFromXmlFile3(xmlFilePath, progress);
            return new PactResultMatrix
            {
                AnalysisSeries = matrix.DamageStates.Select(dm => dm.Key).ToList(),
                PerformanceGroupResultMatrix = matrix
            };
        }
    }
    public class AnalysisRunResult
    {
        public int AnalysisNumber { get; set; }
        public string? AnalysisName { get; set; }
        public double MAFE { get; set; }
        public int NumberOfRealizations { get; set; }
        public bool[] CollapseFailed { get; set; }
        public bool[] ResidualDriftFailed { get; set; }
        public double[] TotalRepairCost { get; set; }

        public override string ToString()
        {
            return $"{AnalysisNumber} - {AnalysisName}";
        }

        public AnalysisRunResult(int analysisNumber, string? analysisName, double mafe, int numberOfRealizations, bool[] collapseFailed, bool[] residualDriftFailed, double[] totalRepairCost)
        {
            AnalysisNumber = analysisNumber;
            AnalysisName = analysisName;
            MAFE = mafe;
            NumberOfRealizations = numberOfRealizations;
            CollapseFailed = collapseFailed;
            ResidualDriftFailed = residualDriftFailed;
            TotalRepairCost = totalRepairCost;
        }

        public AnalysisRunResult(int analysisNumber, string? analysisName, double mafe, int numberOfRealizations)
        {
            AnalysisNumber = analysisNumber;
            AnalysisName = analysisName;
            MAFE = mafe;
            NumberOfRealizations = numberOfRealizations;
            CollapseFailed = new bool [numberOfRealizations];
            ResidualDriftFailed = new bool[numberOfRealizations];
            TotalRepairCost = new double [numberOfRealizations];
        }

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

        public static (double[] LossRange, double[] LossCdf, double MedianRepairCost, double MeanRepairCost) ComputeRepairCostCdf(
            AnalysisRunResult analysisRunResult,
            Dictionary<int, List<PerformanceGroupRealizationResult>> realDict,
            double adjustmentFactor,
            double normalizingConstant,
            int numBins)
        {
            double[] realizationRepairCosts = ComputeRealizationsTotalRepairCost(analysisRunResult, realDict, adjustmentFactor);
            //double meanRepairCost = realizationRepairCosts.Sum() / realizationRepairCosts.Length;
            //double medianRepairCost = MathFunctions.Median(realizationRepairCosts);
            //(double[] x, double[] Fx) = MathFunctions.ComputeCDF(realizationRepairCosts, numBins, normalizingConstant);
            //(double[] LossRange, double[] LossCdf, double MedianRepairCost, double MeanRepairCost) result = (x, Fx, medianRepairCost, meanRepairCost);
            //return result;
            return ComputeRepairCostCdf(realizationRepairCosts, normalizingConstant, numBins);
        }


        public static (double[] LossRange, double[] LossCdf, double MedianRepairCost, double MeanRepairCost) ComputeRepairCostCdf(
            double[] realizationRepairCosts,
            double normalizingConstant,
            int numBins)
        {
            double meanRepairCost = realizationRepairCosts.Sum() / realizationRepairCosts.Length;
            double medianRepairCost = MathFunctions.Median(realizationRepairCosts);
            (double[] x, double[] Fx) = MathFunctions.ComputeCDF(realizationRepairCosts, numBins, normalizingConstant);
            (double[] LossRange, double[] LossCdf, double MedianRepairCost, double MeanRepairCost) result = (x, Fx, medianRepairCost, meanRepairCost);
            return result;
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
        public static (double[] LossRange, List<double[]> LossMafes) ComputeLossMafe(
            Dictionary<AnalysisRunResult, Dictionary<int, List<PerformanceGroupRealizationResult>>> analysisRuns,
            double adjustmentFactor,
            Dictionary<AnalysisRunResult, double> mafeIntervals,
            int numBins = 250,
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
            List<double[]> lossMafes = new ();

            foreach (var analysisRunResult in analysisRuns)
            {
                realizationRepairCosts = ComputeRealizationsTotalRepairCost(analysisRunResult.Key, analysisRunResult.Value, adjustmentFactor).OrderBy(c => c).ToArray();
                if (normalizingConstant != 0)
                {
                    realizationRepairCosts = realizationRepairCosts.Select(c => c / normalizingConstant).ToArray();
                }
                lossCdf = MathFunctions.ComputeCdf(ranges, realizationRepairCosts);
                mafeIntervals.TryGetValue(analysisRunResult.Key, out double deltaMafe);
                lossMafe = ComputeLossMafe(lossCdf, deltaMafe);
                lossMafes.Add(lossMafe);
            }
            return (ranges, lossMafes);
        }

        public static List<(double[] LossRange, double[] LossMafeStacked)> StackLossMafes(double[] lossRange, List<double[]> lossMafes)
        {
            lossMafes.Reverse();
            double[] previousMafe = lossMafes.First().Select(l => 0.0).ToArray();
            List<(double[] LossRange, double[] LossMafeStacked)> lossMafesStacked = new();
            foreach (double[] lossMafe in lossMafes)
            {
                double[] lossMafeStacked = lossMafe.Zip(previousMafe, (x, y) => x + y).ToArray();
                lossMafesStacked.Add((lossRange, lossMafeStacked));
                previousMafe = lossMafeStacked;
            }
            lossMafesStacked.Reverse();
            return lossMafesStacked;
        }
    }

    
    
    public class PerformanceGroupRealizationResult
    {
        public int RealizationNumber { get; set; }
        public string Id { get; set; } = String.Empty;
        public string FragilityId { get; set; } = String.Empty;
        public int AnalysisStorey { get; set; }
        public Direction Direction { get; set; }
        public DamageState DamageState { get; set; }
        public float UnitRepairCost { get; set; }
        public float RepairCost { get; set; }
        public float TotalRepairCostContribution { get; set; }
        public float RCpercent { get; set; }
    }


    public class PerformanceGroupResultMatrix
    {
        public double DateMultiplier { get; set; } = 1.0;
        public double RegionMultiplier { get; set; } = 1.0;
        public double ReplacementCost { get; set; }
        public double StartMAFE { get; set; }
        public double EndMAFE { get; set; }
        public Dictionary<string, int> PerformanceGroupIdIndexes { get; set; } = new();
        public Dictionary<string, string> PerformanceGroupFragilityIds { get; set; } = new();
        public Dictionary<string, (int, int)> PerformanceGroupStoreyDirection { get; set; } = new();
        public Dictionary<string, float> PerformanceGroupQuantities { get; set; } = new();
        public Dictionary<AnalysisRunResult, DamageState[,]> DamageStates { get; set; } = new();
        public Dictionary<AnalysisRunResult, float[,]> RepairCosts { get; set; } = new();
        

        /*
         * <PG>
            <Id>163X</Id>
            <FragID>C3011.001a</FragID>
            <Population>Healthcare</Population>
            <EDPGroupName>Node_64_DriftRatio</EDPGroupName>
            <QuantityUncertaintyRand>0</QuantityUncertaintyRand>
            <NumUnits>7.5167239843507483</NumUnits>
            <EDP>0</EDP>
            <ItemGroup>
              <ItemGroupNum>0</ItemGroupNum>
              <NumUnits>7.5167239843507483</NumUnits>
              <DSGroup>
                <DamageState>
                  <DSNum>1</DSNum>
                  <SDSRand>0.91869175150929561</SDSRand>
                  <Consequence>
                    <GlobalNumUnits>22</GlobalNumUnits>
                    <DCRand>0.3554801369809919</DCRand>
                    <MeanCost>2160</MeanCost>
                    <MedianCost>2134.4721972090474</MedianCost>
                    <FinalCost>2015.9247307880653</FinalCost>
                    <DTRand>0.25115813000647264</DTRand>
                    <MeanTime>2.0197</MeanTime>
                    <MedianTime>1.9343856171198097</MedianTime>
                    <FinalTime>1.5883474137144267</FinalTime>
                    <DeathRateBetaRand>0.40962784337328179</DeathRateBetaRand>
                    <InjuryRateBetaRand>0.97421503158948153</InjuryRateBetaRand>
                    <AdjDeathRate>0</AdjDeathRate>
                    <AdjInjuryRate>0</AdjInjuryRate>
                    <DeathArea>0</DeathArea>
                    <InjuryArea>0</InjuryArea>
                    <FinalEEnergy>16032.274814635375</FinalEEnergy>
                    <FinalECarbon>673.69238840889022</FinalECarbon>
                  </Consequence>
                </DamageState>
                <DSRand>0.19367394372526275</DSRand>
              </DSGroup>
            </ItemGroup>
          </PG>
        */
        //public static PerformanceGroupResultMatrix ReadFromXmlFile(string filePath, IProgress<int> progress)
        //{
        //    progress.Report(0);
        //    XElement tempPGelement;
        //    Dictionary<string, int> pgIdIndexes = new();
        //    Dictionary<AnalysisRunResult, DamageState[,]> damageStates = new();
        //    List<AnalysisRunResult> analysisResults = new();
        //    int totalRecordNum;
        //    int recordCount;
        //    int recordCountUpdate;
        //    int pgCount;
        //    var settings =
        //    new XmlReaderSettings
        //    {
        //        ConformanceLevel = ConformanceLevel.Fragment,
        //        IgnoreWhitespace = true
        //    };
        //    using (XmlReader reader = XmlReader.Create(filePath, settings))
        //    {
        //        reader.ReadToFollowing("Project");
        //        XmlReader projectReader = reader.ReadSubtree();
        //        projectReader.ReadToFollowing("Building");
        //        XmlReader buildingReader = projectReader.ReadSubtree();

        //        // Inside <Building/> identify performance groups and assign integer id to each
        //        pgCount = 0;
        //        while (buildingReader.ReadToFollowing("PerformanceGroup"))
        //        {
        //            buildingReader.ReadToDescendant("Id");
        //            var pgId = buildingReader.ReadElementContentAsString();
        //            pgIdIndexes.Add(pgId, pgCount);
        //            pgCount++;                    
        //        }
                
        //        // Still inside <Building/> read analysis series names
        //        projectReader.ReadToFollowing("AnalysisCases");
        //        XmlReader analysisCasesReader = projectReader.ReadSubtree();
        //        byte aCount = 0;
        //        int numReal = 0;
        //        while (analysisCasesReader.Read())
        //        {
        //            if (analysisCasesReader.NodeType == XmlNodeType.Element && analysisCasesReader.Name == "Analysis")
        //            {
        //                analysisCasesReader.ReadToDescendant("AnalysisName");
        //                string analysisName = analysisCasesReader.ReadElementContentAsString();
        //                analysisCasesReader.ReadToNextSibling("NumRealizations");
        //                numReal = analysisCasesReader.ReadElementContentAsInt();
        //                analysisResults.Add(new AnalysisRunResult
        //                {
        //                    AnalysisName = analysisName,
        //                    AnalysisNumber = aCount,
        //                    NumberOfRealizations = numReal
        //                });
        //                aCount++;
        //            }
        //        }
        //        totalRecordNum = aCount * numReal * pgCount; // All analyses have same number of realizations
        //        recordCount = 0;
        //        recordCountUpdate = 0;
        //        // Get damage states for each performance group per analysis
        //        while (reader.ReadToFollowing("Analysis"))
        //        {
        //            XmlReader individualAnalysisReader = reader.ReadSubtree();
        //            individualAnalysisReader.ReadToDescendant("AnalysisNum");
                    
        //            byte currentAnalysisNum = (byte)individualAnalysisReader.ReadElementContentAsInt();
        //            AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault();
        //            int currentRealNum = currentAnalysisResult.NumberOfRealizations;
        //            DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];
        //            while (individualAnalysisReader.ReadToFollowing("Realization"))
        //            //while (individualAnalysisReader.Read())
        //            {
        //                //if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
        //                //{
        //                var realizationReader = individualAnalysisReader.ReadSubtree();
        //                    realizationReader.ReadToDescendant("AnalysisNum");
        //                    byte analysisNum = (byte)realizationReader.ReadElementContentAsInt();
        //                    int realNum = realizationReader.ReadElementContentAsInt();

        //                    while (realizationReader.ReadToFollowing("PG"))
        //                    {
        //                        tempPGelement = XElement.Load(realizationReader.ReadSubtree());
        //                        string Id = tempPGelement.Element("Id").Value;
        //                        //realizationReader.ReadToDescendant("Id");
        //                        //string Id = realizationReader.ReadElementContentAsString();
                            
        //                        XElement damageState = tempPGelement.Descendants("DamageState").FirstOrDefault();
        //                        if (damageState != null)
        //                        //if (realizationReader.ReadToFollowing("DamageState"))
        //                        {
        //                            sbyte DSNum = (sbyte)Int32.Parse(damageState.Element("DSNum").Value);
        //                            //realizationReader.ReadToDescendant("DSNum");
        //                            //sbyte DSNum = (sbyte)realizationReader.ReadElementContentAsInt();
        //                            //DSNum = DSNum == (sbyte)0 ? (sbyte)-2 : DSNum;
        //                            currentDamageStates[pgIdIndexes[Id], realNum] = (DamageState)(DSNum == (sbyte)0 ? (sbyte)-2 : DSNum);
        //                        }
        //                        else
        //                        {
        //                            currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
        //                        }
        //                        recordCount++;
        //                        recordCountUpdate = (int)Math.Floor((double)recordCount / (double)totalRecordNum * 100.0);
        //                        progress.Report(recordCountUpdate);
        //                    }
        //                //}
        //            }

        //            damageStates.Add(currentAnalysisResult, currentDamageStates);
        //        }
        //    }
        //    return new PerformanceGroupResultMatrix
        //    {
        //        PerformanceGroupIdIndexes = pgIdIndexes,
        //        DamageStates = damageStates,
        //    };
        //}

        // About twice as fast as the previous one
        //public static PerformanceGroupResultMatrix ReadFromXmlFile2(string filePath, IProgress<int> progress)
        //{
        //    progress.Report(0);
        //    XElement tempPGelement;
        //    Dictionary<string, int> pgIdIndexes = new();
        //    Dictionary<AnalysisRunResult, DamageState[,]> damageStates = new();
        //    List<AnalysisRunResult> analysisResults = new();
        //    int totalRecordNum;
        //    int recordCount;
        //    int recordCountUpdate;
        //    int pgCount;
        //    var settings =
        //    new XmlReaderSettings
        //    {
        //        ConformanceLevel = ConformanceLevel.Fragment,
        //        IgnoreWhitespace = true
        //    };
        //    using (XmlReader reader = XmlReader.Create(filePath, settings))
        //    {
        //        reader.ReadToFollowing("Project");
        //        XmlReader projectReader = reader.ReadSubtree();
        //        projectReader.ReadToFollowing("Building");
        //        XmlReader buildingReader = projectReader.ReadSubtree();

        //        // Inside <Building/> identify performance groups and assign integer id to each
        //        pgCount = 0;
        //        while (buildingReader.ReadToFollowing("PerformanceGroup"))
        //        {
        //            buildingReader.ReadToDescendant("Id");
        //            var pgId = buildingReader.ReadElementContentAsString();
        //            pgIdIndexes.Add(pgId, pgCount);
        //            pgCount++;
        //        }

        //        // Still inside <Building/> read analysis series names
        //        projectReader.ReadToFollowing("AnalysisCases");
        //        XmlReader analysisCasesReader = projectReader.ReadSubtree();
        //        byte aCount = 0;
        //        int numReal = 0;
        //        while (analysisCasesReader.Read())
        //        {
        //            if (analysisCasesReader.NodeType == XmlNodeType.Element && analysisCasesReader.Name == "Analysis")
        //            {
        //                analysisCasesReader.ReadToDescendant("AnalysisName");
        //                string analysisName = analysisCasesReader.ReadElementContentAsString();
        //                analysisCasesReader.ReadToNextSibling("NumRealizations");
        //                numReal = analysisCasesReader.ReadElementContentAsInt();
        //                analysisResults.Add(new AnalysisRunResult
        //                {
        //                    AnalysisName = analysisName,
        //                    AnalysisNumber = aCount,
        //                    NumberOfRealizations = numReal
        //                });
        //                aCount++;
        //            }
        //        }

        //        totalRecordNum = aCount * numReal * pgCount; // All analyses have same number of realizations
        //        recordCount = 0;
        //        recordCountUpdate = 0;
        //        // Get damage states for each performance group per analysis
        //        XmlReader individualAnalysisReader;
        //        XmlReader realizationReader;
        //        XmlReader pgReader;
        //        while (reader.ReadToFollowing("Analysis"))
        //        {
        //            individualAnalysisReader = reader.ReadSubtree();
        //            individualAnalysisReader.ReadToDescendant("AnalysisNum");

        //            byte currentAnalysisNum = (byte)individualAnalysisReader.ReadElementContentAsInt();
        //            AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault();
        //            int currentRealNum = currentAnalysisResult.NumberOfRealizations;
        //            DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];
        //            sbyte ds;
        //            while (individualAnalysisReader.ReadToFollowing("Realization"))
        //            //while (individualAnalysisReader.Read())
        //            {
        //                //if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
        //                //{
        //                realizationReader = individualAnalysisReader.ReadSubtree();
        //                realizationReader.ReadToDescendant("AnalysisNum");
        //                byte analysisNum = (byte)realizationReader.ReadElementContentAsInt();
        //                int realNum = realizationReader.ReadElementContentAsInt();

        //                while (realizationReader.ReadToFollowing("PG"))
        //                {
        //                    pgReader = realizationReader.ReadSubtree();
        //                    pgReader.ReadToDescendant("Id");
        //                    string Id = pgReader.ReadElementContentAsString();
                            
        //                    if (pgReader.ReadToFollowing("DamageState"))
        //                    {
        //                        pgReader.ReadToDescendant("DSNum");
        //                        sbyte DSNum = (sbyte)pgReader.ReadElementContentAsInt();
        //                        ds = DSNum == (sbyte)0 ? (sbyte)-2 : DSNum;
        //                        currentDamageStates[pgIdIndexes[Id], realNum] = (DamageState)(ds);
        //                    }
        //                    else
        //                    {
        //                        currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
        //                    }
        //                    recordCount++;
        //                    recordCountUpdate = (int)Math.Floor((double)recordCount / (double)totalRecordNum * 100.0);
        //                    progress.Report(recordCountUpdate);
        //                }
        //                //}
        //            }

        //            damageStates.Add(currentAnalysisResult, currentDamageStates);
        //        }
        //    }
        //    return new PerformanceGroupResultMatrix
        //    {
        //        PerformanceGroupIdIndexes = pgIdIndexes,
        //        DamageStates = damageStates,
        //    };
        //}

        // This one seems to be slightly faster than the previous one        
        public static PerformanceGroupResultMatrix ReadFromXmlFile3(string filePath, IProgress<int> progress)
        {
            progress.Report(0);
            double dateMultiplier = 1.0;
            double regionMultiplier = 1.0;
            double replacementCost;
            double startMAFE;
            double endMAFE;
            Dictionary<string, int> pgIdIndexes = new();
            Dictionary<string, string> pgFragilities = new();
            Dictionary<string, (int,int)> pgStoreyDirection = new();
            Dictionary<string, float> pgQuantities = new();
            Dictionary<AnalysisRunResult, DamageState[,]> damageStates = new();
            Dictionary<AnalysisRunResult, float[,]> repairCosts = new();
            List<AnalysisRunResult> analysisResults = new();
            int totalRecordNum;
            int recordCount;
            int recordCountUpdate;
            int pgCount;
            var settings = new XmlReaderSettings
            {
                ConformanceLevel = ConformanceLevel.Fragment,
                IgnoreWhitespace = true
            };
            using (XmlReader reader = XmlReader.Create(filePath, settings))
            {
                reader.ReadToFollowing("Project");
                using XmlReader projectReader = reader.ReadSubtree();

                projectReader.ReadToFollowing("DateMultiplier");
                dateMultiplier = projectReader.ReadElementContentAsDouble();

                //projectReader.ReadToFollowing("RegionMultiplier"); // After reading date multiplier, the reader is positioned immediately at region multiplier
                regionMultiplier = projectReader.ReadElementContentAsDouble();

                projectReader.ReadToFollowing("Building");
                using XmlReader buildingReader = projectReader.ReadSubtree();

                buildingReader.ReadToFollowing("ReplacementCost");
                replacementCost = buildingReader.ReadElementContentAsDouble();

                // Inside <Building/> identify performance groups and assign integer id to each
                pgCount = 0;
                XmlReader floorReader;
                XmlReader dirReader;
                string pgId;
                string fragId;
                while (buildingReader.ReadToFollowing("Floor"))
                {
                    floorReader = reader.ReadSubtree();
                    int directionCount = 0;
                    floorReader.ReadToDescendant("FloorNum");
                    int analysisStorey = floorReader.ReadElementContentAsInt();
                    while (floorReader.ReadToFollowing("Direction"))
                    {
                        dirReader = reader.ReadSubtree();
                        while (dirReader.ReadToFollowing("PerformanceGroup"))
                        {                           
                            dirReader.ReadToDescendant("Id");
                            pgId = dirReader.ReadElementContentAsString();
                            pgIdIndexes.Add(pgId, pgCount);

                            dirReader.ReadToFollowing("FragilityType");
                            fragId = buildingReader.ReadElementContentAsString();
                            pgFragilities.Add(pgId, fragId);

                            pgStoreyDirection.Add(pgId, (analysisStorey, directionCount));

                            pgCount++;
                        }
                        directionCount++;
                    }
                }
                    

                // Still inside <Project/> read analysis series names
                projectReader.ReadToFollowing("AnalysisCases");
                using XmlReader analysisCasesReader = projectReader.ReadSubtree();
                analysisCasesReader.ReadToFollowing("MinPointMAFE");
                startMAFE = analysisCasesReader.ReadElementContentAsDouble();
                //analysisCasesReader.ReadToFollowing("MaxPointMAFE"); // Max MAFE is right after
                endMAFE = analysisCasesReader.ReadElementContentAsDouble();
                int aCount = 0;
                int numReal = 0;
                string analysisName;
                double analysisMAFE;
                while (analysisCasesReader.Read())
                {
                    if (analysisCasesReader.NodeType == XmlNodeType.Element && analysisCasesReader.Name == "Analysis")
                    {
                        analysisCasesReader.ReadToDescendant("AnalysisName");
                        analysisName = analysisCasesReader.ReadElementContentAsString();
                        analysisCasesReader.ReadToNextSibling("MAFE");
                        analysisMAFE = analysisCasesReader.ReadElementContentAsDouble();
                        analysisCasesReader.ReadToNextSibling("NumRealizations");
                        numReal = analysisCasesReader.ReadElementContentAsInt();
                        analysisResults.Add(new AnalysisRunResult(aCount, analysisName, analysisMAFE, numReal));
                        aCount++;
                    }
                }

                totalRecordNum = aCount * numReal * pgCount; // All analyses have same number of realizations
                recordCount = 0;
                recordCountUpdate = 0;
                // Get damage states for each performance group per analysis
                XmlReader individualAnalysisReader;
                XmlReader realizationReader;
                XmlReader pgReader;
                float repairCost;
                float quantity;
                string Id = string.Empty;
                byte analysisNum;
                int realNum;
                int thisRealizationPgCount;
                DamageState ds;
                int currentRealNum;
                while (reader.ReadToFollowing("Analysis"))
                {
                    individualAnalysisReader = reader.ReadSubtree();
                    individualAnalysisReader.ReadToDescendant("AnalysisNum");

                    byte currentAnalysisNum = (byte)individualAnalysisReader.ReadElementContentAsInt();
                    AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault();
                    currentRealNum = currentAnalysisResult.NumberOfRealizations;
                    DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];                    
                    float[,] currentRepairCosts = new float[pgCount, currentRealNum];
                    
                    while (individualAnalysisReader.Read())
                    {
                        if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
                        {
                            realizationReader = individualAnalysisReader.ReadSubtree();                            
                            realizationReader.ReadToDescendant("AnalysisNum");
                            analysisNum = (byte)realizationReader.ReadElementContentAsInt();
                            realNum = realizationReader.ReadElementContentAsInt();
                            thisRealizationPgCount = 0;

                            while (realizationReader.ReadToFollowing("PG"))
                            {
                                pgReader = realizationReader.ReadSubtree();
                                pgReader.ReadToDescendant("Id");
                                Id = pgReader.ReadElementContentAsString();                                
                                pgReader.ReadToFollowing("NumUnits");
                                quantity = pgReader.ReadElementContentAsFloat();
                                pgQuantities.TryAdd(Id, quantity);

                                if (pgReader.ReadToFollowing("DamageState"))
                                {
                                    pgReader.ReadToDescendant("DSNum"); //Considering just the first. It ignores following simultaneous damage states
                                    sbyte DSNum = (sbyte)pgReader.ReadElementContentAsInt();
                                    ds = DSNum == (sbyte)0 ? DamageState.NoDamage : (DamageState)DSNum;
                                    currentDamageStates[pgIdIndexes[Id], realNum] = ds;
                                    
                                    repairCost = 0;
                                    while (pgReader.ReadToFollowing("FinalCost")) //Accounting for simultaneous damage state
                                    {
                                        repairCost += pgReader.ReadElementContentAsFloat();
                                    }
                                    currentRepairCosts[pgIdIndexes[Id], realNum] = repairCost * quantity;
                                }
                                else
                                {
                                    currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
                                }
                                Id = string.Empty;
                                recordCount++;
                                recordCountUpdate = (int)Math.Floor((double)recordCount / (double)totalRecordNum * 100.0);
                                progress.Report(recordCountUpdate);
                                
                                thisRealizationPgCount++;
                                if (thisRealizationPgCount == pgCount)
                                {
                                    break;
                                }
                            }

                            //Overall realization results
                            realizationReader.ReadToFollowing("CollapseCost");
                            double collapsedRepairCost = realizationReader.ReadElementContentAsDouble();
                            realizationReader.ReadToFollowing("IsCollapsed");
                            bool isCollapsed = realizationReader.ReadElementContentAsString()
                                                                .Trim()
                                                                .ToLower() == "true";
                            realizationReader.ReadToFollowing("ResidualDriftFail");
                            bool residualDriftFailed = realizationReader.ReadElementContentAsString()
                                                                        .Trim()
                                                                        .ToLower() == "true";
                            if (isCollapsed || collapsedRepairCost > 0.0)
                            {
                                currentAnalysisResult.CollapseFailed[realNum] = isCollapsed;
                                currentAnalysisResult.TotalRepairCost[realNum] = collapsedRepairCost;
                            }
                            if (residualDriftFailed)
                            {
                                currentAnalysisResult.ResidualDriftFailed[realNum] = residualDriftFailed;
                                currentAnalysisResult.TotalRepairCost[realNum] = replacementCost;
                            }
                        }
                    }

                    damageStates.Add(currentAnalysisResult, currentDamageStates);
                    repairCosts.Add(currentAnalysisResult, currentRepairCosts);
                }
            }
            return new PerformanceGroupResultMatrix
            {
                DateMultiplier = dateMultiplier,
                RegionMultiplier = regionMultiplier,
                ReplacementCost = replacementCost,
                StartMAFE = startMAFE,
                EndMAFE = endMAFE,
                PerformanceGroupIdIndexes = pgIdIndexes,
                PerformanceGroupFragilityIds = pgFragilities,
                PerformanceGroupStoreyDirection = pgStoreyDirection,
                PerformanceGroupQuantities = pgQuantities,
                DamageStates = damageStates,
                RepairCosts = repairCosts
            };
        }


        public static Dictionary<AnalysisRunResult, Dictionary<int, List<PerformanceGroupRealizationResult>>> GetPactResultObjects(PactResultMatrix pactResultMatrix)
        {
            Dictionary<AnalysisRunResult, Dictionary<int, List<PerformanceGroupRealizationResult>>> pactPerformanceGroupsResults = new();

            foreach (AnalysisRunResult analysis in pactResultMatrix.AnalysisSeries)
            {
                pactPerformanceGroupsResults.TryAdd(analysis, new Dictionary<int, List<PerformanceGroupRealizationResult>>());

                pactResultMatrix.PerformanceGroupResultMatrix.DamageStates.TryGetValue(analysis, out DamageState[,]? damageStates);

                pactResultMatrix.PerformanceGroupResultMatrix.RepairCosts.TryGetValue(analysis, out float[,]? repairCosts);

                if (damageStates is not null && repairCosts is not null)
                {
                    //TODO: write function to compute expected contribution of PGs (mean value of loss)
                    int pgCount = damageStates.GetLength(0);
                    int realizationsCount = damageStates.GetLength(1);
                    int[] realizationNumber = Enumerable.Range(1, realizationsCount).ToArray();
                    List<string> pgIds = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Select(id => id.Key).ToList();
                    double replacementCost = pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost;

                    for (int j = 0; j < realizationsCount; j++)
                    {
                        float totalRepairCost = Enumerable.Range(0, pgCount).Select(i => repairCosts[i, j]).Sum();
                        float repairCostRatio = (totalRepairCost == 0.0f) ? 0.0f : 1 / totalRepairCost;

                        List<PerformanceGroupRealizationResult> pgResults = new();

                        foreach (string pgId in pgIds)
                        {
                            int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                            string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                            (int, int) analysisStoreyDir = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                            float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                            pgResults.Add(new PerformanceGroupRealizationResult
                            {
                                RealizationNumber = realizationNumber[j],
                                Id = pgId,
                                FragilityId = pgFragility,
                                AnalysisStorey = analysisStoreyDir.Item1,
                                Direction = NumberToDirection(analysisStoreyDir.Item2),
                                DamageState = damageStates[pgIndex, j],
                                UnitRepairCost = repairCosts[pgIndex, j] / quantity,
                                RepairCost = repairCosts[pgIndex, j],
                                TotalRepairCostContribution = repairCosts[pgIndex, j] * repairCostRatio,
                                RCpercent = (float)(repairCosts[pgIndex, j] / replacementCost)
                            });
                        }
                        pactPerformanceGroupsResults[analysis].TryAdd(realizationNumber[j], pgResults);
                    }
                    //Mean cost
                    List<PerformanceGroupRealizationResult> pgMeanResults = new();
                    List<DamageState> pgDamageStates = new();
                    
                    foreach (string pgId in pgIds)
                    {
                        int pgIndex = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes[pgId];
                        string pgFragility = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupFragilityIds[pgId];
                        (int, int) analysisStoreyDir = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupStoreyDirection[pgId];
                        float quantity = pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupQuantities[pgId];

                        float meanRepairCost = 0.0f;
                        float meanRepairCostContribution = 0.0f;

                        for (int j = 0; j < realizationsCount; j++)
                        {
                            float totalRepairCost = Enumerable.Range(0, pgCount).Select(i => repairCosts[i, j]).Sum(); //TODO: check the correctness of this
                            float repairCostRatio = (totalRepairCost == 0.0f) ? 0.0f : 1 / totalRepairCost;
                            meanRepairCost += repairCosts[pgIndex, j] / realizationsCount;
                            meanRepairCostContribution += repairCosts[pgIndex, j] * repairCostRatio / realizationsCount;
                            pgDamageStates.Add(damageStates[pgIndex, j]);
                        }
                        DamageState mostFrequentDamageState = pgDamageStates.GroupBy(d => d)
                                                                            .OrderByDescending(grp => grp.Count())
                                                                            .Select(grp => grp.Key)
                                                                            .First();

                        pgMeanResults.Add(new PerformanceGroupRealizationResult
                        {
                            RealizationNumber = 0,
                            Id = pgId,
                            FragilityId = pgFragility,
                            AnalysisStorey = analysisStoreyDir.Item1,
                            Direction = NumberToDirection(analysisStoreyDir.Item2),
                            DamageState = mostFrequentDamageState,
                            UnitRepairCost = meanRepairCost / quantity,
                            RepairCost = meanRepairCost,
                            TotalRepairCostContribution = meanRepairCostContribution,
                            RCpercent = (float)(meanRepairCost / replacementCost)
                        });
                        pgDamageStates.Clear();
                    }
                    pactPerformanceGroupsResults[analysis].TryAdd(0, pgMeanResults);
                }
            }
            return pactPerformanceGroupsResults;
        }


        public static List<double> ComputeMafeIntervals(PactResultMatrix pactResultMatrix) //TODO: return a dictionary<analysis, deltaMafe>
        {
            double startMAFE = pactResultMatrix!.PerformanceGroupResultMatrix.StartMAFE;
            double endMAFE = pactResultMatrix!.PerformanceGroupResultMatrix.EndMAFE;
            List<double> analysisMAFE = pactResultMatrix.AnalysisSeries.Select(a => a.MAFE).ToList();
            List<double> mafeIntervals = new();
            //double lastMidPoint = (startMAFE + analysisMAFE[0]) * 0.5;
            double dL = (analysisMAFE[0] - analysisMAFE[1]) * 0.5;
            double lastMidPoint = analysisMAFE[0] + dL;
            double nextMidPoint;
            double interval;
            for (int i = 0; i < analysisMAFE.Count - 1; i++)
            {
                nextMidPoint = (analysisMAFE[i] + analysisMAFE[i + 1]) * 0.5;
                interval = Math.Abs(nextMidPoint - lastMidPoint);
                mafeIntervals.Add(interval);
                lastMidPoint = nextMidPoint;
            }
            dL = lastMidPoint - analysisMAFE.Last();
            nextMidPoint = analysisMAFE.Last() - dL;
            interval = Math.Abs(nextMidPoint - lastMidPoint);
            mafeIntervals.Add(interval);
            return mafeIntervals;
        }

        public static Direction NumberToDirection(int direction)
        {
            return direction switch
            {
                0 => Direction.Dir1,
                1 => Direction.Dir2,
                2 => Direction.NonDir,
                _ => Direction.Unknown
            };
        }
    }

    public enum DamageState : sbyte
    {
        Unknown = -1,
        NoDamage = -2,
        DS1 = 1,
        DS2 = 2,
        DS3 = 3,
        DS4 = 4,
        DS5 = 5,
        DS6 = 6 //I think the highest is DS4. TODO: Validate
    }

    public enum Direction
    {
        Dir1 = 1,
        Dir2 = 2,
        NonDir = 3,
        Unknown = 4
    }
}
