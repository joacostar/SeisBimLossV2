using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel.InventoryClasses
{
    public class StoreyAlias
    {
        public string GlobalId { get; set; }
        public string IfcStoreyName { get; set; }
        public int StoreyNumber { get; set; }
        public double Elevation { get; set; }

        public StoreyAlias(string globalId, string ifcStoreyName, int storeyNumber, double elevation)
        {
            GlobalId = globalId;
            IfcStoreyName = ifcStoreyName;
            StoreyNumber = storeyNumber;
            Elevation = elevation;
        }

        public static Dictionary<StoreyAlias, AnalysisStorey>? GetStoreyElevationRange(IEnumerable<StoreyAlias> storeys)
        {
            if (storeys is null || (storeys is not null && !storeys.Any()))
            {
                return null;
            }
            var orderedStoreys = storeys!.OrderByDescending(s => s.Elevation).ToList();
            int N = orderedStoreys.Count;
            //Top storey
            var outputDict = new Dictionary<StoreyAlias, AnalysisStorey>
            {
                { orderedStoreys[0], new AnalysisStorey
                    {
                        StoreyNumberUser = orderedStoreys[0].StoreyNumber,
                        StoreyNumber = orderedStoreys[0].StoreyNumber,
                        BottomLevel = orderedStoreys[0].Elevation,
                        TopLevel = double.PositiveInfinity
                    }
                }
            };

            for (int i = 1; i < N - 1; i++)
            {
                outputDict.Add(orderedStoreys[i], new AnalysisStorey
                {
                    StoreyNumberUser = orderedStoreys[i].StoreyNumber,
                    StoreyNumber = orderedStoreys[i].StoreyNumber,
                    BottomLevel = orderedStoreys[i].Elevation,
                    TopLevel = orderedStoreys[i - 1].Elevation
                });
            }

            //Bottom storey: from -infinity up to bottom of second level
            outputDict.Add(orderedStoreys[N - 1], new AnalysisStorey
            {
                StoreyNumberUser = orderedStoreys[N - 1].StoreyNumber,
                StoreyNumber = orderedStoreys[N - 1].StoreyNumber,
                BottomLevel = double.NegativeInfinity,
                TopLevel = orderedStoreys[N - 2].Elevation
            });

            return outputDict;
        }
    }

    public class AnalysisStorey
    {
        public int StoreyNumberUser { get; set; }
        public int StoreyNumber { get; set; }
        
        private double _bottomLevel;
        public double BottomLevel
        {
            get { return _bottomLevel; }
            set
            {
                _bottomLevel = value;
                ComputeStoreyHeight();
            }
        }

        private double _topLevel;
        public double TopLevel
        {
            get { return _topLevel; }
            set
            {
                _topLevel = value;
                ComputeStoreyHeight();
            }
        }

        public double StoreyHeight { get; set; }

        public bool IsContainedInStorey(double zCoord) => zCoord >= BottomLevel && zCoord <= TopLevel;
        public void ComputeStoreyHeight()
        {
            StoreyHeight = TopLevel - BottomLevel;
        }
    }
}
