using InventoryCreator.PerformanceModel.StructuralAnalysis;
using PactHelper.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static InventoryCreator.PerformanceModel.FragilityUtils;

namespace InventoryCreator.PerformanceModel.Functions
{
    public class PactInputGen
    {
        //public static IEnumerable<PerformanceGroup> InventoryToPG(IEnumerable<InventoryItem> items)
        //{
        //    Dictionary<InventoryItem, NodeResponseType> edps = items.ToDictionary(item => item,
        //                                  item => NodeResponseTypeFromFragilityCode(item.Classification!));
        //    // Get associated node
        //    // Get node's response from Structure
        //    // Return PG
        //}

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
