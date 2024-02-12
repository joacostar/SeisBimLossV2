using System.Data;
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

        //public PactResultMatrix(List<AnalysisRunResult> analysisSeries, PerformanceGroupResultMatrix performanceGroupResultMatrix)
        //{
        //    AnalysisSeries = analysisSeries;
        //    PerformanceGroupResultMatrix = performanceGroupResultMatrix;
        //}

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
        public byte AnalysisNumber;
        public string? AnalysisName { get; set; }
        public int NumberOfRealizations { get; set; }

        public override string ToString()
        {
            return $"{AnalysisNumber} - {AnalysisName}";
        }
    }

    //public class PerformanceGroupResult
    //{
    //    public string PerformanceGroupId { get; set; }
    //    public byte FloorNumber { get; set; }
    //    public byte Direction { get; set; }
    //    private Dictionary<AnalysisRunResult, DamageState[]> _damageStates { get; set; }

    //    public PerformanceGroupResult(string id, byte floor, byte dir)
    //    {
    //        PerformanceGroupId = id;
    //        FloorNumber = floor;
    //        Direction = dir;
    //        _damageStates = new Dictionary<AnalysisRunResult, DamageState[]>();
    //    }

    //    public void AddDamageState(AnalysisRunResult analysis, int realizationNum, DamageState ds)
    //    {
    //        if (_damageStates.TryGetValue(analysis, out DamageState[] existingDSs))
    //        {
    //            if (existingDSs.Length >= realizationNum) //Only add sequentially
    //            {
    //                existingDSs[realizationNum] = ds;
    //            }
    //        }
    //        else
    //        {
    //            _damageStates.Add(analysis, new DamageState[analysis.NumberOfRealizations]);
    //            _damageStates[analysis][0] = ds; // realizationNum must be zero if there was not any entry for the analysis
    //        }
    //    }

    //    public void SetDamageStates(AnalysisRunResult analysis, DamageState[] damageStates)
    //    {
    //        if (damageStates.Length != analysis.NumberOfRealizations)
    //        {
    //            throw new ArgumentException("Number of damage states must be equal to number of realizations");
    //        }
    //        else
    //        {
    //            if (_damageStates.ContainsKey(analysis))
    //            {
    //                _damageStates[analysis] = damageStates;
    //            }
    //            else
    //            {
    //                _damageStates.TryAdd(analysis, damageStates);
    //            }
    //        }
    //    }

    //    public DamageState GetDamageState(AnalysisRunResult analysis, int realizationNum)
    //    {
    //        DamageState[] damageStates;
    //        if (_damageStates.TryGetValue(analysis, out damageStates))
    //        {
    //            return damageStates[realizationNum];
    //        }
    //        else
    //        {
    //            return DamageState.Unknown;
    //        }
    //    }
    //}
    

    //TODO: use this to create a list of observableCollection to show results per realization
    public class PerformanceGroupRealizationResult
    {
        public int RealizationNumber { get; set; }
        public string Id { get; set; } = String.Empty;
        public DamageState DamageState { get; set; }
        public float UnitRepairCost { get; set; }
        public float TotalRepairCost { get; set; }
    }


    public class PerformanceGroupResultMatrix
    {
        public Dictionary<string, int> PerformanceGroupIdIndexes { get; set; } = new();
        public Dictionary<string, float> PerformanceGroupQuantities { get; set; } = new();
        public Dictionary<AnalysisRunResult, DamageState[,]> DamageStates { get; set; } = new();
        public Dictionary<AnalysisRunResult, float[,]> RepairCosts { get; set; } = new();

        //TODO: add property to store "final (unit) cost"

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
        public static PerformanceGroupResultMatrix ReadFromXmlFile(string filePath, IProgress<int> progress)
        {
            progress.Report(0);
            XElement tempPGelement;
            Dictionary<string, int> pgIdIndexes = new();
            Dictionary<AnalysisRunResult, DamageState[,]> damageStates = new();
            List<AnalysisRunResult> analysisResults = new();
            int totalRecordNum;
            int recordCount;
            int recordCountUpdate;
            int pgCount;
            var settings =
            new XmlReaderSettings
            {
                ConformanceLevel = ConformanceLevel.Fragment,
                IgnoreWhitespace = true
            };
            using (XmlReader reader = XmlReader.Create(filePath, settings))
            {
                reader.ReadToFollowing("Project");
                XmlReader projectReader = reader.ReadSubtree();
                projectReader.ReadToFollowing("Building");
                XmlReader buildingReader = projectReader.ReadSubtree();

                // Inside <Building/> identify performance groups and assign integer id to each
                pgCount = 0;
                while (buildingReader.ReadToFollowing("PerformanceGroup"))
                {
                    buildingReader.ReadToDescendant("Id");
                    var pgId = buildingReader.ReadElementContentAsString();
                    pgIdIndexes.Add(pgId, pgCount);
                    pgCount++;                    
                }
                
                // Still inside <Building/> read analysis series names
                projectReader.ReadToFollowing("AnalysisCases");
                XmlReader analysisCasesReader = projectReader.ReadSubtree();
                byte aCount = 0;
                int numReal = 0;
                while (analysisCasesReader.Read())
                {
                    if (analysisCasesReader.NodeType == XmlNodeType.Element && analysisCasesReader.Name == "Analysis")
                    {
                        analysisCasesReader.ReadToDescendant("AnalysisName");
                        string analysisName = analysisCasesReader.ReadElementContentAsString();
                        analysisCasesReader.ReadToNextSibling("NumRealizations");
                        numReal = analysisCasesReader.ReadElementContentAsInt();
                        analysisResults.Add(new AnalysisRunResult
                        {
                            AnalysisName = analysisName,
                            AnalysisNumber = aCount,
                            NumberOfRealizations = numReal
                        });
                        aCount++;
                    }
                }
                totalRecordNum = aCount * numReal * pgCount; // All analyses have same number of realizations
                recordCount = 0;
                recordCountUpdate = 0;
                // Get damage states for each performance group per analysis
                while (reader.ReadToFollowing("Analysis"))
                {
                    XmlReader individualAnalysisReader = reader.ReadSubtree();
                    individualAnalysisReader.ReadToDescendant("AnalysisNum");
                    
                    byte currentAnalysisNum = (byte)individualAnalysisReader.ReadElementContentAsInt();
                    AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault();
                    int currentRealNum = currentAnalysisResult.NumberOfRealizations;
                    DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];
                    while (individualAnalysisReader.ReadToFollowing("Realization"))
                    //while (individualAnalysisReader.Read())
                    {
                        //if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
                        //{
                        var realizationReader = individualAnalysisReader.ReadSubtree();
                            realizationReader.ReadToDescendant("AnalysisNum");
                            byte analysisNum = (byte)realizationReader.ReadElementContentAsInt();
                            int realNum = realizationReader.ReadElementContentAsInt();

                            while (realizationReader.ReadToFollowing("PG"))
                            {
                                tempPGelement = XElement.Load(realizationReader.ReadSubtree());
                                string Id = tempPGelement.Element("Id").Value;
                                //realizationReader.ReadToDescendant("Id");
                                //string Id = realizationReader.ReadElementContentAsString();
                            
                                XElement damageState = tempPGelement.Descendants("DamageState").FirstOrDefault();
                                if (damageState != null)
                                //if (realizationReader.ReadToFollowing("DamageState"))
                                {
                                    sbyte DSNum = (sbyte)Int32.Parse(damageState.Element("DSNum").Value);
                                    //realizationReader.ReadToDescendant("DSNum");
                                    //sbyte DSNum = (sbyte)realizationReader.ReadElementContentAsInt();
                                    //DSNum = DSNum == (sbyte)0 ? (sbyte)-2 : DSNum;
                                    currentDamageStates[pgIdIndexes[Id], realNum] = (DamageState)(DSNum == (sbyte)0 ? (sbyte)-2 : DSNum);
                                }
                                else
                                {
                                    currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
                                }
                                recordCount++;
                                recordCountUpdate = (int)Math.Floor((double)recordCount / (double)totalRecordNum * 100.0);
                                progress.Report(recordCountUpdate);
                            }
                        //}
                    }

                    damageStates.Add(currentAnalysisResult, currentDamageStates);
                }
            }
            return new PerformanceGroupResultMatrix
            {
                PerformanceGroupIdIndexes = pgIdIndexes,
                DamageStates = damageStates,
            };
        }

        // About twice as fast as the previous one
        public static PerformanceGroupResultMatrix ReadFromXmlFile2(string filePath, IProgress<int> progress)
        {
            progress.Report(0);
            XElement tempPGelement;
            Dictionary<string, int> pgIdIndexes = new();
            Dictionary<AnalysisRunResult, DamageState[,]> damageStates = new();
            List<AnalysisRunResult> analysisResults = new();
            int totalRecordNum;
            int recordCount;
            int recordCountUpdate;
            int pgCount;
            var settings =
            new XmlReaderSettings
            {
                ConformanceLevel = ConformanceLevel.Fragment,
                IgnoreWhitespace = true
            };
            using (XmlReader reader = XmlReader.Create(filePath, settings))
            {
                reader.ReadToFollowing("Project");
                XmlReader projectReader = reader.ReadSubtree();
                projectReader.ReadToFollowing("Building");
                XmlReader buildingReader = projectReader.ReadSubtree();

                // Inside <Building/> identify performance groups and assign integer id to each
                pgCount = 0;
                while (buildingReader.ReadToFollowing("PerformanceGroup"))
                {
                    buildingReader.ReadToDescendant("Id");
                    var pgId = buildingReader.ReadElementContentAsString();
                    pgIdIndexes.Add(pgId, pgCount);
                    pgCount++;
                }

                // Still inside <Building/> read analysis series names
                projectReader.ReadToFollowing("AnalysisCases");
                XmlReader analysisCasesReader = projectReader.ReadSubtree();
                byte aCount = 0;
                int numReal = 0;
                while (analysisCasesReader.Read())
                {
                    if (analysisCasesReader.NodeType == XmlNodeType.Element && analysisCasesReader.Name == "Analysis")
                    {
                        analysisCasesReader.ReadToDescendant("AnalysisName");
                        string analysisName = analysisCasesReader.ReadElementContentAsString();
                        analysisCasesReader.ReadToNextSibling("NumRealizations");
                        numReal = analysisCasesReader.ReadElementContentAsInt();
                        analysisResults.Add(new AnalysisRunResult
                        {
                            AnalysisName = analysisName,
                            AnalysisNumber = aCount,
                            NumberOfRealizations = numReal
                        });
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
                while (reader.ReadToFollowing("Analysis"))
                {
                    individualAnalysisReader = reader.ReadSubtree();
                    individualAnalysisReader.ReadToDescendant("AnalysisNum");

                    byte currentAnalysisNum = (byte)individualAnalysisReader.ReadElementContentAsInt();
                    AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault();
                    int currentRealNum = currentAnalysisResult.NumberOfRealizations;
                    DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];
                    sbyte ds;
                    while (individualAnalysisReader.ReadToFollowing("Realization"))
                    //while (individualAnalysisReader.Read())
                    {
                        //if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
                        //{
                        realizationReader = individualAnalysisReader.ReadSubtree();
                        realizationReader.ReadToDescendant("AnalysisNum");
                        byte analysisNum = (byte)realizationReader.ReadElementContentAsInt();
                        int realNum = realizationReader.ReadElementContentAsInt();

                        while (realizationReader.ReadToFollowing("PG"))
                        {
                            pgReader = realizationReader.ReadSubtree();
                            pgReader.ReadToDescendant("Id");
                            string Id = pgReader.ReadElementContentAsString();
                            
                            if (pgReader.ReadToFollowing("DamageState"))
                            {
                                pgReader.ReadToDescendant("DSNum");
                                sbyte DSNum = (sbyte)pgReader.ReadElementContentAsInt();
                                ds = DSNum == (sbyte)0 ? (sbyte)-2 : DSNum;
                                currentDamageStates[pgIdIndexes[Id], realNum] = (DamageState)(ds);
                            }
                            else
                            {
                                currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
                            }
                            recordCount++;
                            recordCountUpdate = (int)Math.Floor((double)recordCount / (double)totalRecordNum * 100.0);
                            progress.Report(recordCountUpdate);
                        }
                        //}
                    }

                    damageStates.Add(currentAnalysisResult, currentDamageStates);
                }
            }
            return new PerformanceGroupResultMatrix
            {
                PerformanceGroupIdIndexes = pgIdIndexes,
                DamageStates = damageStates,
            };
        }

        // This one seems to be slightly faster than the previous one        
        public static PerformanceGroupResultMatrix ReadFromXmlFile3(string filePath, IProgress<int> progress)
        {
            progress.Report(0);
            Dictionary<string, int> pgIdIndexes = new();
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
                XmlReader projectReader = reader.ReadSubtree();
                projectReader.ReadToFollowing("Building");
                XmlReader buildingReader = projectReader.ReadSubtree();

                // Inside <Building/> identify performance groups and assign integer id to each
                pgCount = 0;
                while (buildingReader.ReadToFollowing("PerformanceGroup"))
                {
                    buildingReader.ReadToDescendant("Id");
                    var pgId = buildingReader.ReadElementContentAsString();
                    pgIdIndexes.Add(pgId, pgCount);
                    pgCount++;
                }

                // Still inside <Building/> read analysis series names
                projectReader.ReadToFollowing("AnalysisCases");
                XmlReader analysisCasesReader = projectReader.ReadSubtree();
                byte aCount = 0;
                int numReal = 0;
                while (analysisCasesReader.Read())
                {
                    if (analysisCasesReader.NodeType == XmlNodeType.Element && analysisCasesReader.Name == "Analysis")
                    {
                        analysisCasesReader.ReadToDescendant("AnalysisName");
                        string analysisName = analysisCasesReader.ReadElementContentAsString();
                        analysisCasesReader.ReadToNextSibling("NumRealizations");
                        numReal = analysisCasesReader.ReadElementContentAsInt();
                        analysisResults.Add(new AnalysisRunResult
                        {
                            AnalysisName = analysisName,
                            AnalysisNumber = aCount,
                            NumberOfRealizations = numReal
                        });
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
                while (reader.ReadToFollowing("Analysis"))
                {
                    individualAnalysisReader = reader.ReadSubtree();
                    individualAnalysisReader.ReadToDescendant("AnalysisNum");

                    byte currentAnalysisNum = (byte)individualAnalysisReader.ReadElementContentAsInt();
                    AnalysisRunResult currentAnalysisResult = analysisResults.Where(a => a.AnalysisNumber == currentAnalysisNum).FirstOrDefault();
                    int currentRealNum = currentAnalysisResult.NumberOfRealizations;
                    DamageState[,] currentDamageStates = new DamageState[pgCount, currentRealNum];
                    DamageState ds;
                    float[,] currentRepairCosts = new float[pgCount, currentRealNum];
                    float repairCost;
                    float quantity;
                    string Id = string.Empty;


                    while (individualAnalysisReader.Read())
                    {
                        if (individualAnalysisReader.NodeType == XmlNodeType.Element && individualAnalysisReader.Name == "Realization")
                        {
                            realizationReader = individualAnalysisReader.ReadSubtree();
                            realizationReader.ReadToDescendant("AnalysisNum");
                            byte analysisNum = (byte)realizationReader.ReadElementContentAsInt();
                            int realNum = realizationReader.ReadElementContentAsInt();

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
                                    pgReader.ReadToDescendant("DSNum");
                                    sbyte DSNum = (sbyte)pgReader.ReadElementContentAsInt();
                                    ds = DSNum == (sbyte)0 ? DamageState.NoDamage : (DamageState)DSNum;
                                    currentDamageStates[pgIdIndexes[Id], realNum] = ds;

                                    pgReader.ReadToFollowing("FinalCost");
                                    repairCost = pgReader.ReadElementContentAsFloat();
                                    currentRepairCosts[pgIdIndexes[Id], realNum] = repairCost * quantity;
                                }
                                else
                                {
                                    currentDamageStates[pgIdIndexes[Id], realNum] = DamageState.NoDamage;
                                }
                                recordCount++;
                                recordCountUpdate = (int)Math.Floor((double)recordCount / (double)totalRecordNum * 100.0);
                                progress.Report(recordCountUpdate);
                                Id = string.Empty;
                            }
                        }
                    }

                    damageStates.Add(currentAnalysisResult, currentDamageStates);
                    repairCosts.Add(currentAnalysisResult, currentRepairCosts);
                }
            }
            return new PerformanceGroupResultMatrix
            {
                PerformanceGroupIdIndexes = pgIdIndexes,
                PerformanceGroupQuantities = pgQuantities,
                DamageStates = damageStates,
                RepairCosts = repairCosts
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
    
}
