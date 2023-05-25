using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml.Serialization;
using InventoryCreator.PerformanceModel.StructuralAnalysis;
using PactHelper.Classes;
using static InventoryCreator.PerformanceModel.FragilityUtils;

namespace InventoryCreator.PerformanceModel.Functions
{
    public class EdpArrayParameter
    {
        public NodeResponseType EdpType { get; set; }
        public int NodeNumber { get; set; }
        public PlanDirection Direction { get; set; }
    }

    public static class PactInputGen
    {
        private readonly static string _filePath = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Pact_BIMinventory_1\";
        private readonly static string _fileName = "ClinicBIMQuantities1CorrelatedNLTHA.xml";

        public static IEnumerable<PerformanceGroup> InventoryToPG(IEnumerable<InventoryItem> items, string populationName,
            double quantityUncertainty = 1.0, double correlationCoeff = 1.0)
        {
            List<PerformanceGroup> performanceGroups = new();

            Dictionary<InventoryItem, NodeResponseType> edps =
                items.ToDictionary(item => item,
                                   item => NodeResponseTypeFromFragilityCode(item.Classification!));

            foreach (InventoryItem item in items)
            {
                NodeResponseType edpType = edps[item];
                int storey = (int)item!.Storey!;

                if (item.Directionality == DemandDirectionality.YES)
                {
                    if (item.NormalizedQuantityX is double qx && qx > 0.0)
                    {
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Id = item.PerformanceGroup,
                            Storey = storey,
                            Direction = PlanDirection.X,
                            Quantity = qx,
                            PopulationModelName = populationName, 
                            QuantityUncertainty = quantityUncertainty,
                            Correlation = correlationCoeff,
                            EDPGroupName = CreateEdpGroupName(edpType, item.NodeNumber, PlanDirection.X),
                            FragilityType = item.Classification!,
                        });
                    }
                    if (item.NormalizedQuantityY is double qy && qy > 0.0)
                    {
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Storey = storey,
                            Direction = PlanDirection.Y,
                            Quantity = qy,
                            PopulationModelName = populationName,
                            QuantityUncertainty = quantityUncertainty,
                            Correlation = correlationCoeff,
                            EDPGroupName = CreateEdpGroupName(edpType, item.NodeNumber, PlanDirection.Y),
                            FragilityType = item.Classification!,
                        });
                    }
                }
                else
                {
                    if (item.NormalizedQuantity is double q && q > 0)
                    {
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Storey = storey,
                            Direction = PlanDirection.Nondirectional,
                            Quantity = q,
                            PopulationModelName = populationName,
                            QuantityUncertainty = quantityUncertainty,
                            Correlation = correlationCoeff,
                            EDPGroupName = CreateEdpGroupName(edpType, item.NodeNumber, PlanDirection.Nondirectional),
                            FragilityType = item.Classification!,
                        });
                    }
                }
            }

            return performanceGroups;
        }

        public static IEnumerable<EDPArray> OpenSeesResultsToEdpArrays(IEnumerable<PerformanceGroup> pgs,
            OpenSeesResults openSeesResults, string analysisSeriesName, Dictionary<string, string> analysisNameAlias)
        {
            var edpTags = pgs.Select(pg => pg.EDPGroupName).Distinct().ToList();
            List<EdpArrayParameter> edpParams = edpTags.Select(ParseEdpGroupName).ToList();

            var edpArrays = edpParams.Select(e => new EDPArray
            {
                AnalysisName = analysisNameAlias[analysisSeriesName],
                Direction = e.Direction,
                NumEQs = 11, //TODO: automate this
                NumEntries = 1, //TODO: automate (number of response entries per node, per direction) 1 or equal to number of storeys?
                EDPTypeName = GetEdpTypeName(e.EdpType),
                DispersionValue = 0.0, //TODO: what is this?
                EDPGroupName = CreateEdpGroupName(e), //TODO: I should not be recreating these!
                Array = e.EdpType switch
                {
                    NodeResponseType.RelativeDisplacementRatio => GetDriftResponseArray(openSeesResults, e, analysisSeriesName),
                    NodeResponseType.Acceleration => GetNodeResponseArray(openSeesResults, e, analysisSeriesName),
                    NodeResponseType.Velocity => GetNodeResponseArray(openSeesResults, e, analysisSeriesName),
                    _ => throw new Exception(),
                },
            });
            return edpArrays;
        }

        public static IEnumerable<double[]> GetDriftResponseArray(OpenSeesResults results, EdpArrayParameter edpParams, string analysisSeriesName)
        {
            List<double[]> auxArr = new();
            switch (edpParams.Direction)
            {
                case PlanDirection.X:
                    auxArr.Add(results.DriftsOutput.Where(dro => dro.AnalysisSeriesName == analysisSeriesName)
                                                   .Where(dro => dro.TopNodeId == edpParams.NodeNumber)
                                                   .Select(dro => dro.MaxDriftX)
                                                   .ToArray());
                    break;
                case PlanDirection.Y:
                    auxArr.Add(results.DriftsOutput.Where(dro => dro.AnalysisSeriesName == analysisSeriesName)
                                                   .Where(dro => dro.TopNodeId == edpParams.NodeNumber)
                                                   .Select(dro => dro.MaxDriftY)
                                                   .ToArray());
                    break;
                default: throw new Exception();
            };
            return auxArr;
        }

        public static IEnumerable<double[]> GetNodeResponseArray(OpenSeesResults results, EdpArrayParameter edpParams, string analysisSeriesName)
        {
            List<double[]> auxArr = new();
            if (edpParams.EdpType == NodeResponseType.Acceleration)
            {
                switch (edpParams.Direction)
                {
                    case PlanDirection.X:
                        auxArr.Add(results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName)
                                                       .Where(d => d.NodeId == edpParams.NodeNumber)
                                                       .Select(d => d.MaxAccX)
                                                       .ToArray());
                        return auxArr;
                    case PlanDirection.Y:
                        auxArr.Add(results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName)
                                                       .Where(d => d.NodeId == edpParams.NodeNumber)
                                                       .Select(d => d.MaxAccY)
                                                       .ToArray());
                        return auxArr;
                    case PlanDirection.Nondirectional:
                        var arrX = results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName)
                                                       .Where(d => d.NodeId == edpParams.NodeNumber)
                                                       .Select(d => d.MaxAccX)
                                                       .ToArray();
                        var arrY = results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName)
                                                       .Where(d => d.NodeId == edpParams.NodeNumber)
                                                       .Select(d => d.MaxAccY)
                                                       .ToArray();
                        var arrMax = TakeMaxComponents(arrX, arrY);
                        auxArr.Add(arrMax);
                        return auxArr;
                    default: throw new Exception();
                };
            }

            else if (edpParams.EdpType == NodeResponseType.Velocity)
            {
                switch (edpParams.Direction)
                {
                    case PlanDirection.X:
                        return results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName) //It should be like this
                                                       .Where(d => d.NodeId == edpParams.NodeNumber)
                                                       .Select(d => d.MaxVelX)
                                                       .Select(d => new double[] { d })
                                                       .ToList();
                        //return auxArr;
                    case PlanDirection.Y:
                        auxArr.Add(results.NodesOutput.Where(d => d.AnalysisSeriesName == analysisSeriesName)
                                                       .Where(d => d.NodeId == edpParams.NodeNumber)
                                                       .Select(d => d.MaxVelY)
                                                       .ToArray());
                        return auxArr;
                    default: throw new ArgumentException("Response for X or Y only");
                };
            }
            else
            {
                throw new ArgumentException("Acceleration or velocity response only.");
            }
            
        }

        public static double[] TakeMaxComponents(double[] x, double[] y)
        {
            var z = new double[x.Length];
            for (int i=0; i<x.Length; i++)
            {
                z[i] = Math.Max(x[i], y[i]);
            }
            return z;
        }

        public static string CreateEdpGroupName(NodeResponseType edpType, int nodeNumber, PlanDirection direction)
        {
            string dir = Enum.GetName(typeof(PlanDirection), direction)!;
            return edpType switch
            {
                NodeResponseType.RelativeDisplacementRatio => $"Node_{nodeNumber}_{dir}_DriftRatio",
                NodeResponseType.Acceleration => $"Node_{nodeNumber}_{dir}_Acceleration",
                NodeResponseType.Velocity => $"Node_{nodeNumber}_{dir}_Velocity",
                _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
            };
        }

        public static string GetEdpTypeName(NodeResponseType edpType)
        {
            return edpType switch
            {
                NodeResponseType.RelativeDisplacementRatio => "Story Drift Ratio",
                NodeResponseType.Acceleration => "Acceleration",
                NodeResponseType.Velocity => "Velocity",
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
            PlanDirection direction = terms[2].ToUpper() switch
            {
                "X" => PlanDirection.X,
                "Y" => PlanDirection.Y,
                "NONDIRECTIONAL" => PlanDirection.Nondirectional,
                _ => throw new ArgumentException("Only X, Y, or nondirectional recognized.")
            };
            NodeResponseType nodeResType = terms[3].ToUpper() switch
            {
                "DRIFTRATIO" => NodeResponseType.RelativeDisplacementRatio,
                "ACCELERATION" => NodeResponseType.Acceleration,
                "VELOCITY" => NodeResponseType.Velocity,
                _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
            };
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

            dir?.Add(PrepareXmlSerializer<PerformanceGroup>(pg));
        }

        public static void AddEdpArrayToPactXml(XDocument project, EDPArray edpArr)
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

            EDP?.Add(PrepareXmlSerializer<EDPArray>(edpArr));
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

        public static void WritePerformanceGroupsToPactFile(IEnumerable<PerformanceGroup> performanceGroups)
        {
            XDocument? project = XDocument.Load(_filePath + _fileName);
            foreach (var pg in performanceGroups)
            {
                AddPerformanceGroupToPactXml(project, pg);
            }
            project.Save(_filePath + $"XdocumentText_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xml");
        }

        public static void WriteEdpArraysToPactFile(IEnumerable<EDPArray> edpArrays)
        {
            XDocument? project = XDocument.Load(_filePath + _fileName);
            foreach (var edpArr in edpArrays)
            {
                AddEdpArrayToPactXml(project, edpArr);
            }
            project.Save(_filePath + $"XdocumentText_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xml");
        }



        public enum PactFloorDirection
        {
            DirectionX = 0,
            DirectionY = 1,
            NonDirectional = 2
        }

        public static NodeResponseType NodeResponseTypeFromFragilityDemandParameter(FragilityDemandParameter parameter)
            => parameter switch
            {
                FragilityDemandParameter.StoryDriftRatio => NodeResponseType.RelativeDisplacementRatio,
                FragilityDemandParameter.PeakFloorVelocity => NodeResponseType.Velocity,
                FragilityDemandParameter.PeakFloorAcceleration => NodeResponseType.Acceleration,
                FragilityDemandParameter.LinkRotationAngle => NodeResponseType.Displacement,
                FragilityDemandParameter.LinkBeamChordRotation => NodeResponseType.Displacement,
                FragilityDemandParameter.EffectiveDrift => NodeResponseType.RelativeDisplacementRatio,
                _ => throw new NotImplementedException()
            };

        public static NodeResponseType NodeResponseTypeFromFragilityCode(string classificationCode)
            => NodeResponseTypeFromFragilityDemandParameter(
                GetFragilityDemandParameter(classificationCode)
                );

        
    }

    
}
