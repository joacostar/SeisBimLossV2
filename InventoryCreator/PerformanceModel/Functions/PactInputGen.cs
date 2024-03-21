using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml.Serialization;
using InventoryCreator.PerformanceModel.InventoryClasses;
using InventoryCreator.PerformanceModel.StructuralAnalysis;
using PactHelper.Classes;
//using PactHelper.ResultsClasses;
using static InventoryCreator.PerformanceModel.Functions.FragilityUtils;

namespace InventoryCreator.PerformanceModel.Functions
{
    public class EdpArrayParameter
    {
        public NodeResponseType EdpType { get; set; }
        public int NodeNumber { get; set; }
        public PlanDirection? Direction { get; set; }
    }

    public static class PactInputGen
    {
        public static IEnumerable<PerformanceGroup> InventoryItemToPactPG(IEnumerable<InventoryItem> items, string populationName, double quantityUncertainty = 0.0, double correlationCoeff = 1.0)
        {
            List<PerformanceGroup> performanceGroups = new();

            Dictionary<InventoryItem, NodeResponseType?> edps =
                items.ToDictionary(item => item,
                                   item => NodeResponseTypeFromFragilityCode(item.Classification!));

            foreach (InventoryItem item in items)
            {
                int storeyNum = (int)item!.Storey!;

                if (edps[item] is NodeResponseType edpType)
                {
                    switch (InventoryItem.ItemIsDirectional(item))
                    {
                        case true:
                            if (item.NormalizedQuantityX is double qx && qx > 0.0)
                            {
                                performanceGroups.Add(new PerformanceGroup
                                {
                                    Id = $"{item.PerformanceGroup}X",
                                    Storey = storeyNum,
                                    Direction = PlanDirection.X,
                                    Quantity = qx,
                                    PopulationModelName = populationName,
                                    QuantityUncertainty = quantityUncertainty,
                                    Correlation = correlationCoeff,
                                    EdpGroupName = CreateEdpGroupName(edpType, item.NodeNumber),
                                    FragilityType = item.Classification!,
                                });
                            }
                            if (item.NormalizedQuantityY is double qy && qy > 0.0)
                            {
                                performanceGroups.Add(new PerformanceGroup
                                {
                                    Id = $"{item.PerformanceGroup}Y",
                                    Storey = storeyNum,
                                    Direction = PlanDirection.Y,
                                    Quantity = qy,
                                    PopulationModelName = populationName,
                                    QuantityUncertainty = quantityUncertainty,
                                    Correlation = correlationCoeff,
                                    EdpGroupName = CreateEdpGroupName(edpType, item.NodeNumber),
                                    FragilityType = item.Classification!,
                                });
                            }
                            break;
                        case false:
                            if (item.NormalizedQuantity is double q && q > 0)
                            {
                                performanceGroups.Add(new PerformanceGroup
                                {
                                    Id = $"{item.PerformanceGroup}",
                                    Storey = storeyNum,
                                    Direction = PlanDirection.Nondirectional,
                                    Quantity = q,
                                    PopulationModelName = populationName,
                                    QuantityUncertainty = quantityUncertainty,
                                    Correlation = correlationCoeff,
                                    EdpGroupName = CreateEdpGroupName(edpType, item.NodeNumber),
                                    FragilityType = item.Classification!,
                                });
                            }
                            break;
                    }
                }
                else
                {
                    performanceGroups.Add(new PerformanceGroup
                    {
                        Id = $"{item.PerformanceGroup}",
                        Storey = storeyNum,
                        Direction = PlanDirection.X,
                        Quantity = item.Quantity,
                        PopulationModelName = populationName,
                        QuantityUncertainty = quantityUncertainty,
                        Correlation = correlationCoeff,
                        EdpGroupName = "None",
                        FragilityType = item.Classification!,
                    });
                }
            }
            return performanceGroups;
        }

        
        public static IEnumerable<EdpArray> StructuralAnalysisResultsToEdpArrays(IEnumerable<PerformanceGroup> pgs,
            StructuralAnalysisResults results, string analysisSeriesName, Dictionary<string, string> analysisNameAlias)
        {
            var edpTags = pgs.Select(pg => pg.EdpGroupName)
                             .Distinct()
                             .ToList();
            List<EdpArrayParameter> edpParams = edpTags.Select(ParseEdpGroupName).ToList();
            List<EdpArray> edpArrays = new();
            int numberOfEarthquakes = results.GetNumberOfLoadCases(analysisSeriesName);

            foreach (var e in edpParams)
            {
                edpArrays.Add(new EdpArray
                {
                    AnalysisName = analysisNameAlias[analysisSeriesName],
                    Direction = PlanDirection.X,
                    NumEQs = numberOfEarthquakes,
                    NumEntries = 1, //TODO: automate (number of response entries per node, per direction) 1 or equal to number of storeys?
                    EdpTypeName = GetEdpTypeName(e.EdpType),
                    DispersionValue = 0.0, //TODO: what is this?
                    EdpGroupName = CreateEdpGroupName(e.EdpType, e.NodeNumber), //TODO: I should not be recreating these!
                    Array = e.EdpType switch
                    {
                        NodeResponseType.RelativeDisplacementRatio => GetDriftResponseArray(results, e, analysisSeriesName, PlanDirection.X),
                        NodeResponseType.Acceleration => GetNodeResponseArray(results, e, analysisSeriesName, PlanDirection.Nondirectional),
                        NodeResponseType.Velocity => GetNodeResponseArray(results, e, analysisSeriesName, PlanDirection.Nondirectional),
                        _ => throw new ArgumentException("Only drift, acceleration, or velocity considered."),
                    },
                });

                edpArrays.Add(new EdpArray
                {
                    AnalysisName = analysisNameAlias[analysisSeriesName],
                    Direction = PlanDirection.Y,
                    NumEQs = numberOfEarthquakes,
                    NumEntries = 1, //TODO: automate (number of response entries per node, per direction) 1 or equal to number of storeys?
                    EdpTypeName = GetEdpTypeName(e.EdpType),
                    DispersionValue = 0.0, //TODO: what is this?
                    EdpGroupName = CreateEdpGroupName(e.EdpType, e.NodeNumber), //TODO: I should not be recreating these!
                    Array = e.EdpType switch
                    {
                        NodeResponseType.RelativeDisplacementRatio => GetDriftResponseArray(results, e, analysisSeriesName, PlanDirection.Y),
                        NodeResponseType.Acceleration => GetNodeResponseArray(results, e, analysisSeriesName, PlanDirection.Nondirectional),
                        NodeResponseType.Velocity => GetNodeResponseArray(results, e, analysisSeriesName, PlanDirection.Nondirectional),
                        _ => throw new ArgumentException("Only drift, acceleration, or velocity considered."),
                    },
                });
            }
            
            return edpArrays;
        }

        public static List<double[]> GetDriftResponseArray(StructuralAnalysisResults results, EdpArrayParameter edpParams,
            string analysisSeriesName)
        {
            var edpResults = results.DriftsOutput.Where(dro => dro.AnalysisSeriesName == analysisSeriesName)
                                                 .Where(dro => dro.TopNodeId == edpParams.NodeNumber);
            if (edpResults.Any())
            {
                return edpParams.Direction switch
                {
                    PlanDirection.X => edpResults.Select(dro => new double[] { dro.MaxDriftX }).ToList(),
                    PlanDirection.Y => edpResults.Select(dro => new double[] { dro.MaxDriftY }).ToList(),
                    _ => throw new ArgumentException("Response for X or Y only"),
                };
            }
            else
            {
                throw new ArgumentException($"Drift results for node id = {edpParams.NodeNumber} not found.");
            }            
        }

        public static List<double[]> GetDriftResponseArray(StructuralAnalysisResults results, EdpArrayParameter edpParams,
            string analysisSeriesName, PlanDirection direction)
        {
            var edpResults = results.DriftsOutput.Where(dro => dro.AnalysisSeriesName == analysisSeriesName)
                                                 .Where(dro => dro.TopNodeId == edpParams.NodeNumber);
            if (edpResults.Any())
            {
                return direction switch
                {
                    PlanDirection.X => edpResults.Select(dro => new double[] { dro.MaxDriftX }).ToList(),
                    PlanDirection.Y => edpResults.Select(dro => new double[] { dro.MaxDriftY }).ToList(),
                    _ => throw new ArgumentException("Response for X or Y only"),
                };
            }
            else
            {
                throw new ArgumentException($"Drift results for node id = {edpParams.NodeNumber} not found.");
            }
        }

        public static List<double[]> GetNodeResponseArray(StructuralAnalysisResults results, EdpArrayParameter edpParams,
            string analysisSeriesName)
        {
            var edpResults = results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName)
                                                .Where(d => d.NodeId == edpParams.NodeNumber);

            if (edpResults.Any())
            {
                if (edpParams.EdpType == NodeResponseType.Acceleration)
                {
                    return edpParams.Direction switch
                    {
                        PlanDirection.X => edpResults.Select(d => new double[] { d.MaxAccX }).ToList(),
                        PlanDirection.Y => edpResults.Select(d => new double[] { d.MaxAccY }).ToList(),
                        PlanDirection.Nondirectional => edpResults.Select(d => new double[] { Math.Max(d.MaxAccX, d.MaxAccY) }).ToList(),
                        _ => throw new ArgumentException("Response for X or Y only"),
                    };
                }

                if (edpParams.EdpType == NodeResponseType.Velocity)
                {
                    return edpParams.Direction switch
                    {
                        PlanDirection.X => edpResults.Select(d => new double[] { d.MaxVelX }).ToList(),
                        PlanDirection.Y => edpResults.Select(d => new double[] { d.MaxVelY }).ToList(),
                        _ => throw new ArgumentException("Response for X or Y only"),
                    };
                }
                else
                {
                    throw new ArgumentException("Acceleration or velocity response only.");
                }
            }
            else
            {
                throw new ArgumentException($"Node results for node id = {edpParams.NodeNumber} not found.");
            }
        }

        public static List<double[]> GetNodeResponseArray(StructuralAnalysisResults results, EdpArrayParameter edpParams,
            string analysisSeriesName, PlanDirection direction)
        {
            var edpResults = results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName)
                                                .Where(d => d.NodeId == edpParams.NodeNumber);

            if (edpResults.Any())
            {
                if (edpParams.EdpType == NodeResponseType.Acceleration)
                {
                    return direction switch
                    {
                        PlanDirection.X => edpResults.Select(d => new double[] { d.MaxAccX }).ToList(),
                        PlanDirection.Y => edpResults.Select(d => new double[] { d.MaxAccY }).ToList(),
                        PlanDirection.Nondirectional => edpResults.Select(d => new double[] { Math.Max(d.MaxAccX, d.MaxAccY) }).ToList(),
                        _ => throw new ArgumentException("Response for X or Y only"),
                    };
                }

                if (edpParams.EdpType == NodeResponseType.Velocity)
                {
                    return direction switch
                    {
                        PlanDirection.X => edpResults.Select(d => new double[] { d.MaxVelX }).ToList(),
                        PlanDirection.Y => edpResults.Select(d => new double[] { d.MaxVelY }).ToList(),
                        _ => throw new ArgumentException("Response for X or Y only"),
                    };
                }
                else
                {
                    throw new ArgumentException("Acceleration or velocity response only.");
                }
            }
            else
            {
                throw new ArgumentException($"Node results for node id = {edpParams.NodeNumber} not found.");
            }
        }

        public static string CreateEdpGroupName(NodeResponseType? edpType, int nodeNumber, PlanDirection? direction)
        {
            string dir = direction switch
            {
                PlanDirection.X => "X",
                PlanDirection.Y => "Y",
                PlanDirection.Nondirectional => "X",
                _ => throw new ArgumentException()
            };
            return edpType switch
            {
                NodeResponseType.RelativeDisplacementRatio => $"Node_{nodeNumber}_{dir}_DriftRatio",
                NodeResponseType.Acceleration => $"Node_{nodeNumber}_{dir}_Acceleration",
                NodeResponseType.Velocity => $"Node_{nodeNumber}_{dir}_Velocity",
                null => $"Node_{nodeNumber}_{dir}_Unknown",
                _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
            };
        }

        public static string CreateEdpGroupName(NodeResponseType edpType, int nodeNumber)
        {
            return edpType switch
            {
                NodeResponseType.RelativeDisplacementRatio => $"Node_{nodeNumber}_DriftRatio",
                NodeResponseType.Acceleration => $"Node_{nodeNumber}_Acceleration",
                NodeResponseType.Velocity => $"Node_{nodeNumber}_Velocity",
                _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
            };
        }

        public static string GetEdpTypeName(NodeResponseType edpType)
        {
            return edpType switch
            {
                NodeResponseType.RelativeDisplacementRatio => "Point Drift Ratio",
                NodeResponseType.Acceleration => "Point Acceleration",
                NodeResponseType.Velocity => "Point Velocity",
                _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
            };
        }

        public static string CreateEdpGroupName(EdpArrayParameter edpParams)
        {
            return CreateEdpGroupName(edpParams.EdpType, edpParams.NodeNumber, edpParams.Direction);
        }

        public static EdpArrayParameter ParseEdpGroupName(string edpGroupName)
        {
            string[] terms = edpGroupName.Split('_');
            int nodeNumber = Int32.Parse(terms[1]);
            PlanDirection? direction;
            NodeResponseType nodeResType;

            if (terms.Length == 4)
            {
                direction = terms[2].ToUpper() switch
                {
                    "X" => PlanDirection.X,
                    "Y" => PlanDirection.Y,
                    "NONDIRECTIONAL" => PlanDirection.Nondirectional, //TODO: this is just a test, go back to Nondirectional //Done?
                    _ => throw new ArgumentException("Only X, Y, or nondirectional recognized.")
                };
                nodeResType = terms[3].ToUpper() switch
                {
                    "DRIFTRATIO" => NodeResponseType.RelativeDisplacementRatio,
                    "ACCELERATION" => NodeResponseType.Acceleration,
                    "VELOCITY" => NodeResponseType.Velocity,
                    _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
                };
            }
            else
            {
                direction = null;
                nodeResType = terms[2].ToUpper() switch
                {
                    "DRIFTRATIO" => NodeResponseType.RelativeDisplacementRatio,
                    "ACCELERATION" => NodeResponseType.Acceleration,
                    "VELOCITY" => NodeResponseType.Velocity,
                    _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
                };
            }

            
            return new EdpArrayParameter
            {
                EdpType = nodeResType,
                NodeNumber = nodeNumber,
                Direction = direction
            };
        }
        

        public static PactFloorDirection PlanDirectionToPact(PlanDirection direction)
        {
            return direction switch
            {
                PlanDirection.X => PactFloorDirection.DirectionX,
                PlanDirection.Y => PactFloorDirection.DirectionY,
                PlanDirection.Nondirectional => PactFloorDirection.NonDirectional,
                _ => throw new ArgumentException("Directions can only be X, Y, or nondirectional")
            };
        }

        public static void AddPerformanceGroupToPactXml(XDocument project, PerformanceGroup pg)
        {
            int floorId = pg.Storey;
            int directionId = (int)PlanDirectionToPact(pg.Direction);

            XElement? building = project.Descendants("Building")
                                        .FirstOrDefault();
            List<XElement>? floors = building?.Descendants("Floor")
                                              .ToList();
            XElement? floor = floors?.Where(f => (int)f.Element("FloorNum")! == floorId)
                                     .FirstOrDefault();
            XElement? dir = floor?.Descendants("Direction")
                                  .ToList()[directionId];

            dir?.Add(PrepareXmlSerializer(pg));
        }

        

        public static void AddEdpArrayToPactXml(XDocument project, EdpArray edpArr)
        {
            string analysisName = edpArr.AnalysisName;
            PlanDirection direction = edpArr.Direction;
            int directionId = (int)PlanDirectionToPact(direction);

            XElement? building = project.Descendants("Building")
                                        .FirstOrDefault();

            XElement? analysisCases = project.Descendants("AnalysisCases")
                                               .FirstOrDefault();

            List<XElement>? analysisList = analysisCases?.Descendants("Analysis")
                                                         .ToList(); // Each one is an intensity analysis, with 2 EDPs (X, Y), each with several GMs
            
            XElement? analysis = analysisList?.Where(a => (string)a.Element("AnalysisName")! == analysisName)
                                              .FirstOrDefault();

            XElement? EDP = analysis?.Descendants("EDP")
                                     .Where(edp => (int)edp.Element("Direction")! == directionId)
                                     .FirstOrDefault();

            EDP?.Add(PrepareXmlSerializer(edpArr));
        }

        public static XElement PrepareXmlSerializer<R>(R obj)
        {
            XmlSerializer Rserializer = new(typeof(R));
            StringBuilder stringBuilder = new();
            string Rcontent;

            using (ExtendedStringWriter stringWriter = new(stringBuilder, Encoding.UTF8))
            {
                Rserializer.Serialize(stringWriter, obj);
                Rcontent = stringWriter.ToString();
                XElement? Rxelement = XElement.Parse(Rcontent);
                Rxelement.Attributes().Remove();
                return Rxelement;
            }
        }

        //WRITE FUNCTIONS
        public static void SaveXDocumentWithBaseFileName(XDocument? project, string baseInputFile)
        {
            if (project is not null)
            {
                string? directory = Path.GetDirectoryName(baseInputFile);
                string? fileNameNoExt = Path.GetFileNameWithoutExtension(baseInputFile);

                if (directory is not null && fileNameNoExt is not null)
                {
                    string fileName = $"{fileNameNoExt}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xml";
                    project.Save(Path.Combine(directory, fileName));
                }
            }
            else
            {
                throw new Exception("XDocument was null");
            }
        }


        public static void WritePerformanceGroupsToPactFile(IEnumerable<PerformanceGroup> performanceGroups, string baseInputFile)
        {
            XDocument? project = XDocument.Load(baseInputFile);

            foreach (var pg in performanceGroups)
            {
                AddPerformanceGroupToPactXml(project, pg);
            }

            SaveXDocumentWithBaseFileName(project, baseInputFile);
        }

        public static void WriteEdpArraysToPactFile(IEnumerable<EdpArray> edpArrays, string baseInputFile)
        {
            XDocument? project = XDocument.Load(baseInputFile);

            foreach (var edpArr in edpArrays)
            {
                AddEdpArrayToPactXml(project, edpArr);
            }

            SaveXDocumentWithBaseFileName(project, baseInputFile);
        }

        public static void WriteToPactFile(IEnumerable<PerformanceGroup> performanceGroups, IEnumerable<EdpArray> edpArrays, string baseInputFile)
        {
            XDocument? project = XDocument.Load(baseInputFile);

            foreach (var pg in performanceGroups)
            {
                AddPerformanceGroupToPactXml(project, pg);
            }
            foreach (var edpArr in edpArrays)
            {
                AddEdpArrayToPactXml(project, edpArr);
            }

            SaveXDocumentWithBaseFileName(project, baseInputFile);
        }



        public enum PactFloorDirection
        {
            DirectionX = 0,
            DirectionY = 1,
            NonDirectional = 2
        }

        public static NodeResponseType? NodeResponseTypeFromFragilityDemandParameter(FragilityDemandParameter parameter)
            => parameter switch
            {
                FragilityDemandParameter.StoryDriftRatio => NodeResponseType.RelativeDisplacementRatio,
                FragilityDemandParameter.PeakFloorVelocity => NodeResponseType.Velocity,
                FragilityDemandParameter.PeakFloorAcceleration => NodeResponseType.Acceleration,
                FragilityDemandParameter.LinkRotationAngle => NodeResponseType.Displacement,
                FragilityDemandParameter.LinkBeamChordRotation => NodeResponseType.Displacement,
                FragilityDemandParameter.EffectiveDrift => NodeResponseType.RelativeDisplacementRatio,
                _ => null
            };

        public static NodeResponseType? NodeResponseTypeFromFragilityCode(string classificationCode)
            => NodeResponseTypeFromFragilityDemandParameter(
                GetFragilityDemandParameter(classificationCode)
                );
    }
}
