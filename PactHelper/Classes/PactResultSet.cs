using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PactHelper.Classes
{
    public class PactResultSet
    {
        public int AnalysisNumber { get; set; }
        public int RealizationNumber { get; set; }
        public int FloorNumber { get; set; }
        public int Direction { get; set; }
        public string PerformanceGroupId { get; set; }
        public int DamageState { get; set; }

        public static IEnumerable<PactResultSet> ReadResultsFromXmlFile(string xmlFileName)
        {
            //var results = XDocument.Load(xmlFileName);
            var resultsSet = XDocument.Load(xmlFileName).Descendants("ResultSet").FirstOrDefault();
            var analysisSeries = resultsSet.Elements("Analysis");
            List<PactResultSet> results = new();

            foreach (XElement analysis in analysisSeries)
            {
                int analysisNumb = Int32.Parse(analysis.Element("AnalysisNum").Value);                
                List<XElement> analysisRealizations = analysis.Elements("Realization").ToList();
                foreach (XElement realization in analysisRealizations)
                {
                    int realNum = Int32.Parse(realization.Element("RealizationNum").Value);                    
                    var floors = realization.Elements("Floor");
                    foreach (var floor in floors)
                    {
                        int floorNum = Int32.Parse(floor.Element("FloorNum").Value);                        
                        var directions = floor.Elements("Direction");
                        foreach (var dir in directions)
                        {
                            int dirNum = Int32.Parse(dir.Element("DirNum").Value);
                            var PGs = dir.Elements("PG");
                            foreach (var pg in PGs)
                            {
                                string fragId = pg.Element("FragID").Value;
                                string Id = pg.Element("Id") is XElement pgId ? pgId.Value : $"Id not found ({fragId})";
                                XElement firstItemGroup = pg.Element("ItemGroup");
                                XElement DSgroup = firstItemGroup.Element("DSGroup");
                                XElement damageState = DSgroup.Element("DamageState");
                                if (damageState is not null)
                                {                                    
                                    int DSNum = Int32.Parse(damageState.Element("DSNum").Value);
                                    results.Add(new PactResultSet
                                    {
                                        AnalysisNumber = analysisNumb,
                                        RealizationNumber = realNum,
                                        FloorNumber = floorNum,
                                        Direction = dirNum,
                                        PerformanceGroupId = Id,
                                        DamageState = DSNum
                                    });
                                }
                                else
                                {
                                    results.Add(new PactResultSet
                                    {
                                        AnalysisNumber = analysisNumb,
                                        RealizationNumber = realNum,
                                        FloorNumber = floorNum,
                                        Direction = dirNum,
                                        PerformanceGroupId = Id,
                                        DamageState = 0
                                    });
                                }

                            }
                        }
                    }
                }
            }
            return results;
        }
    }

    
    
}
