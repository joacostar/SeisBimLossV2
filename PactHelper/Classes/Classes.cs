using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PactHelper.Classes
{
//    #region Unused Classes

//    [XmlRoot(ElementName = "Area")]
//    public class Area
//    {

//        [XmlElement(ElementName = "Unit")]
//        public string Unit { get; set; }

//        [XmlElement(ElementName = "Value")]
//        public double Value { get; set; }
        
//    }

//    [XmlRoot(ElementName = "TypicalFloorArea")]
//    public class TypicalFloorArea
//    {

//        [XmlElement(ElementName = "Area")]
//        public Area Area { get; set; }
//    }

//    [XmlRoot(ElementName = "Length")]
//    public class Length
//    {

//        [XmlElement(ElementName = "Unit")]
//        public string Unit { get; set; }

//        [XmlElement(ElementName = "Value")]
//        public double Value { get; set; }
//    }

//    [XmlRoot(ElementName = "TypicalFloorHeight")]
//    public class TypicalFloorHeight
//    {

//        [XmlElement(ElementName = "Length")]
//        public Length Length { get; set; }
//    }

//    [XmlRoot(ElementName = "FragilityDefaults")]
//    public class FragilityDefaults
//    {

//        [XmlElement(ElementName = "TypicalDefaults")]
//        public TypicalDefaults TypicalDefaults { get; set; }
//    }

//    [XmlRoot(ElementName = "CollapseMode")]
//    public class CollapseMode
//    {

//        [XmlElement(ElementName = "NumFloors")]
//        public int NumFloors { get; set; }

//        [XmlElement(ElementName = "Probability")]
//        public double Probability { get; set; }

//        [XmlElement(ElementName = "FloorPercentages")]
//        public DateTime FloorPercentages { get; set; }

//        [XmlElement(ElementName = "FloorDeathRates")]
//        public string FloorDeathRates { get; set; }

//        [XmlElement(ElementName = "FloorInjuryRates")]
//        public string FloorInjuryRates { get; set; }

//        [XmlElement(ElementName = "FloorDeathRateBetas")]
//        public string FloorDeathRateBetas { get; set; }

//        [XmlElement(ElementName = "FloorInjuryRateBetas")]
//        public string FloorInjuryRateBetas { get; set; }
//    }

//    [XmlRoot(ElementName = "CollapseModes")]
//    public class CollapseModes
//    {

//        [XmlElement(ElementName = "UseCollapse")]
//        public bool UseCollapse { get; set; }

//        [XmlElement(ElementName = "NumFloors")]
//        public int NumFloors { get; set; }

//        [XmlElement(ElementName = "Beta")]
//        public double Beta { get; set; }

//        [XmlElement(ElementName = "Median")]
//        public DateTime Median { get; set; }

//        [XmlElement(ElementName = "CollapseMode")]
//        public List<CollapseMode> CollapseMode { get; set; }
//    }

//    [XmlRoot(ElementName = "PopulationModel")]
//    public class PopulationModel
//    {

//        [XmlElement(ElementName = "Name")]
//        public string Name { get; set; }

//        [XmlElement(ElementName = "PeakOccupantsPer1000SF")]
//        public int PeakOccupantsPer1000SF { get; set; }

//        [XmlElement(ElementName = "PopulationUncertainty")]
//        public double PopulationUncertainty { get; set; }

//        [XmlElement(ElementName = "FollowingMaster")]
//        public bool FollowingMaster { get; set; }

//        [XmlElement(ElementName = "WeekendOccupantsByMonth")]
//        public double WeekendOccupantsByMonth { get; set; }

//        [XmlElement(ElementName = "WeekendOccupantsByHour")]
//        public string WeekendOccupantsByHour { get; set; }

//        [XmlElement(ElementName = "WeekdayOccupantsByMonth")]
//        public double WeekdayOccupantsByMonth { get; set; }

//        [XmlElement(ElementName = "WeekdayOccupantsByHour")]
//        public string WeekdayOccupantsByHour { get; set; }
//    }

//    [XmlRoot(ElementName = "OccupancyTemplatePercentage")]
//    public class OccupancyTemplatePercentage
//    {

//        [XmlElement(ElementName = "ID")]
//        public string ID { get; set; }

//        [XmlElement(ElementName = "PopulationModel")]
//        public PopulationModel PopulationModel { get; set; }

//        [XmlElement(ElementName = "FollowingMaster")]
//        public bool FollowingMaster { get; set; }

//        [XmlElement(ElementName = "Percent")]
//        public int Percent { get; set; }
//    }

//    [XmlRoot(ElementName = "TypicalOccupancyTemplates")]
//    public class TypicalOccupancyTemplates
//    {

//        [XmlElement(ElementName = "OccupancyTemplatePercentage")]
//        public OccupancyTemplatePercentage OccupancyTemplatePercentage { get; set; }
//    }

//    [XmlRoot(ElementName = "Height")]
//    public class Height
//    {

//        [XmlElement(ElementName = "Length")]
//        public Length Length { get; set; }
//    }

//    [XmlRoot(ElementName = "LengthDir1")]
//    public class LengthDir1
//    {

//        [XmlElement(ElementName = "Length")]
//        public Length Length { get; set; }
//    }

//    [XmlRoot(ElementName = "LengthDir2")]
//    public class LengthDir2
//    {

//        [XmlElement(ElementName = "Length")]
//        public Length Length { get; set; }
//    }

//    [XmlRoot(ElementName = "Item")]
//    public class Item
//    {

//        [XmlElement(ElementName = "ID")]
//        public string ID { get; set; }

//        [XmlElement(ElementName = "IsInherited")]
//        public bool IsInherited { get; set; }

//        [XmlElement(ElementName = "PercentageDir1")]
//        public int PercentageDir1 { get; set; }

//        [XmlElement(ElementName = "PercentageDir2")]
//        public int PercentageDir2 { get; set; }

//        [XmlElement(ElementName = "FragilityID")]
//        public string FragilityID { get; set; }

//        [XmlElement(ElementName = "Population")]
//        public string Population { get; set; }
//    }

//    [XmlRoot(ElementName = "TypicalDefaults")]
//    public class TypicalDefaults
//    {

//        [XmlElement(ElementName = "Item")]
//        public List<Item> Item { get; set; }
//    }

//    [XmlRoot(ElementName = "OccupancyTemplates")]
//    public class OccupancyTemplates
//    {

//        [XmlElement(ElementName = "OccupancyTemplatePercentage")]
//        public OccupancyTemplatePercentage OccupancyTemplatePercentage { get; set; }
//    }

//    [XmlRoot(ElementName = "Direction")]
//    public class Direction
//    {

//        [XmlElement(ElementName = "PerformanceGroup")]
//        public List<PerformanceGroup> PerformanceGroup { get; set; }
//    }

//    [XmlRoot(ElementName = "Floor")]
//    public class Floor
//    {

//        [XmlElement(ElementName = "Direction")]
//        public List<object> Direction { get; set; }
//    }

//    [XmlRoot(ElementName = "Building")]
//    public class Building
//    {

//        [XmlElement(ElementName = "NumStories")]
//        public int NumStories { get; set; }

//        [XmlElement(ElementName = "TypicalFloorArea")]
//        public TypicalFloorArea TypicalFloorArea { get; set; }

//        [XmlElement(ElementName = "TypicalFloorHeight")]
//        public TypicalFloorHeight TypicalFloorHeight { get; set; }

//        [XmlElement(ElementName = "ReplacementCost")]
//        public int ReplacementCost { get; set; }

//        [XmlElement(ElementName = "CoreReplacementCost")]
//        public int CoreReplacementCost { get; set; }

//        [XmlElement(ElementName = "PercentLossThreshold")]
//        public int PercentLossThreshold { get; set; }

//        [XmlElement(ElementName = "ReplacementTime")]
//        public int ReplacementTime { get; set; }

//        [XmlElement(ElementName = "ReplacementEnergy")]
//        public int ReplacementEnergy { get; set; }

//        [XmlElement(ElementName = "ReplacementCarbon")]
//        public int ReplacementCarbon { get; set; }

//        [XmlElement(ElementName = "MaxWorkersPerSF")]
//        public double MaxWorkersPerSF { get; set; }

//        [XmlElement(ElementName = "UseResidualDrift")]
//        public bool UseResidualDrift { get; set; }

//        [XmlElement(ElementName = "ResidualDriftMedian")]
//        public double ResidualDriftMedian { get; set; }

//        [XmlElement(ElementName = "ResidualDriftDisp")]
//        public double ResidualDriftDisp { get; set; }

//        [XmlElement(ElementName = "FragilityDefaults")]
//        public FragilityDefaults FragilityDefaults { get; set; }

//        [XmlElement(ElementName = "CollapseModes")]
//        public CollapseModes CollapseModes { get; set; }

//        [XmlElement(ElementName = "TypicalOccupancyTemplates")]
//        public TypicalOccupancyTemplates TypicalOccupancyTemplates { get; set; }

//        [XmlElement(ElementName = "Floor")]
//        public List<Floor> Floor { get; set; }
//    }

//    [XmlRoot(ElementName = "Analysis")]
//    public class Analysis
//    {

//        [XmlElement(ElementName = "AnalysisName")]
//        public string AnalysisName { get; set; }

//        [XmlElement(ElementName = "SA")]
//        public double SA { get; set; }

//        [XmlElement(ElementName = "MAFE")]
//        public double MAFE { get; set; }

//        [XmlElement(ElementName = "SABeta")]
//        public int SABeta { get; set; }

//        [XmlElement(ElementName = "ModelingDispersion")]
//        public double ModelingDispersion { get; set; }

//        [XmlElement(ElementName = "NumRealizations")]
//        public int NumRealizations { get; set; }

//        [XmlElement(ElementName = "NonDirConversionFactor")]
//        public DateTime NonDirConversionFactor { get; set; }

//        [XmlElement(ElementName = "ResidualDriftEDPs")]
//        public ResidualDriftEDPs ResidualDriftEDPs { get; set; }

//        [XmlElement(ElementName = "EDP")]
//        public List<EDP> EDP { get; set; }
//    }

//    [XmlRoot(ElementName = "AnalysisCases")]
//    public class AnalysisCases
//    {

//        [XmlElement(ElementName = "NonDirConversionFactor")]
//        public DateTime NonDirConversionFactor { get; set; }

//        [XmlElement(ElementName = "MinPointMAFE")]
//        public double MinPointMAFE { get; set; }

//        [XmlElement(ElementName = "MaxPointMAFE")]
//        public double MaxPointMAFE { get; set; }

//        [XmlElement(ElementName = "MinPointSA")]
//        public double MinPointSA { get; set; }

//        [XmlElement(ElementName = "MaxPointSA")]
//        public DateTime MaxPointSA { get; set; }

//        [XmlElement(ElementName = "DefaultNumEqs")]
//        public int DefaultNumEqs { get; set; }

//        [XmlElement(ElementName = "NumRealizations")]
//        public int NumRealizations { get; set; }

//        [XmlElement(ElementName = "Analysis")]
//        public List<Analysis> Analysis { get; set; }

//        [XmlAttribute(AttributeName = "RunType")]
//        public string RunType { get; set; }

//        [XmlText]
//        public string Text { get; set; }
//    }

//    [XmlRoot(ElementName = "Project")]
//    public class Project
//    {

//        [XmlElement(ElementName = "ProjectID")]
//        public int ProjectID { get; set; }

//        [XmlElement(ElementName = "ProjectDescription")]
//        public string ProjectDescription { get; set; }

//        [XmlElement(ElementName = "Client")]
//        public string Client { get; set; }

//        [XmlElement(ElementName = "Engineer")]
//        public string Engineer { get; set; }

//        [XmlElement(ElementName = "Intensity")]
//        public bool Intensity { get; set; }

//        [XmlElement(ElementName = "DateMultiplier")]
//        public double DateMultiplier { get; set; }

//        [XmlElement(ElementName = "RegionMultiplier")]
//        public int RegionMultiplier { get; set; }

//        [XmlElement(ElementName = "EngineSeedValue")]
//        public int EngineSeedValue { get; set; }

//        [XmlElement(ElementName = "Building")]
//        public Building Building { get; set; }

//        [XmlElement(ElementName = "AnalysisCases")]
//        public AnalysisCases AnalysisCases { get; set; }

//        [XmlAttribute(AttributeName = "FileVersion")]
//        public DateTime FileVersion { get; set; }

//        [XmlText]
//        public string Text { get; set; }
//    }

//    [XmlRoot(ElementName = "EDP")]
//    public class EDP
//    {

//        [XmlElement(ElementName = "Direction")]
//        public int Direction { get; set; }

//        [XmlElement(ElementName = "NumEQs")]
//        public int NumEQs { get; set; }

//        [XmlElement(ElementName = "BetaM")]
//        public double BetaM { get; set; }

//        [XmlElement(ElementName = "BetaGM")]
//        public double BetaGM { get; set; }

//        [XmlElement(ElementName = "EDPArray")]
//        public List<EDPArray> EDPArray { get; set; } //1 array with drift, 1 array with acc
//    }

//    #endregion

    public enum PlanDirection
    {
        X,
        Y,
        Nondirectional
    }

    [XmlRoot(ElementName = "PerformanceGroup")]
    public class PerformanceGroup
    {
        [XmlIgnore]
        public int Id { get; set; }

        [XmlIgnore]
        public int Storey { get; set; }

        [XmlIgnore]
        public PlanDirection Direction { get; set; }

        [XmlElement(ElementName = "Quantity")]
        public double Quantity { get; set; }

        [XmlElement(ElementName = "PopulationModelName")]
        public string PopulationModelName { get; set; }

        [XmlElement(ElementName = "QuantityUncertainty")]
        public double QuantityUncertainty { get; set; }

        [XmlElement(ElementName = "Correlation")]
        public double Correlation { get; set; }

        [XmlElement(ElementName = "EDPGroupName")]
        public string EDPGroupName { get; set; }

        [XmlElement(ElementName = "FragilityType")]
        public string FragilityType { get; set; }
    }
        

    [XmlRoot(ElementName = "EDPArray")]
    public class EDPArray
    {
        [XmlIgnore]
        public string AnalysisName { get; set; }

        [XmlIgnore]
        public PlanDirection Direction { get; set; }

        [XmlElement(ElementName = "NumEQs")]
        public int NumEQs { get; set; }

        [XmlElement(ElementName = "NumEntries")]
        public int NumEntries { get; set; }

        [XmlElement(ElementName = "EDPTypeName")]
        public string EDPTypeName { get; set; }

        [XmlElement(ElementName = "DispersionValue")]
        public double DispersionValue { get; set; }

        [XmlElement(ElementName = "EDPGroupName")]
        public string EDPGroupName { get; set; }
        
        private IEnumerable<double[]> _array;

        [XmlIgnore]
        public IEnumerable<double[]> Array
        {
            get { return _array; }
            set
            {
                if (value is IEnumerable<double[]> listArray && listArray is not null)
                {
                    if (listArray.FirstOrDefault() is not null)
                    {
                        _array = listArray;
                        ArrayValues = ArrayToString(_array);
                    }
                    else
                    {
                        throw new ArgumentNullException("EdpArray: first element cannot be null.");
                    }
                }
                else
                {
                    throw new ArgumentNullException("EdpArray: array must not be null.");
                }
            }
        }


        [XmlElement(ElementName = "ArrayValues")]
        public string ArrayValues { get; set; }

        public static string ArrayToString(IEnumerable<double[]> array)
        {
            StringBuilder arrayBuilder = new();
            StringBuilder rowBuilder = new();
            if (array.FirstOrDefault() is double[] firstElement)
            {
                int ncols = firstElement!.Length;
                foreach (double[] row in array)
                {
                    for (int j = 0; j < ncols; j++)
                    {
                        if (j == 0)
                        {
                            rowBuilder.Append($"{row[j]}");
                        }
                        else
                        {
                            rowBuilder.Append($",{row[j]}");
                        }
                    }
                    arrayBuilder.AppendLine(rowBuilder.ToString());
                    rowBuilder.Clear();
                }
                return arrayBuilder.ToString();
            }
            else
            {
                throw new ArgumentNullException("First element of EdpArray cannot be null");
            }
            
        }

        public static string ArrayToString(double[,] array)
        {
            StringBuilder arrayBuilder = new StringBuilder();
            StringBuilder rowBuilder = new StringBuilder();
            int nrows = array.GetLength(0);
            int ncols = array.GetLength(1);
            for (int i = 0; i < nrows; i++)
            {
                for (int j = 0; j < ncols; j++)
                {
                    if (j == 0)
                    {
                        rowBuilder.Append($"{array[i, j]}");
                    }
                    else
                    {
                        rowBuilder.Append($",{array[i, j]}");
                    }
                    
                }
                arrayBuilder.AppendLine( rowBuilder.ToString() );
                rowBuilder.Clear();
            }
            return arrayBuilder.ToString();
        }

    }


    [XmlRoot(ElementName = "ResidualDriftEDPs")]
    public class ResidualDriftEDPs
    {
        [XmlElement(ElementName = "EDPArray")]
        public EDPArray EDPArray { get; set; }
    }






}
