using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PactHelper.ResultsClasses
{
    // using System.Xml.Serialization;
    // XmlSerializer serializer = new XmlSerializer(typeof(ResultSet));
    // using (StringReader reader = new StringReader(xml))
    // {
    //    var test = (ResultSet)serializer.Deserialize(reader);
    // }

    [XmlRoot(ElementName = "EDPType")]
    public class EDPType
    {

        [XmlElement(ElementName = "Dimension")]
        public string Dimension { get; set; }

        [XmlElement(ElementName = "TypeName")]
        public string TypeName { get; set; }

        [XmlElement(ElementName = "DefaultUnits")]
        public string DefaultUnits { get; set; }

        [XmlElement(ElementName = "UserDefined")]
        public bool UserDefined { get; set; }
    }

    [XmlRoot(ElementName = "Ratings")]
    public class Ratings
    {

        [XmlElement(ElementName = "DataQuality")]
        public string DataQuality { get; set; }

        [XmlElement(ElementName = "DataRelevance")]
        public string DataRelevance { get; set; }

        [XmlElement(ElementName = "Documentation")]
        public string Documentation { get; set; }

        [XmlElement(ElementName = "Rationality")]
        public string Rationality { get; set; }
    }

    [XmlRoot(ElementName = "Area")]
    public class Area
    {

        [XmlElement(ElementName = "Unit")]
        public string Unit { get; set; }

        [XmlElement(ElementName = "Value")]
        public int Value { get; set; }

        [XmlElement(ElementName = "Area")]
        public Area Area1 { get; set; }
    }

    [XmlRoot(ElementName = "AffectedFloorArea")]
    public class AffectedFloorArea
    {

        [XmlElement(ElementName = "Area")]
        public Area Area { get; set; }
    }

    [XmlRoot(ElementName = "CostConsequence")]
    public class CostConsequence
    {

        [XmlElement(ElementName = "LowerQuantity")]
        public int LowerQuantity { get; set; }

        [XmlElement(ElementName = "MaxAmount")]
        public double MaxAmount { get; set; }

        [XmlElement(ElementName = "UpperQuantity")]
        public int UpperQuantity { get; set; }

        [XmlElement(ElementName = "MinAmount")]
        public double MinAmount { get; set; }

        [XmlElement(ElementName = "Uncertainty")]
        public double Uncertainty { get; set; }

        [XmlElement(ElementName = "CurveType")]
        public string CurveType { get; set; }
    }

    [XmlRoot(ElementName = "TimeConsequence")]
    public class TimeConsequence
    {

        [XmlElement(ElementName = "LowerQuantity")]
        public int LowerQuantity { get; set; }

        [XmlElement(ElementName = "MaxAmount")]
        public DateTime MaxAmount { get; set; }

        [XmlElement(ElementName = "UpperQuantity")]
        public int UpperQuantity { get; set; }

        [XmlElement(ElementName = "MinAmount")]
        public DateTime MinAmount { get; set; }

        [XmlElement(ElementName = "Uncertainty")]
        public double Uncertainty { get; set; }

        [XmlElement(ElementName = "CurveType")]
        public string CurveType { get; set; }
    }

    [XmlRoot(ElementName = "ConsequenceGroup")]
    public class ConsequenceGroup
    {

        [XmlElement(ElementName = "RepairMeasures")]
        public string RepairMeasures { get; set; }

        [XmlElement(ElementName = "TagState")]
        public int TagState { get; set; }

        [XmlElement(ElementName = "UseCasualty")]
        public bool UseCasualty { get; set; }

        [XmlElement(ElementName = "LongLeadFlag")]
        public bool LongLeadFlag { get; set; }

        [XmlElement(ElementName = "AffectedFloorArea")]
        public AffectedFloorArea AffectedFloorArea { get; set; }

        [XmlElement(ElementName = "AffectedDeathRate")]
        public int AffectedDeathRate { get; set; }

        [XmlElement(ElementName = "AffectedInjuryRate")]
        public int AffectedInjuryRate { get; set; }

        [XmlElement(ElementName = "AffectedDeathRateBeta")]
        public int AffectedDeathRateBeta { get; set; }

        [XmlElement(ElementName = "AffectedInjuryRateBeta")]
        public int AffectedInjuryRateBeta { get; set; }

        [XmlElement(ElementName = "RedTagMedian")]
        public int RedTagMedian { get; set; }

        [XmlElement(ElementName = "RedTagBeta")]
        public int RedTagBeta { get; set; }

        [XmlElement(ElementName = "EnergyMedian")]
        public int EnergyMedian { get; set; }

        [XmlElement(ElementName = "EnergyCurveType")]
        public string EnergyCurveType { get; set; }

        [XmlElement(ElementName = "EnergyDispersion")]
        public double EnergyDispersion { get; set; }

        [XmlElement(ElementName = "CarbonMedian")]
        public int CarbonMedian { get; set; }

        [XmlElement(ElementName = "CarbonCurveType")]
        public string CarbonCurveType { get; set; }

        [XmlElement(ElementName = "CarbonDispersion")]
        public double CarbonDispersion { get; set; }

        [XmlElement(ElementName = "CostConsequence")]
        public CostConsequence CostConsequence { get; set; }

        [XmlElement(ElementName = "TimeConsequence")]
        public TimeConsequence TimeConsequence { get; set; }
    }

    [XmlRoot(ElementName = "DamageState")]
    public class DamageState
    {

        [XmlElement(ElementName = "Name")]
        public object Name { get; set; }

        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "DamageImageName")]
        public string DamageImageName { get; set; }

        [XmlElement(ElementName = "ConsequenceGroup")]
        public ConsequenceGroup ConsequenceGroup { get; set; }

        [XmlElement(ElementName = "Median")]
        public double Median { get; set; }

        [XmlElement(ElementName = "Beta")]
        public double Beta { get; set; }

        [XmlElement(ElementName = "Percent")]
        public double Percent { get; set; }

        [XmlElement(ElementName = "DamageStates")]
        public DamageStates DamageStates { get; set; }

        [XmlElement(ElementName = "DSNum")]
        public int DSNum { get; set; }

        [XmlElement(ElementName = "SDSRand")]
        public double SDSRand { get; set; }

        [XmlElement(ElementName = "Consequence")]
        public Consequence Consequence { get; set; }

        [XmlElement(ElementName = "DSGroup")]
        public DSGroup DSGroup { get; set; }
    }

    [XmlRoot(ElementName = "DamageStates")]
    public class DamageStates
    {

        [XmlElement(ElementName = "DSGroupType")]
        public string DSGroupType { get; set; }

        [XmlElement(ElementName = "DamageState")]
        public List<DamageState> DamageState { get; set; }
    }

    [XmlRoot(ElementName = "FragilityCurve")]
    public class FragilityCurve
    {

        [XmlElement(ElementName = "UniqueID")]
        public string UniqueID { get; set; }

        [XmlElement(ElementName = "ID")]
        public string ID { get; set; }

        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "BasicUnit")]
        public string BasicUnit { get; set; }

        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "Author")]
        public string Author { get; set; }

        [XmlElement(ElementName = "Correlation")]
        public int Correlation { get; set; }

        [XmlElement(ElementName = "Directional")]
        public bool Directional { get; set; }

        [XmlElement(ElementName = "EDPType")]
        public EDPType EDPType { get; set; }

        [XmlElement(ElementName = "Ratings")]
        public Ratings Ratings { get; set; }

        [XmlElement(ElementName = "Official")]
        public bool Official { get; set; }

        [XmlElement(ElementName = "DateCreated")]
        public DateTime DateCreated { get; set; }

        [XmlElement(ElementName = "Approved")]
        public bool Approved { get; set; }

        [XmlElement(ElementName = "Incomplete")]
        public bool Incomplete { get; set; }

        [XmlElement(ElementName = "Notes")]
        public string Notes { get; set; }

        [XmlElement(ElementName = "UseEDPValueOfFloorAbove")]
        public bool UseEDPValueOfFloorAbove { get; set; }

        [XmlElement(ElementName = "DamageStates")]
        public DamageStates DamageStates { get; set; }

        [XmlAttribute(AttributeName = "FileVersion")]
        public double FileVersion { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "AllUniqueFragilites")]
    public class AllUniqueFragilites
    {

        [XmlElement(ElementName = "FragilityCurve")]
        public List<FragilityCurve> FragilityCurve { get; set; }
    }

    [XmlRoot(ElementName = "TypicalFloorArea")]
    public class TypicalFloorArea
    {

        [XmlElement(ElementName = "Area")]
        public Area Area { get; set; }
    }

    [XmlRoot(ElementName = "Length")]
    public class Length
    {

        [XmlElement(ElementName = "Unit")]
        public string Unit { get; set; }

        [XmlElement(ElementName = "Value")]
        public double Value { get; set; }
    }

    [XmlRoot(ElementName = "TypicalFloorHeight")]
    public class TypicalFloorHeight
    {

        [XmlElement(ElementName = "Length")]
        public Length Length { get; set; }
    }

    [XmlRoot(ElementName = "FragilityDefaults")]
    public class FragilityDefaults
    {

        [XmlElement(ElementName = "TypicalDefaults")]
        public object TypicalDefaults { get; set; }
    }

    [XmlRoot(ElementName = "CollapseMode")]
    public class CollapseMode
    {

        [XmlElement(ElementName = "NumFloors")]
        public int NumFloors { get; set; }

        [XmlElement(ElementName = "Probability")]
        public double Probability { get; set; }

        [XmlElement(ElementName = "FloorPercentages")]
        public DateTime FloorPercentages { get; set; }

        [XmlElement(ElementName = "FloorDeathRates")]
        public string FloorDeathRates { get; set; }

        [XmlElement(ElementName = "FloorInjuryRates")]
        public string FloorInjuryRates { get; set; }

        [XmlElement(ElementName = "FloorDeathRateBetas")]
        public string FloorDeathRateBetas { get; set; }

        [XmlElement(ElementName = "FloorInjuryRateBetas")]
        public string FloorInjuryRateBetas { get; set; }
    }

    [XmlRoot(ElementName = "CollapseModes")]
    public class CollapseModes
    {

        [XmlElement(ElementName = "UseCollapse")]
        public bool UseCollapse { get; set; }

        [XmlElement(ElementName = "NumFloors")]
        public int NumFloors { get; set; }

        [XmlElement(ElementName = "Beta")]
        public double Beta { get; set; }

        [XmlElement(ElementName = "Median")]
        public DateTime Median { get; set; }

        [XmlElement(ElementName = "CollapseMode")]
        public List<CollapseMode> CollapseMode { get; set; }
    }

    [XmlRoot(ElementName = "PopulationModel")]
    public class PopulationModel
    {

        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "PeakOccupantsPer1000SF")]
        public int PeakOccupantsPer1000SF { get; set; }

        [XmlElement(ElementName = "PopulationUncertainty")]
        public double PopulationUncertainty { get; set; }

        [XmlElement(ElementName = "FollowingMaster")]
        public bool FollowingMaster { get; set; }

        [XmlElement(ElementName = "WeekendOccupantsByMonth")]
        public double WeekendOccupantsByMonth { get; set; }

        [XmlElement(ElementName = "WeekendOccupantsByHour")]
        public string WeekendOccupantsByHour { get; set; }

        [XmlElement(ElementName = "WeekdayOccupantsByMonth")]
        public double WeekdayOccupantsByMonth { get; set; }

        [XmlElement(ElementName = "WeekdayOccupantsByHour")]
        public string WeekdayOccupantsByHour { get; set; }
    }

    [XmlRoot(ElementName = "OccupancyTemplatePercentage")]
    public class OccupancyTemplatePercentage
    {

        [XmlElement(ElementName = "ID")]
        public string ID { get; set; }

        [XmlElement(ElementName = "PopulationModel")]
        public PopulationModel PopulationModel { get; set; }

        [XmlElement(ElementName = "FollowingMaster")]
        public bool FollowingMaster { get; set; }

        [XmlElement(ElementName = "Percent")]
        public int Percent { get; set; }
    }

    [XmlRoot(ElementName = "TypicalOccupancyTemplates")]
    public class TypicalOccupancyTemplates
    {

        [XmlElement(ElementName = "OccupancyTemplatePercentage")]
        public OccupancyTemplatePercentage OccupancyTemplatePercentage { get; set; }
    }

    [XmlRoot(ElementName = "Height")]
    public class Height
    {

        [XmlElement(ElementName = "Length")]
        public Length Length { get; set; }
    }

    [XmlRoot(ElementName = "LengthDir1")]
    public class LengthDir1
    {

        [XmlElement(ElementName = "Length")]
        public Length Length { get; set; }
    }

    [XmlRoot(ElementName = "LengthDir2")]
    public class LengthDir2
    {

        [XmlElement(ElementName = "Length")]
        public Length Length { get; set; }
    }

    [XmlRoot(ElementName = "OccupancyTemplates")]
    public class OccupancyTemplates
    {

        [XmlElement(ElementName = "OccupancyTemplatePercentage")]
        public OccupancyTemplatePercentage OccupancyTemplatePercentage { get; set; }
    }

    [XmlRoot(ElementName = "PerformanceGroup")]
    public class PerformanceGroup
    {

        [XmlElement(ElementName = "Quantity")]
        public double Quantity { get; set; }

        [XmlElement(ElementName = "PopulationModelName")]
        public string PopulationModelName { get; set; }

        [XmlElement(ElementName = "QuantityUncertainty")]
        public int QuantityUncertainty { get; set; }

        [XmlElement(ElementName = "Correlation")]
        public int Correlation { get; set; }

        [XmlElement(ElementName = "EDPGroupName")]
        public string EDPGroupName { get; set; }

        [XmlElement(ElementName = "FragilityType")]
        public string FragilityType { get; set; }
    }

    [XmlRoot(ElementName = "Direction")]
    public class Direction
    {

        [XmlElement(ElementName = "PerformanceGroup")]
        public List<PerformanceGroup> PerformanceGroup { get; set; }

        [XmlElement(ElementName = "DirNum")]
        public int DirNum { get; set; }

        [XmlElement(ElementName = "FloorNum")]
        public int FloorNum { get; set; }

        [XmlElement(ElementName = "PG")]
        public List<PG> PG { get; set; }
    }

    [XmlRoot(ElementName = "Floor")]
    public class Floor
    {

        [XmlElement(ElementName = "Direction")]
        public List<Direction> Direction { get; set; }

        [XmlElement(ElementName = "PopulationInfo")]
        public string PopulationInfo { get; set; }

        [XmlElement(ElementName = "IsCollapsed")]
        public bool IsCollapsed { get; set; }

        [XmlElement(ElementName = "CollapseDeaths")]
        public int CollapseDeaths { get; set; }

        [XmlElement(ElementName = "CollapseInjuries")]
        public int CollapseInjuries { get; set; }

        [XmlElement(ElementName = "CollapseDeathRateBetaRand")]
        public int CollapseDeathRateBetaRand { get; set; }

        [XmlElement(ElementName = "CollapseInjuryRateBetaRand")]
        public int CollapseInjuryRateBetaRand { get; set; }

        [XmlElement(ElementName = "CollapseProb")]
        public int CollapseProb { get; set; }

        [XmlElement(ElementName = "FloorNum")]
        public int FloorNum { get; set; }
    }

    [XmlRoot(ElementName = "Building")]
    public class Building
    {

        [XmlElement(ElementName = "NumStories")]
        public int NumStories { get; set; }

        [XmlElement(ElementName = "TypicalFloorArea")]
        public TypicalFloorArea TypicalFloorArea { get; set; }

        [XmlElement(ElementName = "TypicalFloorHeight")]
        public TypicalFloorHeight TypicalFloorHeight { get; set; }

        [XmlElement(ElementName = "ReplacementCost")]
        public int ReplacementCost { get; set; }

        [XmlElement(ElementName = "CoreReplacementCost")]
        public int CoreReplacementCost { get; set; }

        [XmlElement(ElementName = "PercentLossThreshold")]
        public int PercentLossThreshold { get; set; }

        [XmlElement(ElementName = "ReplacementTime")]
        public int ReplacementTime { get; set; }

        [XmlElement(ElementName = "ReplacementEnergy")]
        public int ReplacementEnergy { get; set; }

        [XmlElement(ElementName = "ReplacementCarbon")]
        public int ReplacementCarbon { get; set; }

        [XmlElement(ElementName = "MaxWorkersPerSF")]
        public double MaxWorkersPerSF { get; set; }

        [XmlElement(ElementName = "UseResidualDrift")]
        public bool UseResidualDrift { get; set; }

        [XmlElement(ElementName = "ResidualDriftMedian")]
        public double ResidualDriftMedian { get; set; }

        [XmlElement(ElementName = "ResidualDriftDisp")]
        public double ResidualDriftDisp { get; set; }

        [XmlElement(ElementName = "FragilityDefaults")]
        public FragilityDefaults FragilityDefaults { get; set; }

        [XmlElement(ElementName = "CollapseModes")]
        public CollapseModes CollapseModes { get; set; }

        [XmlElement(ElementName = "TypicalOccupancyTemplates")]
        public TypicalOccupancyTemplates TypicalOccupancyTemplates { get; set; }

        [XmlElement(ElementName = "Floor")]
        public List<Floor> Floor { get; set; }
    }

    [XmlRoot(ElementName = "EDPArray")]
    public class EDPArray
    {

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

        [XmlElement(ElementName = "ArrayValues")]
        public string ArrayValues { get; set; }
    }

    [XmlRoot(ElementName = "ResidualDriftEDPs")]
    public class ResidualDriftEDPs
    {

        [XmlElement(ElementName = "EDPArray")]
        public EDPArray EDPArray { get; set; }
    }

    [XmlRoot(ElementName = "EDP")]
    public class EDP
    {

        [XmlElement(ElementName = "Direction")]
        public int Direction { get; set; }

        [XmlElement(ElementName = "NumEQs")]
        public int NumEQs { get; set; }

        [XmlElement(ElementName = "BetaM")]
        public int BetaM { get; set; }

        [XmlElement(ElementName = "BetaGM")]
        public int BetaGM { get; set; }

        [XmlElement(ElementName = "EDPArray")]
        public List<EDPArray> EDPArray { get; set; }
    }

    [XmlRoot(ElementName = "Analysis")]
    public class Analysis
    {

        [XmlElement(ElementName = "AnalysisName")]
        public string AnalysisName { get; set; }

        [XmlElement(ElementName = "SA")]
        public double SA { get; set; }

        [XmlElement(ElementName = "MAFE")]
        public double MAFE { get; set; }

        [XmlElement(ElementName = "SABeta")]
        public int SABeta { get; set; }

        [XmlElement(ElementName = "ModelingDispersion")]
        public double ModelingDispersion { get; set; }

        [XmlElement(ElementName = "NumRealizations")]
        public int NumRealizations { get; set; }

        [XmlElement(ElementName = "NonDirConversionFactor")]
        public DateTime NonDirConversionFactor { get; set; }

        [XmlElement(ElementName = "ResidualDriftEDPs")]
        public ResidualDriftEDPs ResidualDriftEDPs { get; set; }

        [XmlElement(ElementName = "EDP")]
        public List<EDP> EDP { get; set; }

        [XmlElement(ElementName = "AnalysisNum")]
        public int AnalysisNum { get; set; }

        [XmlElement(ElementName = "NonLinearAlgorithm")]
        public string NonLinearAlgorithm { get; set; }

        [XmlElement(ElementName = "Realization")]
        public List<Realization> Realization { get; set; }

        [XmlElement(ElementName = "AnalysisEDPInfo")]
        public AnalysisEDPInfo AnalysisEDPInfo { get; set; }
    }

    [XmlRoot(ElementName = "AnalysisCases")]
    public class AnalysisCases
    {

        [XmlElement(ElementName = "NonDirConversionFactor")]
        public DateTime NonDirConversionFactor { get; set; }

        [XmlElement(ElementName = "MinPointMAFE")]
        public double MinPointMAFE { get; set; }

        [XmlElement(ElementName = "MaxPointMAFE")]
        public double MaxPointMAFE { get; set; }

        [XmlElement(ElementName = "MinPointSA")]
        public double MinPointSA { get; set; }

        [XmlElement(ElementName = "MaxPointSA")]
        public DateTime MaxPointSA { get; set; }

        [XmlElement(ElementName = "DefaultNumEqs")]
        public int DefaultNumEqs { get; set; }

        [XmlElement(ElementName = "NumRealizations")]
        public int NumRealizations { get; set; }

        [XmlElement(ElementName = "Analysis")]
        public List<Analysis> Analysis { get; set; }

        [XmlAttribute(AttributeName = "RunType")]
        public string RunType { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "Project")]
    public class Project
    {

        [XmlElement(ElementName = "ProjectID")]
        public int ProjectID { get; set; }

        [XmlElement(ElementName = "ProjectDescription")]
        public string ProjectDescription { get; set; }

        [XmlElement(ElementName = "Client")]
        public string Client { get; set; }

        [XmlElement(ElementName = "Engineer")]
        public string Engineer { get; set; }

        [XmlElement(ElementName = "Intensity")]
        public bool Intensity { get; set; }

        [XmlElement(ElementName = "DateMultiplier")]
        public double DateMultiplier { get; set; }

        [XmlElement(ElementName = "RegionMultiplier")]
        public int RegionMultiplier { get; set; }

        [XmlElement(ElementName = "EngineSeedValue")]
        public int EngineSeedValue { get; set; }

        [XmlElement(ElementName = "Building")]
        public Building Building { get; set; }

        [XmlElement(ElementName = "AnalysisCases")]
        public AnalysisCases AnalysisCases { get; set; }

        [XmlAttribute(AttributeName = "FileVersion")]
        public DateTime FileVersion { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "DSGroup")]
    public class DSGroup
    {

        [XmlElement(ElementName = "DamageState")]
        public List<DamageState> DamageState { get; set; }

        [XmlElement(ElementName = "DSRand")]
        public double DSRand { get; set; }

        [XmlElement(ElementName = "AllSDSRands")]
        public string AllSDSRands { get; set; }
    }

    [XmlRoot(ElementName = "ItemGroup")]
    public class ItemGroup
    {

        [XmlElement(ElementName = "ItemGroupNum")]
        public int ItemGroupNum { get; set; }

        [XmlElement(ElementName = "NumUnits")]
        public double NumUnits { get; set; }

        [XmlElement(ElementName = "DSGroup")]
        public DSGroup DSGroup { get; set; }
    }

    [XmlRoot(ElementName = "PG")]
    public class PG
    {

        [XmlElement(ElementName = "FragID")]
        public string FragID { get; set; }

        [XmlElement(ElementName = "Population")]
        public string Population { get; set; }

        [XmlElement(ElementName = "EDPGroupName")]
        public string EDPGroupName { get; set; }

        [XmlElement(ElementName = "QuantityUncertaintyRand")]
        public int QuantityUncertaintyRand { get; set; }

        [XmlElement(ElementName = "NumUnits")]
        public double NumUnits { get; set; }

        [XmlElement(ElementName = "EDP")]
        public int EDP { get; set; }

        [XmlElement(ElementName = "ItemGroup")]
        public ItemGroup ItemGroup { get; set; }
    }

    [XmlRoot(ElementName = "Consequence")]
    public class Consequence
    {

        [XmlElement(ElementName = "GlobalNumUnits")]
        public int GlobalNumUnits { get; set; }

        [XmlElement(ElementName = "DCRand")]
        public double DCRand { get; set; }

        [XmlElement(ElementName = "MeanCost")]
        public int MeanCost { get; set; }

        [XmlElement(ElementName = "MedianCost")]
        public int MedianCost { get; set; }

        [XmlElement(ElementName = "FinalCost")]
        public double FinalCost { get; set; }

        [XmlElement(ElementName = "DTRand")]
        public double DTRand { get; set; }

        [XmlElement(ElementName = "MeanTime")]
        public DateTime MeanTime { get; set; }

        [XmlElement(ElementName = "MedianTime")]
        public int MedianTime { get; set; }

        [XmlElement(ElementName = "FinalTime")]
        public double FinalTime { get; set; }

        [XmlElement(ElementName = "DeathRateBetaRand")]
        public double DeathRateBetaRand { get; set; }

        [XmlElement(ElementName = "InjuryRateBetaRand")]
        public double InjuryRateBetaRand { get; set; }

        [XmlElement(ElementName = "AdjDeathRate")]
        public int AdjDeathRate { get; set; }

        [XmlElement(ElementName = "AdjInjuryRate")]
        public int AdjInjuryRate { get; set; }

        [XmlElement(ElementName = "DeathArea")]
        public int DeathArea { get; set; }

        [XmlElement(ElementName = "InjuryArea")]
        public int InjuryArea { get; set; }

        [XmlElement(ElementName = "FinalEEnergy")]
        public double FinalEEnergy { get; set; }

        [XmlElement(ElementName = "FinalECarbon")]
        public double FinalECarbon { get; set; }
    }

    [XmlRoot(ElementName = "RealDamageState")]
    public class RealDamageState
    {

        [XmlElement(ElementName = "PathName")]
        public string PathName { get; set; }

        [XmlElement(ElementName = "QuantityInThisDamageState")]
        public int QuantityInThisDamageState { get; set; }

        [XmlElement(ElementName = "RedTaggablePercentRand")]
        public int RedTaggablePercentRand { get; set; }

        [XmlElement(ElementName = "RedTaggablePercentNeeded")]
        public int RedTaggablePercentNeeded { get; set; }
    }

    [XmlRoot(ElementName = "RealFragility")]
    public class RealFragility
    {

        [XmlElement(ElementName = "FragilityID")]
        public string FragilityID { get; set; }

        [XmlElement(ElementName = "FragDamageTotals")]
        public int FragDamageTotals { get; set; }

        [XmlElement(ElementName = "Totals")]
        public double Totals { get; set; }

        [XmlElement(ElementName = "RealDamageState")]
        public List<RealDamageState> RealDamageState { get; set; }
    }

    [XmlRoot(ElementName = "Pop")]
    public class Pop
    {

        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "Value")]
        public double Value { get; set; }
    }

    [XmlRoot(ElementName = "PopulationModelRands")]
    public class PopulationModelRands
    {

        [XmlElement(ElementName = "Pop")]
        public Pop Pop { get; set; }
    }

    [XmlRoot(ElementName = "PopulationModel_PopPerSF")]
    public class PopulationModelPopPerSF
    {

        [XmlElement(ElementName = "Pop")]
        public Pop Pop { get; set; }
    }

    [XmlRoot(ElementName = "Realization")]
    public class Realization
    {

        [XmlElement(ElementName = "AnalysisNum")]
        public int AnalysisNum { get; set; }

        [XmlElement(ElementName = "RealizationNum")]
        public int RealizationNum { get; set; }

        [XmlElement(ElementName = "Floor")]
        public List<Floor> Floor { get; set; }

        [XmlElement(ElementName = "RealizationTime")]
        public DateTime RealizationTime { get; set; }

        [XmlElement(ElementName = "RealFragility")]
        public List<RealFragility> RealFragility { get; set; }

        [XmlElement(ElementName = "SaT1Rand")]
        public double SaT1Rand { get; set; }

        [XmlElement(ElementName = "SaT1Final")]
        public double SaT1Final { get; set; }

        [XmlElement(ElementName = "CollapseRand")]
        public double CollapseRand { get; set; }

        [XmlElement(ElementName = "CollapseEDPPercent")]
        public double CollapseEDPPercent { get; set; }

        [XmlElement(ElementName = "CollapseModeRand")]
        public double CollapseModeRand { get; set; }

        [XmlElement(ElementName = "CollapseCost")]
        public int CollapseCost { get; set; }

        [XmlElement(ElementName = "TimeRand")]
        public double TimeRand { get; set; }

        [XmlElement(ElementName = "IsCollapsed")]
        public bool IsCollapsed { get; set; }

        [XmlElement(ElementName = "CollapseMode")]
        public int CollapseMode { get; set; }

        [XmlElement(ElementName = "ResidualDriftMedian")]
        public double ResidualDriftMedian { get; set; }

        [XmlElement(ElementName = "ResidualDriftDisp")]
        public double ResidualDriftDisp { get; set; }

        [XmlElement(ElementName = "ResidualDriftRand")]
        public double ResidualDriftRand { get; set; }

        [XmlElement(ElementName = "ResidualDriftEDP")]
        public double ResidualDriftEDP { get; set; }

        [XmlElement(ElementName = "UseResidualDrift")]
        public bool UseResidualDrift { get; set; }

        [XmlElement(ElementName = "ResidualDriftFail")]
        public bool ResidualDriftFail { get; set; }

        [XmlElement(ElementName = "RegionMultiplier")]
        public int RegionMultiplier { get; set; }

        [XmlElement(ElementName = "DateMultiplier")]
        public double DateMultiplier { get; set; }

        [XmlElement(ElementName = "PopulationModelRands")]
        public PopulationModelRands PopulationModelRands { get; set; }

        [XmlElement(ElementName = "PopulationModel_PopPerSF")]
        public PopulationModelPopPerSF PopulationModelPopPerSF { get; set; }
    }

    [XmlRoot(ElementName = "EDPTypeAndName")]
    public class EDPTypeAndName
    {

        [XmlElement(ElementName = "EDPName")]
        public string EDPName { get; set; }

        [XmlElement(ElementName = "EDPType")]
        public EDPType EDPType { get; set; }

        [XmlElement(ElementName = "EDPArray")]
        public EDPArray EDPArray { get; set; }
    }

    [XmlRoot(ElementName = "AllEDPTypesAndNames")]
    public class AllEDPTypesAndNames
    {

        [XmlElement(ElementName = "EDPTypeAndName")]
        public List<EDPTypeAndName> EDPTypeAndName { get; set; }
    }

    [XmlRoot(ElementName = "OriginalEDPValues1")]
    public class OriginalEDPValues1
    {

        [XmlElement(ElementName = "EDPTypeAndName")]
        public List<EDPTypeAndName> EDPTypeAndName { get; set; }
    }

    [XmlRoot(ElementName = "OriginalEDPValues2")]
    public class OriginalEDPValues2
    {

        [XmlElement(ElementName = "EDPTypeAndName")]
        public List<EDPTypeAndName> EDPTypeAndName { get; set; }
    }

    [XmlRoot(ElementName = "KeyValue")]
    public class KeyValue
    {

        [XmlElement(ElementName = "Row")]
        public int Row { get; set; }

        [XmlElement(ElementName = "GroupName")]
        public string GroupName { get; set; }

        [XmlElement(ElementName = "FloorNum")]
        public int FloorNum { get; set; }

        [XmlElement(ElementName = "DirNum")]
        public int DirNum { get; set; }
    }

    [XmlRoot(ElementName = "CombinedMatrixKeys")]
    public class CombinedMatrixKeys
    {

        [XmlElement(ElementName = "KeyValue")]
        public List<KeyValue> KeyValue { get; set; }
    }

    [XmlRoot(ElementName = "EDPI")]
    public class EDPI
    {

        [XmlElement(ElementName = "Matrix")]
        public string Matrix { get; set; }
    }

    [XmlRoot(ElementName = "EDPO")]
    public class EDPO
    {

        [XmlElement(ElementName = "Matrix")]
        public string Matrix { get; set; }
    }

    [XmlRoot(ElementName = "NormRN")]
    public class NormRN
    {

        [XmlElement(ElementName = "Matrix")]
        public string Matrix { get; set; }
    }

    [XmlRoot(ElementName = "AnalysisEDPInfo")]
    public class AnalysisEDPInfo
    {

        [XmlElement(ElementName = "AllEDPTypesAndNames")]
        public List<AllEDPTypesAndNames> AllEDPTypesAndNames { get; set; }

        [XmlElement(ElementName = "AnalysisNum")]
        public List<int> AnalysisNum { get; set; }

        [XmlElement(ElementName = "OriginalEDPValues1")]
        public OriginalEDPValues1 OriginalEDPValues1 { get; set; }

        [XmlElement(ElementName = "OriginalEDPValues2")]
        public OriginalEDPValues2 OriginalEDPValues2 { get; set; }

        [XmlElement(ElementName = "CombinedMatrixKeys")]
        public CombinedMatrixKeys CombinedMatrixKeys { get; set; }

        [XmlElement(ElementName = "NumEqs")]
        public int NumEqs { get; set; }

        [XmlElement(ElementName = "NumRealizations")]
        public int NumRealizations { get; set; }

        [XmlElement(ElementName = "NonDirectionalFactor")]
        public DateTime NonDirectionalFactor { get; set; }

        [XmlElement(ElementName = "UseBuildingResidualDrift")]
        public bool UseBuildingResidualDrift { get; set; }

        [XmlElement(ElementName = "EDPI")]
        public EDPI EDPI { get; set; }

        [XmlElement(ElementName = "EDPO")]
        public EDPO EDPO { get; set; }

        [XmlElement(ElementName = "NormRN")]
        public NormRN NormRN { get; set; }

        [XmlAttribute(AttributeName = "EDPType")]
        public string EDPType { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "ResultSet")]
    public class ResultSet
    {

        [XmlElement(ElementName = "RunDate")]
        public DateTime RunDate { get; set; }

        [XmlElement(ElementName = "AllUniqueFragilites")]
        public AllUniqueFragilites AllUniqueFragilites { get; set; }

        [XmlElement(ElementName = "Project")]
        public Project Project { get; set; }

        [XmlElement(ElementName = "NumRuns")]
        public int NumRuns { get; set; }

        [XmlElement(ElementName = "Analysis")]
        public List<Analysis> Analysis { get; set; }
    }


}
