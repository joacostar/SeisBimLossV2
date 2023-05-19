using InventoryCreator.PerformanceModel.StructuralAnalysis;
using PactHelper.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using static InventoryCreator.PerformanceModel.FragilityUtils;

namespace InventoryCreator.PerformanceModel.Functions
{
    public static class PactInputGen
    {
        public static IEnumerable<PerformanceGroup> InventoryToPG(IEnumerable<InventoryItem> items)
        {
            Dictionary<InventoryItem, NodeResponseType> edps =
                items.ToDictionary(item => item,
                                   item => NodeResponseTypeFromFragilityCode(item.Classification!));
            List<PerformanceGroup> performanceGroups = new();

            foreach (InventoryItem item in items)
            {
                //var node = model.GetNodeById(item.NodeNumber);
                var edpType = edps[item];
                if (item.Directionality == DemandDirectionality.YES)
                {
                    var qx = item.NormalizedQuantityX;
                    var qy = item.NormalizedQuantityY;

                    //string edpTypeName = edpType switch
                    //{
                    //    NodeResponseType.RelativeDisplacementRatio => "Story Drift Ratio",
                    //    NodeResponseType.Acceleration => "Acceleration",
                    //    NodeResponseType.Velocity => "Velocity",
                    //    _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
                    //};
                    if (qx > 0)
                    {
                        string edpGroupNameX = edpType switch
                        {
                            NodeResponseType.RelativeDisplacementRatio => $"Node {item.NodeNumber} X Drift Ratio",
                            NodeResponseType.Acceleration => $"Node {item.NodeNumber} X Acceleration",
                            NodeResponseType.Velocity => $"Node {item.NodeNumber} X Velocity",
                            _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
                        };
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Storey = 0, //TODO: add storey ids
                            Direction = PlanDirection.X,
                            Quantity = qx,
                            PopulationModelName = "Healthcare", //TODO: this must be read from somewhere
                            QuantityUncertainty = 0.0,
                            Correlation = 1.0,
                            EDPGroupName = edpGroupNameX,
                            FragilityType = item.Classification!,
                        });
                    }
                    if (qy > 0)
                    {
                        string edpGroupNameY = edpType switch
                        {
                            NodeResponseType.RelativeDisplacementRatio => $"Node {item.NodeNumber} Y Drift Ratio",
                            NodeResponseType.Acceleration => $"Node {item.NodeNumber} Y Acceleration",
                            NodeResponseType.Velocity => $"Node {item.NodeNumber} Y Velocity",
                            _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
                        };
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Storey = 0, //TODO: add storey ids
                            Direction = PlanDirection.Y,
                            Quantity = qy,
                            PopulationModelName = "Healthcare", //TODO: this must be read from somewhere
                            QuantityUncertainty = 0.0,
                            Correlation = 1.0,
                            EDPGroupName = edpGroupNameY,
                            FragilityType = item.Classification!,
                        });
                    }
                }
                else
                {
                    var q = item.NormalizedQuantity;
                    if (q > 0)
                    {
                        string edpGroupName = edpType switch
                        {
                            NodeResponseType.RelativeDisplacementRatio => $"Node {item.NodeNumber} MAX Drift Ratio",
                            NodeResponseType.Acceleration => $"Node {item.NodeNumber} MAX Acceleration",
                            NodeResponseType.Velocity => $"Node {item.NodeNumber} MAX Velocity",
                            _ => throw new ArgumentException("Only drift, velocity, or acceleration considered."),
                        };
                        performanceGroups.Add(new PerformanceGroup
                        {
                            Quantity = q,
                            PopulationModelName = "Healthcare", //TODO: this must be read from somewhere
                            QuantityUncertainty = 0.0,
                            Correlation = 1.0,
                            EDPGroupName = edpGroupName,
                            FragilityType = item.Classification!,
                        });
                    }
                }
                
            }

            return performanceGroups;
        }

        public static NodeResponseType NodeResponseTypeFromFragilityDemandParameter(FragilityDemandParameter parameter)
            => parameter switch
            {
                FragilityDemandParameter.StoryDriftRatio       => NodeResponseType.RelativeDisplacementRatio,
                FragilityDemandParameter.PeakFloorVelocity     => NodeResponseType.Velocity,
                FragilityDemandParameter.PeakFloorAcceleration => NodeResponseType.Acceleration,
                FragilityDemandParameter.LinkRotationAngle     => NodeResponseType.Displacement,
                FragilityDemandParameter.LinkBeamChordRotation => NodeResponseType.Displacement,
                FragilityDemandParameter.EffectiveDrift        => NodeResponseType.RelativeDisplacementRatio,
                _ => throw new NotImplementedException()
            };

        public static NodeResponseType NodeResponseTypeFromFragilityCode(string classificationCode)
            => NodeResponseTypeFromFragilityDemandParameter(GetFragilityDemandParameter(classificationCode));
    }

    
}
