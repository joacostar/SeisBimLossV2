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
    public static class PactInputGen
    {
        private readonly static string _filePath = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Pact_BIMinventory_1\";
        private readonly static string _fileName = "ClinicBIMQuantities1CorrelatedNLTHA.xml";

        public static IEnumerable<PerformanceGroup> InventoryToPG(IEnumerable<InventoryItem> items)
        {
            List<PerformanceGroup> performanceGroups = new();

            Dictionary<InventoryItem, NodeResponseType> edps =
                items.ToDictionary(item => item,
                                   item => NodeResponseTypeFromFragilityCode(item.Classification!));

            foreach (InventoryItem item in items)
            {
                NodeResponseType edpType = edps[item];
                int storey = (int)item!.Storey!;
                string populationName = "Healthcare";//TODO: this must be read from somewhere
                double quantityUncertainty = 1.0;
                double correlationCoeff = 1.0;

                if (item.Directionality == DemandDirectionality.YES)
                {
                    double qx = item.NormalizedQuantityX;
                    double qy = item.NormalizedQuantityY;

                    if (qx > 0)
                    {
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Storey = storey,
                            Direction = PlanDirection.X,
                            Quantity = qx,
                            PopulationModelName = populationName, 
                            QuantityUncertainty = quantityUncertainty,
                            Correlation = correlationCoeff,
                            EDPGroupName = CreateEdpName(edpType, item.NodeNumber, PlanDirection.X),
                            FragilityType = item.Classification!,
                        });
                    }
                    if (qy > 0)
                    {
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Storey = storey,
                            Direction = PlanDirection.Y,
                            Quantity = qy,
                            PopulationModelName = populationName,
                            QuantityUncertainty = quantityUncertainty,
                            Correlation = correlationCoeff,
                            EDPGroupName = CreateEdpName(edpType, item.NodeNumber, PlanDirection.Y),
                            FragilityType = item.Classification!,
                        });
                    }
                }
                else
                {
                    double q = item.NormalizedQuantity;
                    if (q > 0)
                    {
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Storey = storey,
                            Direction = PlanDirection.Nondirectional,
                            Quantity = q,
                            PopulationModelName = populationName,
                            QuantityUncertainty = quantityUncertainty,
                            Correlation = correlationCoeff,
                            EDPGroupName = CreateEdpName(edpType, item.NodeNumber, PlanDirection.Nondirectional),
                            FragilityType = item.Classification!,
                        });
                    }
                }
                
            }

            return performanceGroups;
        }

        public static string CreateEdpName(NodeResponseType edpType, int nodeNumber, PlanDirection direction)
        {
            string dir = Enum.GetName(typeof(PlanDirection), direction)!;
            return edpType switch
            {
                NodeResponseType.RelativeDisplacementRatio => $"Node {nodeNumber} {dir} Drift Ratio",
                NodeResponseType.Acceleration => $"Node {nodeNumber} {dir} Acceleration",
                NodeResponseType.Velocity => $"Node {nodeNumber} {dir} Velocity",
                _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
            };
        }

        public static void AddPerformanceGroupToPactXml(XDocument project, PerformanceGroup pg)
        {
            int floorId = pg.Storey;
            PactFloorDirection directionId = pg.Direction switch
            {
                PlanDirection.X => PactFloorDirection.DirectionX,
                PlanDirection.Y => PactFloorDirection.DirectionY,
                PlanDirection.Nondirectional => PactFloorDirection.NonDirectional,
                _ => throw new ArgumentException("Directions can only be X, Y, or nondirectional")
            };

            XElement? building = project.Descendants("Building")
                                        .FirstOrDefault();
            List<XElement>? floors = building?.Descendants("Floor")
                                              .ToList();
            XElement? floor = floors?.Where(f => (int)f.Element("FloorNum")! == floorId)
                                     .FirstOrDefault();
            XElement? dir = floor?.Descendants("Direction")
                                  .ToList()[(int)directionId];

            if (dir is not null)
            {
                XmlSerializer serializerPg = new(pg.GetType());                
                StringBuilder stringBuilder = new();
                string pGString;
                
                using (ExtendedStringWriter stringWriter = new(stringBuilder, Encoding.UTF8)) //TODO: generalize
                {
                    serializerPg.Serialize(stringWriter, pg);
                    pGString = stringWriter.ToString();
                    XElement? pgXelement = XElement.Parse(pGString);
                    pgXelement.Attributes().Remove();
                    dir.Add(pgXelement);
                }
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
            => NodeResponseTypeFromFragilityDemandParameter(GetFragilityDemandParameter(classificationCode));
    }

    
}
