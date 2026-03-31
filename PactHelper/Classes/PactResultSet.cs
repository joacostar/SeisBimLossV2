using System.Data;
using System.Xml;

namespace PactHelper.Classes
{
    public class PactResultMatrix
    {
        public List<AnalysisRunResult> AnalysisSeries { get; set; } = [];
        public PerformanceGroupResultMatrix PerformanceGroupResultMatrix { get; set; } = new();
        public static PactResultMatrix ReadResultsFromXmlFile(string xmlFilePath, IProgress<int>? progress, PactFileType pactFileType)
        {
            var matrix = PerformanceGroupResultMatrix.ReadFromXmlFile(xmlFilePath, progress, pactFileType);
            return new PactResultMatrix
            {
                AnalysisSeries = matrix.DamageStates.Select(dm => dm.Key).ToList(),
                PerformanceGroupResultMatrix = matrix
            };
        }

        public static Dictionary<string, DamageState> PgIdToDamageState(PactResultMatrix pactResults, DamageState[,] damageStates, int realizationIndex)
        {
            return pactResults.PerformanceGroupResultMatrix
                              .PerformanceGroupIdIndexes
                              .ToDictionary(pgIdIndex => pgIdIndex.Key,
                                            pgIdIndex => damageStates[pgIdIndex.Value, realizationIndex]);
        }
    }

    public class AnalysisRunResult
    {
        public int AnalysisNumber { get; set; }
        public string? AnalysisName { get; set; }
        public double Mafe { get; set; }
        public double MafeInterval { get; set; }
        public int NumberOfRealizations { get; set; }
        public bool[] CollapseFailed { get; set; }
        public bool[] ResidualDriftFailed { get; set; }
        public double[] TotalRepairCost { get; set; }
        public override string ToString() => $"{AnalysisNumber} - {AnalysisName}";

        public AnalysisRunResult(int analysisNumber, string? analysisName, double mafe, int numberOfRealizations, bool[] collapseFailed, bool[] residualDriftFailed, double[] totalRepairCost)
        {
            AnalysisNumber = analysisNumber;
            AnalysisName = analysisName;
            Mafe = mafe;
            NumberOfRealizations = numberOfRealizations;
            CollapseFailed = collapseFailed;
            ResidualDriftFailed = residualDriftFailed;
            TotalRepairCost = totalRepairCost;
        }

        public AnalysisRunResult(int analysisNumber, string? analysisName, double mafe, int numberOfRealizations)
        {
            AnalysisNumber = analysisNumber;
            AnalysisName = analysisName;
            Mafe = mafe;
            NumberOfRealizations = numberOfRealizations;
            CollapseFailed = new bool [numberOfRealizations];
            ResidualDriftFailed = new bool[numberOfRealizations];
            TotalRepairCost = new double [numberOfRealizations];
        }
    }

    

    public interface IPerformanceGroupResult
    {
        public object? RealizationNumber { get; set; }
        public string Id { get; set; }
        public string FragilityId { get; set; }
        public int AnalysisStorey { get; set; }
        public Direction Direction { get; set; }
        public DamageState DamageState { get; set; }
        public float NumUnits { get; set; }
        public float UnitRepairCost { get; set; }
        public float RepairCost { get; set; }
        public float TotalRepairCostContribution { get; set; }
        public float ReplacementCostContribution { get; set; }
        public float Eal { get; set; }
        public float EalContribution { get; set; }
    }


    public class PerformanceGroupRealizationResult : IPerformanceGroupResult
    {
        public object? RealizationNumber { get; set; }
        public string Id { get; set; } = String.Empty;
        public string FragilityId { get; set; } = String.Empty;
        public int AnalysisStorey { get; set; }
        public Direction Direction { get; set; }
        public DamageState DamageState { get; set; }
        public float UnitRepairCost { get; set; }
        public float RepairCost { get; set; }
        public float TotalRepairCostContribution { get; set; }
        public float ReplacementCostContribution { get; set; }
        public float Eal { get => 0; set => throw new NotImplementedException(); }
        public float EalContribution { get => 0; set => throw new NotImplementedException(); }
        public float NumUnits { get; set; }
    }

    public interface IPerformanceGroupResultGroup : IPerformanceGroupResult
    {
        public List<string> Ids { get; set; }
    }

    public class PerformanceGroupAnalysisMeanResult : IPerformanceGroupResult
    {
        public object? RealizationNumber { get => "Mean"; set => throw new NotImplementedException(); }
        public string Id { get; set; } = String.Empty;
        public string FragilityId { get; set; } = String.Empty;
        public int AnalysisStorey { get; set; }
        public Direction Direction { get; set; }
        public DamageState DamageState { get; set; }
        public float UnitRepairCost { get; set; }
        public float RepairCost { get; set; }
        public float TotalRepairCostContribution { get; set; }
        public float ReplacementCostContribution { get; set; }
        public float Eal { get => 0; set => throw new NotImplementedException(); }
        public float EalContribution { get => 0; set => throw new NotImplementedException(); }
        public float NumUnits { get; set; }
    }


    public class PerformanceGroupTimeBasedResult : IPerformanceGroupResult
    {
        public object? RealizationNumber { get => "Time-Based"; set => throw new NotImplementedException(); }
        public string Id { get; set; } = String.Empty;
        public string FragilityId { get; set; } = String.Empty;
        public int AnalysisStorey { get; set; }
        public Direction Direction { get; set; }
        public DamageState DamageState { get => DamageState.Unknown; set => throw new NotImplementedException(); }
        public float UnitRepairCost { get => 0; set => throw new NotImplementedException(); }
        public float RepairCost { get => 0; set => throw new NotImplementedException(); }
        public float TotalRepairCostContribution { get => 0; set => throw new NotImplementedException(); }
        public float ReplacementCostContribution { get => 0; set => throw new NotImplementedException(); }
        public float Eal { get; set; }
        public float EalContribution { get; set; }
        public float NumUnits { get; set; }
    }

    public class PerformanceGroupRealizationResultGroup : PerformanceGroupRealizationResult, IPerformanceGroupResultGroup
    {
        public List<string> Ids { get; set; }
    }

    public class PerformanceGroupAnalysisMeanResultGroup : PerformanceGroupAnalysisMeanResult, IPerformanceGroupResultGroup
    {
        public List<string> Ids { get; set; }
    }

    public class PerformanceGroupTimeBasedResultGroup : PerformanceGroupTimeBasedResult, IPerformanceGroupResultGroup
    {
        public List<string> Ids { get; set; }
    }


    public class PerformanceGroupResultMatrix
    {
        public double DateMultiplier { get; set; } = 1.0;
        public double RegionMultiplier { get; set; } = 1.0;
        public double ReplacementCost { get; set; }
        public double MaxMafe { get; set; }
        public double MinMafe { get; set; }
        public Dictionary<string, int> PerformanceGroupIdIndexes { get; set; } = [];
        public Dictionary<string, string> PerformanceGroupFragilityIds { get; set; } = [];
        public Dictionary<string, (int Storey, int Dir)> PerformanceGroupStoreyDirection { get; set; } = [];
        public Dictionary<AnalysisRunResult, float[,]> PerformanceGroupQuantities { get; set; } = [];
        public Dictionary<AnalysisRunResult, DamageState[,]> DamageStates { get; set; } = [];
        public Dictionary<AnalysisRunResult, float[,]> RepairCosts { get; set; } = [];
        public static PerformanceGroupResultMatrix ReadFromXmlFile(string filePath, IProgress<int>? progress, PactFileType pactFileType)
        {
            progress?.Report(0);
            double dateMultiplier = 1.0;
            double regionMultiplier = 1.0;
            double replacementCost;
            double startMAFE;
            double endMAFE;
            Dictionary<string, int> pgIdIndexes = [];
            Dictionary<string, string> pgFragilities = [];
            Dictionary<string, (int,int)> pgStoreyDirection = [];
            Dictionary<AnalysisRunResult, float[,]> pgQuantities = [];
            Dictionary<AnalysisRunResult, DamageState[,]> damageStates = [];
            Dictionary<AnalysisRunResult, float[,]> repairCosts = [];
            List<AnalysisRunResult> analysisResults = [];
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
                    floorReader = buildingReader.ReadSubtree();
                    int directionCount = 0;
                    floorReader.ReadToDescendant("FloorNum");
                    int analysisStorey = floorReader.ReadElementContentAsInt();
                    while (floorReader.ReadToFollowing("Direction"))
                    {
                        dirReader = floorReader.ReadSubtree();
                        while (dirReader.ReadToFollowing("PerformanceGroup"))
                        {
                            switch (pactFileType)
                            {
                                case PactFileType.BimAnalysis:
                                    dirReader.ReadToDescendant("Id");
                                    pgId = dirReader.ReadElementContentAsString();
                                    break;
                                default:
                                    pgId = $"{pgCount}";
                                    break;
                            };
                            pgIdIndexes.Add(pgId, pgCount);
                            dirReader.ReadToFollowing("FragilityType");
                            fragId = dirReader.ReadElementContentAsString();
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
                XmlReader performanceGroupReader;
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
                    AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault()!;
                    currentRealNum = currentAnalysisResult.NumberOfRealizations;
                    DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];                    
                    float[,] currentRepairCosts = new float[pgCount, currentRealNum];
                    float[,] currentQuantities = new float[pgCount, currentRealNum];

                    while (individualAnalysisReader.Read())
                    {
                        int pactStandardPgNum = 0;
                        if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
                        {
                            realizationReader = individualAnalysisReader.ReadSubtree();                            
                            realizationReader.ReadToDescendant("AnalysisNum");
                            analysisNum = (byte)realizationReader.ReadElementContentAsInt();
                            realNum = realizationReader.ReadElementContentAsInt();
                            thisRealizationPgCount = 0;

                            while (realizationReader.ReadToFollowing("PG"))
                            {
                                performanceGroupReader = realizationReader.ReadSubtree();
                                switch (pactFileType)
                                {
                                    case PactFileType.BimAnalysis:
                                        performanceGroupReader.ReadToDescendant("Id");
                                        Id = performanceGroupReader.ReadElementContentAsString();
                                        break;
                                    default:
                                        Id = $"{pactStandardPgNum}";
                                        break;
                                }
                                performanceGroupReader.ReadToFollowing("NumUnits");
                                quantity = performanceGroupReader.ReadElementContentAsFloat();
                                currentQuantities[pgIdIndexes[Id], realNum] = quantity;

                                if (performanceGroupReader.ReadToFollowing("DamageState"))
                                {
                                    performanceGroupReader.ReadToDescendant("DSNum"); //Considering just the first. It ignores following simultaneous damage states
                                    sbyte DSNum = (sbyte)performanceGroupReader.ReadElementContentAsInt();
                                    ds = (DSNum == 0) ? DamageState.NoDamage : (DamageState)DSNum;
                                    currentDamageStates[pgIdIndexes[Id], realNum] = ds;
                                    
                                    repairCost = 0;
                                    while (performanceGroupReader.ReadToFollowing("FinalCost")) //Accounting for simultaneous damage state
                                    {
                                        repairCost += performanceGroupReader.ReadElementContentAsFloat();
                                    }
                                    currentRepairCosts[pgIdIndexes[Id], realNum] = repairCost * quantity;
                                }
                                else
                                {
                                    currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
                                }
                                Id = string.Empty;
                                recordCount++;
                                recordCountUpdate = (int)Math.Floor(recordCount / ((double)totalRecordNum) * 100.0);
                                progress?.Report(recordCountUpdate);
                                //progress(recordCountUpdate);

                                thisRealizationPgCount++;
                                if (thisRealizationPgCount == pgCount)
                                {
                                    break;
                                }
                                pactStandardPgNum++;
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
                    pgQuantities.Add(currentAnalysisResult, currentQuantities);
                }
            }
            return new PerformanceGroupResultMatrix
            {
                DateMultiplier = dateMultiplier,
                RegionMultiplier = regionMultiplier,
                ReplacementCost = replacementCost,
                MaxMafe = startMAFE,
                MinMafe = endMAFE,
                PerformanceGroupIdIndexes = pgIdIndexes,
                PerformanceGroupFragilityIds = pgFragilities,
                PerformanceGroupStoreyDirection = pgStoreyDirection,
                PerformanceGroupQuantities = pgQuantities,
                DamageStates = damageStates,
                RepairCosts = repairCosts
            };
        }

        //Used using statements for all XmlReader objects, but performance was roughly the same (memory footprint was even larger)
        public static PerformanceGroupResultMatrix ReadFromXmlFile2(string filePath, IProgress<int> progress, PactFileType pactFileType)
        {
            progress.Report(0);
            double dateMultiplier = 1.0;
            double regionMultiplier = 1.0;
            double replacementCost;
            double startMAFE;
            double endMAFE;
            Dictionary<string, int> pgIdIndexes = [];
            Dictionary<string, string> pgFragilities = [];
            Dictionary<string, (int, int)> pgStoreyDirection = [];
            Dictionary<AnalysisRunResult, float[,]> pgQuantities = [];
            Dictionary<AnalysisRunResult, DamageState[,]> damageStates = [];
            Dictionary<AnalysisRunResult, float[,]> repairCosts = [];
            List<AnalysisRunResult> analysisResults = [];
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
                //XmlReader floorReader;
                //XmlReader dirReader;
                string pgId;
                string fragId;
                while (buildingReader.ReadToFollowing("Floor"))
                {
                    using (XmlReader floorReader = buildingReader.ReadSubtree())
                    {
                        int directionCount = 0;
                        floorReader.ReadToDescendant("FloorNum");
                        int analysisStorey = floorReader.ReadElementContentAsInt();
                        while (floorReader.ReadToFollowing("Direction"))
                        {
                            using (XmlReader dirReader = floorReader.ReadSubtree())
                            {
                                while (dirReader.ReadToFollowing("PerformanceGroup"))
                                {
                                    switch (pactFileType)
                                    {
                                        case PactFileType.BimAnalysis:
                                            dirReader.ReadToDescendant("Id");
                                            pgId = dirReader.ReadElementContentAsString();
                                            break;
                                        default:
                                            pgId = $"{pgCount}";
                                            break;
                                    };
                                    pgIdIndexes.Add(pgId, pgCount);
                                    dirReader.ReadToFollowing("FragilityType");
                                    fragId = dirReader.ReadElementContentAsString();
                                    pgFragilities.Add(pgId, fragId);

                                    pgStoreyDirection.Add(pgId, (analysisStorey, directionCount));

                                    pgCount++;
                                }
                                directionCount++;
                            } 
                        }
                    }
                }

                int aCount = 0;
                int numReal = 0;
                string analysisName;
                double analysisMAFE;
                // Still inside <Project/> read analysis series names
                projectReader.ReadToFollowing("AnalysisCases");
                using (XmlReader analysisCasesReader = projectReader.ReadSubtree())
                {
                    analysisCasesReader.ReadToFollowing("MinPointMAFE");
                    startMAFE = analysisCasesReader.ReadElementContentAsDouble();
                    //analysisCasesReader.ReadToFollowing("MaxPointMAFE"); // Max MAFE is right after
                    endMAFE = analysisCasesReader.ReadElementContentAsDouble();
                    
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
                }

                totalRecordNum = aCount * numReal * pgCount; // All analyses have same number of realizations
                recordCount = 0;
                recordCountUpdate = 0;
                // Get damage states for each performance group per analysis
                //XmlReader individualAnalysisReader;
                //XmlReader realizationReader;
                //XmlReader performanceGroupReader;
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
                    using (XmlReader individualAnalysisReader = reader.ReadSubtree())
                    {
                        individualAnalysisReader.ReadToDescendant("AnalysisNum");
                        byte currentAnalysisNum = (byte)individualAnalysisReader.ReadElementContentAsInt();
                        AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault()!;
                        currentRealNum = currentAnalysisResult.NumberOfRealizations;
                        DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];
                        float[,] currentRepairCosts = new float[pgCount, currentRealNum];
                        float[,] currentQuantities = new float[pgCount, currentRealNum];

                        while (individualAnalysisReader.Read())
                        {
                            int pactStandardPgNum = 0;
                            if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
                            {
                                using (XmlReader realizationReader = individualAnalysisReader.ReadSubtree())
                                {
                                    realizationReader.ReadToDescendant("AnalysisNum");
                                    analysisNum = (byte)realizationReader.ReadElementContentAsInt();
                                    realNum = realizationReader.ReadElementContentAsInt();
                                    thisRealizationPgCount = 0;

                                    while (realizationReader.ReadToFollowing("PG"))
                                    {
                                        using (XmlReader performanceGroupReader = realizationReader.ReadSubtree())
                                        {
                                            switch (pactFileType)
                                            {
                                                case PactFileType.BimAnalysis:
                                                    performanceGroupReader.ReadToDescendant("Id");
                                                    Id = performanceGroupReader.ReadElementContentAsString();
                                                    break;
                                                default:
                                                    Id = $"{pactStandardPgNum}";
                                                    break;
                                            }
                                            performanceGroupReader.ReadToFollowing("NumUnits");
                                            quantity = performanceGroupReader.ReadElementContentAsFloat();
                                            currentQuantities[pgIdIndexes[Id], realNum] = quantity;

                                            if (performanceGroupReader.ReadToFollowing("DamageState"))
                                            {
                                                performanceGroupReader.ReadToDescendant("DSNum"); //Considering just the first. It ignores following simultaneous damage states
                                                sbyte DSNum = (sbyte)performanceGroupReader.ReadElementContentAsInt();
                                                ds = (DSNum == 0) ? DamageState.NoDamage : (DamageState)DSNum;
                                                currentDamageStates[pgIdIndexes[Id], realNum] = ds;

                                                repairCost = 0;
                                                while (performanceGroupReader.ReadToFollowing("FinalCost")) //Accounting for simultaneous damage state
                                                {
                                                    repairCost += performanceGroupReader.ReadElementContentAsFloat();
                                                }
                                                currentRepairCosts[pgIdIndexes[Id], realNum] = repairCost * quantity;
                                            }
                                            else
                                            {
                                                currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
                                            }
                                            Id = string.Empty;
                                            recordCount++;
                                            recordCountUpdate = (int)Math.Floor(recordCount / ((double)totalRecordNum) * 100.0);
                                            progress.Report(recordCountUpdate);
                                            //progress(recordCountUpdate);

                                            thisRealizationPgCount++;
                                            if (thisRealizationPgCount == pgCount)
                                            {
                                                break;
                                            }
                                            pactStandardPgNum++;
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
                        }

                        damageStates.Add(currentAnalysisResult, currentDamageStates);
                        repairCosts.Add(currentAnalysisResult, currentRepairCosts);
                        pgQuantities.Add(currentAnalysisResult, currentQuantities);
                    }
                    
                }
            }
            return new PerformanceGroupResultMatrix
            {
                DateMultiplier = dateMultiplier,
                RegionMultiplier = regionMultiplier,
                ReplacementCost = replacementCost,
                MaxMafe = startMAFE,
                MinMafe = endMAFE,
                PerformanceGroupIdIndexes = pgIdIndexes,
                PerformanceGroupFragilityIds = pgFragilities,
                PerformanceGroupStoreyDirection = pgStoreyDirection,
                PerformanceGroupQuantities = pgQuantities,
                DamageStates = damageStates,
                RepairCosts = repairCosts
            };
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
        NoDamage = -2,
        Unknown = -1,        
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

    public enum PactFileType
    {
        Standard,
        BimAnalysis
    }
}
