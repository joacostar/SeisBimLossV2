using HelixToolkit.Wpf;
using InventoryCreator.PerformanceModel;
using InventoryCreator.PerformanceModel.Functions;
using InventoryCreator.PerformanceModel.StructuralAnalysis;
using InventoryCreator.Storage;
using InventoryCreator.View;
using InventoryCreator.ViewModel.Commands;
using MyIfcMethodsLibrary;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using PactHelper.Classes;
//using PactHelper.ResultsClasses;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Ribbon.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Xml;
using Xbim.Common;
using Xbim.Common.Geometry;
using Xbim.Common.Metadata;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;
using Xbim.ModelGeometry.Scene;
using Xbim.Presentation;
using Xbim.Presentation.LayerStyling;
using Xbim.Presentation.Overlay;
//using static InventoryCreator.PerformanceModel.ResultPostProcess;
//using static System.Net.Mime.MediaTypeNames;

namespace InventoryCreator.ViewModel
{
    public class InventoryCreatorVM : INotifyPropertyChanged
    {

        #region PROPERTIES

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        
        private string _nodeOutputFile = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\python\node_output_df.csv";
        public string NodeOutputFile
        {
            get { return _nodeOutputFile; }
            set
            {
                _nodeOutputFile = value;
                OnPropertyChanged();
            }
        }

        private string _driftOutputFile = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\python\drift_output_df_edited.csv";
        public string DriftOutputFile
        {
            get { return _driftOutputFile; }
            set
            {
                _driftOutputFile = value;
                OnPropertyChanged();
            }
        }


        private string _pactBaseInputFile = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Pact_BIMinventory_1\BaseInput.xml";
        public string PactBaseInputFile
        {
            get { return _pactBaseInputFile; }
            set
            {
                _pactBaseInputFile = value;
                OnPropertyChanged();
            }
        }


        private string _structuralAnalysisNodesFile = @"C:\\Users\\Joaquin\\Dropbox\\BuildingProjects\\FEMAP58_Test_2\\Nodes.csv";
        public string StructuralAnalysisNodesFile
        {
            get { return _structuralAnalysisNodesFile; }
            set
            {
                _structuralAnalysisNodesFile = value;
                OnPropertyChanged();
            }
        }

        private string _structuralAnalysisElementsFile = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\\Elements.csv";
        public string StructuralAnalysisElementsFile
        {
            get { return _structuralAnalysisElementsFile; }
            set
            {
                _structuralAnalysisElementsFile = value;
                OnPropertyChanged();
            }
        }

        private double _modelOffsetX = -51.9;
        public double ModelOffsetX
        {
            get { return _modelOffsetX; }
            set
            {
                _modelOffsetX = value;
                OnPropertyChanged();
            }
        }

        private double _modelOffsetY = 0;
        public double ModelOffsetY
        {
            get { return _modelOffsetY; }
            set
            {
                _modelOffsetY = value;
                OnPropertyChanged();
            }
        }

        private double _modelOffsetZ = -0.6;
        public double ModelOffsetZ
        {
            get { return _modelOffsetZ; }
            set
            {
                _modelOffsetZ = value;
                OnPropertyChanged();
            }
        }

        //TODO: get this from Pact base input file
        private string _populationName = "Healthcare";
        public string PopultationName
        {
            get { return _populationName; }
            set
            {
                _populationName = value;
                OnPropertyChanged();
            }
        }

        private List<AnalysisSeriesNameMap> _structuralAnalysisToPactSeriesName = new();
        public List<AnalysisSeriesNameMap> StructuralAnalysisToPactSeriesName
        {
            get { return _structuralAnalysisToPactSeriesName; }
            set
            {
                _structuralAnalysisToPactSeriesName = value;
                OnPropertyChanged();
            }
        }



        private MasterInventory? _masterInventory;
        public MasterInventory? MasterInventory
        {
            get { return _masterInventory; }
            set
            {
                _masterInventory = value;
                OnPropertyChanged();
                ReplaceObservableMasterInventoryInventories();
            }
        }


        public ObservableCollection<Inventory> MasterInventoryInventories { get; set; } = new();


        private Inventory? _selectedMasterInventoryInventory;
        public Inventory? SelectedMasterInventoryInventory
        {
            get { return _selectedMasterInventoryInventory; }
            set
            {
                _selectedMasterInventoryInventory = value;
                OnPropertyChanged();
            }
        }



        public string InventoryStorageDbFile { get; set; } = String.Empty;


        private bool _updatingGUI;
        public bool UpdatingGUI
        {
            get { return _updatingGUI; }
            set
            {
                _updatingGUI = value;
                OnPropertyChanged();
            }
        }

        private bool _colouredByPerformanceGroupNumber = false;
        public bool ColouredByPerformanceGroupNumber
        {
            get { return _colouredByPerformanceGroupNumber; }
            set
            {
                _colouredByPerformanceGroupNumber = value;
                OnPropertyChanged();
            }
        }



        public static ObservableCollection<string> ItemsGroupingCriteria
            => new(Enum.GetNames(typeof(Inventory.InventoryGroupCriteria)));


        public static ObservableCollection<Inventory.ObjectColorCriteria> ColorByOptions
            => new(Enum.GetValues(typeof(Inventory.ObjectColorCriteria)).Cast<Inventory.ObjectColorCriteria>());


        public static ObservableCollection<ResultPostProcess.PgResultGroupCriterion> PgResultsGroupingCriteria
            => new(Enum.GetValues(typeof(ResultPostProcess.PgResultGroupCriterion)).Cast<ResultPostProcess.PgResultGroupCriterion>());


        private ResultPostProcess.PgResultGroupCriterion _selectedPgResultGroupCriterion;
        public ResultPostProcess.PgResultGroupCriterion SelectedPgResultGroupCriterion
        {
            get { return _selectedPgResultGroupCriterion; }
            set
            {
                _selectedPgResultGroupCriterion = value;
                OnPropertyChanged();
            }
        }



        private Inventory.ObjectColorCriteria _colorObjectsBy = Inventory.ObjectColorCriteria.ByDamageState;
        public Inventory.ObjectColorCriteria ColorObjectsBy
        {
            get { return _colorObjectsBy; }
            set
            {
                _colorObjectsBy = value;
                OnPropertyChanged();
            }
        }



        private Inventory.InventoryGroupCriteria _selectedInventoryGroupingCriterion;
        public string SelectedInventoryGroupingCriterion
        {
            get
            {
                return Enum.GetName(typeof(Inventory.InventoryGroupCriteria), _selectedInventoryGroupingCriterion)!;
            }
            set
            {
                _selectedInventoryGroupingCriterion = (Inventory.InventoryGroupCriteria)Enum.Parse(typeof(Inventory.InventoryGroupCriteria), value);
                if (BuildingComponents.Count > 0)
                {
                    CreateGroupedInventory();
                }
            }
        }

        public bool DoAllFromGeom { get; set; } = true;
        

        private string? _filePath = String.Empty;
        public string? FilePath
        {
            get { return _filePath; }
            set
            {
                _filePath = value;
                OnPropertyChanged();
            }
        }


        private IfcStore? _model;
        public IfcStore? Model
        {
            get { return _model; }
            set
            {
                _model = value;
                ModelOverview = _model is not null
                                ? new IfcModelOverview(_model)
                                : null;
                OnPropertyChanged();
                if (_model is not null)
                {
                    BuildingStoreys = _model.Instances.OfType<IIfcBuildingStorey>().ToList();
                }                
            }
        }

        private List<IIfcBuildingStorey> _buildingStoreys = new();
        public List<IIfcBuildingStorey> BuildingStoreys
        {
            get { return _buildingStoreys; }
            set
            {
                _buildingStoreys = value;
                OnPropertyChanged();
            }
        }

        private IIfcBuildingStorey? _selectedStorey;
        public IIfcBuildingStorey? SelectedStorey
        {
            get { return _selectedStorey; }
            set
            {
                _selectedStorey = value;
                OnPropertyChanged();
            }
        }

        private List<StoreyAlias>? _storeyAliases;
        public List<StoreyAlias>? StoreyAliases
        {
            get { return _storeyAliases; }
            set
            {
                if (value is not null)
                {
                    _storeyAliases = value;
                    OnPropertyChanged();
                    if (BuildingInventory is not null)
                    {
                        BuildingInventory.BuildingStoreyAliases = new List<StoreyAlias>(_storeyAliases);
                    }
                }
            }
        }

        private StoreyAlias? _selectedStoreyAlias;
        public StoreyAlias? SelectedStoreyAlias
        {
            get { return _selectedStoreyAlias; }
            set
            {
                _selectedStoreyAlias = value; 
                OnPropertyChanged();
            }
        }

        private Dictionary<StoreyAlias, AnalysisStorey> AnalysisStoreyAliases = new();


        private List<AnalysisStorey> _analysisStoreys = new();
        public List<AnalysisStorey> AnalysisStoreys
        {
            get { return _analysisStoreys; }
            set
            {
                _analysisStoreys = value;
                OnPropertyChanged();
            }
        }



        private DrawingControl3D _drawingControl = new();
        public DrawingControl3D DrawingControl
        {
            get { return _drawingControl; }
            set
            {
                _drawingControl = value;
                OnPropertyChanged();
            }
        }


        private string _computationTime = String.Empty;
        public string ComputationTime
        {
            get { return _computationTime; }
            set
            {
                _computationTime = value;
                OnPropertyChanged();
            }
        }


        private IPersistEntity? _selectedItem;
        public IPersistEntity? SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                if (value is not null)
                {
                    UpdateCumulativeQuantities();
                }
                //if (ColouredByPerformanceGroupNumber) // TODO: this mostly works without affecting mouse selection, but the colour shown in the context menu is lagging behind
                //{
                //    UpdateSelectedItemPGColour();
                //}
            }
        }
        

        private EntitySelection? _selectedItems;
        public EntitySelection? SelectedItems
        {
            get { return _selectedItems; }
            set
            {
                _selectedItems = value;
                UpdateCumulativeQuantities();
                OnPropertyChanged();
            }
        }

        
        private double _selectedItemsCumulativeQuantity;
        public double SelectedItemsCumulativeQuantity
        {
            get { return _selectedItemsCumulativeQuantity; }
            set
            {
                _selectedItemsCumulativeQuantity = value;
                OnPropertyChanged();
            }
        }

        private double _selectedItemsCumulativeQuantityX;
        public double SelectedItemsCumulativeQuantityX
        {
            get { return _selectedItemsCumulativeQuantityX; }
            set
            {
                _selectedItemsCumulativeQuantityX = value;
                OnPropertyChanged();
            }
        }

        private double _selectedItemsCumulativeQuantityY;
        public double SelectedItemsCumulativeQuantityY
        {
            get { return _selectedItemsCumulativeQuantityY; }
            set
            {
                _selectedItemsCumulativeQuantityY = value;
                OnPropertyChanged();
            }
        }


        private InventoryItem? _selectedInventoryItem;
        public InventoryItem? SelectedInventoryItem
        {
            get { return _selectedInventoryItem; }
            set
            {
                _selectedInventoryItem = value;
                OnPropertyChanged();
            }
        }


        private ObservableCollection<InventoryItem> _selectedInventoryItems = new();
        public ObservableCollection<InventoryItem> SelectedInventoryItems
        {
            get { return _selectedInventoryItems; }
            set
            {
                _selectedInventoryItems = value;
                SelectedInventoryItemsNumber = _selectedInventoryItems.Count;
                OnPropertyChanged();
            }
        }


        public static List<Type> ExcludedIfcTypes
            => new()
            {
                typeof(Xbim.Ifc2x3.ProductExtension.IfcOpeningElement),
                typeof(Xbim.Ifc4.ProductExtension.IfcOpeningElement)
            };


        private IfcModelOverview? _modelOverview;
        public IfcModelOverview? ModelOverview
        {
            get { return _modelOverview; }
            set
            {
                _modelOverview = value;
                OnPropertyChanged();
            }
        }


        private Inventory? _buildingInventory;
        public Inventory? BuildingInventory
        {
            get { return _buildingInventory; }
            set
            {
                _buildingInventory = value;
                OnPropertyChanged();
                ComputeDistanceFromNodes();
            }
        }


        private ObservableCollection<InventoryItem> _buildingComponents = new();
        public ObservableCollection<InventoryItem> BuildingComponents
        {
            get { return _buildingComponents; }
            set
            {
                _buildingComponents = value;
                OnPropertyChanged();
                BuildingInventory?.BuildingComponents?.Clear();
                BuildingInventory?.BuildingComponents?.AddRange(BuildingComponents);
            }
        }


        private ObservableCollection<InventoryItem> _groupedBuildingComponents = new();
        public ObservableCollection<InventoryItem> GroupedBuildingComponents
        {
            get { return _groupedBuildingComponents; }
            set { _groupedBuildingComponents = value; }
        }


        private IIfcClassification? _selectedClassification;
        public IIfcClassification? SelectedClassification
        {
            get => _selectedClassification;
            set
            {
                _selectedClassification = value;
                OnPropertyChanged();
            }
        }


        private IPersistEntity? _selectedElementClass;
        public IPersistEntity? SelectedElementClass
        {
            get => _selectedElementClass;
            set
            {
                _selectedElementClass = value;
                OnPropertyChanged();
            }
        }


        private IfcGroupOverview? _selectedGroup;
        public IfcGroupOverview? SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                _selectedGroup = value;
                OnPropertyChanged();
            }
        }


        private int _selectedItemsNumber;
        public int SelectedItemsNumber
        {
            get { return _selectedItemsNumber; }
            set
            {
                _selectedItemsNumber = value;
                OnPropertyChanged();
            }
        }


        private int _selectedInventoryItemsNumber;
        public int SelectedInventoryItemsNumber
        {
            get { return _selectedInventoryItemsNumber; }
            set
            {
                _selectedInventoryItemsNumber = value;
                OnPropertyChanged();
            }
        }


        private StructuralAnalysisModel? _structuralAnalysisModel;
        public StructuralAnalysisModel? StructuralAnalysisModel
        {
            get { return _structuralAnalysisModel; }
            set
            {
                _structuralAnalysisModel = value;
                OnPropertyChanged();
            }
        }

        // This is temporary
        private StructuralAnalysisResults? _StructuralAnalysisResults;
        public StructuralAnalysisResults? StructuralAnalysisResults
        {
            get { return _StructuralAnalysisResults; }
            set 
            {
                _StructuralAnalysisResults = value;
                OnPropertyChanged();
            }
        }


        private PerformanceZone? _selectedPerformanceZone;
        public PerformanceZone? SelectedPerformanceZone
        {
            get { return _selectedPerformanceZone; }
            set
            {
                _selectedPerformanceZone = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<PerformanceZone> PerformanceZones { get; set; } = new();


        // This is temporary
        private ObservableCollection<PerformanceGroup> _performanceGroups = new();
        public ObservableCollection<PerformanceGroup> PerformanceGroups
        {
            get { return _performanceGroups; }
            set { _performanceGroups = value; }
        }


        private ObservableCollection<EdpArray> _edpArrays = new();
        public ObservableCollection<EdpArray> EdpArrays
        {
            get { return _edpArrays; }
            set { _edpArrays = value; }
        }

        //public ObservableCollection<PactResultSet> PactResults { get; set; }
        public Dictionary<int, List<InventoryItem>>? PeformanceGroupToInventoryItemDict { get; set; }


        private DamageState[,]? _selectedAnalysisDamageStatesMatrix;


        private AnalysisRunResult? _selectedAnalysisRun;
        public AnalysisRunResult? SelectedAnalysisRun
        {
            get { return _selectedAnalysisRun; }
            set
            {
                _selectedAnalysisRun = value;
                OnPropertyChanged();
                if (value is not null)
                {
                    OnSelectedAnalysisRunResultChanged();
                }
            }
        }

        

        public ObservableCollection<int> RealizationNumber { get; set; } = new();


        private int _selectedRealizationNumberIndex;

        private int _selectedRealizationNumber;
        public int SelectedRealizationNumber
        {
            get { return _selectedRealizationNumber; }
            set
            {
                _selectedRealizationNumber = value;
                OnPropertyChanged();

                _selectedRealizationNumberIndex = (value > 0)
                    ? RealizationNumber.ToList().FindIndex(n => n == _selectedRealizationNumber)
                    : RealizationNumber.ToList().Last();
                
                if (PactResultMatrix is not null && _selectedAnalysisDamageStatesMatrix is not null)
                {
                    UpdateRealizationPgResultsList();
                    UpdateSelectedPerformanceGroupsDamageStates();
                    UpdateAnalysisStatsPgValues();
                    ColourEntitiesBy();
                    ResultsAreAggregated = false;
                }
            }
        }
        

        private double _timeRegionalCostFactor = 1.0;
        public double TimeRegionCostFactor
        {
            get { return _timeRegionalCostFactor; }
            set
            {
                _timeRegionalCostFactor = value;
                OnPropertyChanged();
                RealizationRepairCostAdjusted = RealizationRepairCost * _timeRegionalCostFactor;
            }
        }


        private double _medianRepairCost;
        public double MedianRepairCost
        {
            get { return _medianRepairCost; }
            set
            {
                _medianRepairCost = value;
                OnPropertyChanged();
            }
        }

        private double _normalizedMedianRepairCost;

        public double NormalizedMedianRepairCost
        {
            get { return _normalizedMedianRepairCost; }
            set
            {
                _normalizedMedianRepairCost = value;
                OnPropertyChanged();
            }
        }



        private double _meanRepairCost;
        public double MeanRepairCost
        {
            get { return _meanRepairCost; }
            set
            {
                _meanRepairCost = value;
                OnPropertyChanged();
            }
        }

        private double _normalizedMeanRepairCost;
        public double NormalizedMeanRepairCost
        {
            get { return _normalizedMeanRepairCost; }
            set
            {
                _normalizedMeanRepairCost = value;
                OnPropertyChanged();
            }
        }



        private double _realizationRepairCost;
        public double RealizationRepairCost
        {
            get { return _realizationRepairCost; }
            set
            {
                _realizationRepairCost = value;
                OnPropertyChanged();
            }
        }

        private double _realizationRepairCostAdjusted;
        public double RealizationRepairCostAdjusted
        {
            get { return _realizationRepairCostAdjusted; }
            set
            {
                _realizationRepairCostAdjusted = value;
                OnPropertyChanged();
            }
        }

        private double _realizationRepairCostIncludingCollapseOrResDrift;
        public double RealizationRepairCostIncludingCollapseOrResDrift
        {
            get { return _realizationRepairCostIncludingCollapseOrResDrift; }
            set
            {
                _realizationRepairCostIncludingCollapseOrResDrift = value;
                OnPropertyChanged();
            }
        }


        private bool _selectedRealizationCollapsed;
        public bool SelectedRealizationCollapsed
        {
            get { return _selectedRealizationCollapsed; }
            set
            {
                _selectedRealizationCollapsed = value;
                OnPropertyChanged();
            }
        }

        private bool _selectedRealizationResDriftFailed;
        public bool SelectedRealizationResDriftFailed
        {
            get { return _selectedRealizationResDriftFailed; }
            set
            {
                _selectedRealizationResDriftFailed = value;
                OnPropertyChanged();
            }
        }


        private int _numberOfBins = 400;
        public int NumberOfBins
        {
            get { return _numberOfBins; }
            set
            {
                _numberOfBins = value;
                OnPropertyChanged();
                if (value > 0 && PactSelectedAnalysisRunAllRealizationsResults is not null)
                {
                    UpdateAnalysisLossStatistics(PactSelectedAnalysisRunAllRealizationsResults);
                    ComputeLossMafes(RepairCostNormalizationConstant);
                }
            }
        }

        private double _geometricRatio = 1.02;
        public double GeometricRatio
        {
            get { return _geometricRatio; }
            set
            {
                _geometricRatio = value;
                OnPropertyChanged();
                if (value > 0 && PactSelectedAnalysisRunAllRealizationsResults is not null)
                {
                    UpdateAnalysisLossStatistics(PactSelectedAnalysisRunAllRealizationsResults);
                    ComputeLossMafes(RepairCostNormalizationConstant);
                }
            }
        }


        //TODO: try te precompute the dictionaries needed for the coloring
        //private readonly Dictionary<AnalysisRunResult, Dictionary<string, DamageState[]>> _analysisPerformanceGroupResults;
        private Dictionary<string, int> PactPgToIntPg { get; set; } = new();

        public Dictionary<int, string> IntPgToPactPg { get; set; } = new();


        private Dictionary<string, DamageState> _selectedAnalysisPerformanceGroupResult = new();
        public Dictionary<string, DamageState> SelectedAnalysisPerformanceGroupResult
        {
            get { return _selectedAnalysisPerformanceGroupResult; }
            set
            {
                _selectedAnalysisPerformanceGroupResult = value;
                OnPropertyChanged();
                //ColourEntitiesBy();
            }
        }


        private Dictionary<string, double>? _analysisStatsPerformanceGroupValue;
        public Dictionary<string, double>? AnalysisStatsPerformanceGroupValue
        {
            get { return _analysisStatsPerformanceGroupValue; }
            set
            {
                _analysisStatsPerformanceGroupValue = value;
                OnPropertyChanged();
                //ColourEntitiesBy();
            }
        }

        //TODO: the idea was to make this general to store discrete categories or ranges
        public ObservableCollection<ResultCategory<double>> ColoringCategories { get; set; } = new();


        private int _pactResultProgress;
        public int PactResultProgress
        {
            get { return _pactResultProgress; }
            set
            {
                _pactResultProgress = value;
                OnPropertyChanged();
            }
        }


        private PactResultMatrix? _pactResultMatrix;
        public PactResultMatrix? PactResultMatrix
        {
            get { return _pactResultMatrix; }
            set
            {
                _pactResultMatrix = value;
                OnPropertyChanged();
                OnPactResultMatrixChanged();
            }
        }

        private string _pactResultsFilePath = String.Empty;
        public string PactResultsFilePath
        {
            get { return _pactResultsFilePath; }
            set
            {
                _pactResultsFilePath = value;
                OnPropertyChanged();
            }
        }


        private double _repairCostNormalizationConstant;
        public double RepairCostNormalizationConstant
        {
            get { return _repairCostNormalizationConstant; }
            set
            {
                _repairCostNormalizationConstant = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<AnalysisRunResult> AnalysisSeries { get; set; } = new();

        private Dictionary<AnalysisRunResult, Dictionary<int, List<IPerformanceGroupResult>>> PactPerformanceGroupsResults { get; set; } = new();

        private Dictionary<int, List<IPerformanceGroupResult>> PactSelectedAnalysisRunAllRealizationsResults { get; set; } = new();

        public ObservableCollection<IPerformanceGroupResult> SelectedAnalysisPgResults { get; set; } = new();

        public ObservableCollection<IPerformanceGroupResult> TimeBasedAnalysisPgResults { get; set; } = new();

        private bool _resultsAreAggregated = false;
        public bool ResultsAreAggregated
        {
            get { return _resultsAreAggregated; }
            set
            {
                _resultsAreAggregated = value;
                OnPropertyChanged();
            }
        }


        public Dictionary<AnalysisRunResult, double> MafeIntervals { get; set; } = new();

        //public LossRangeCdf SelectedAnalysisLossCdfs { get; set; }

        private LossRangeCdf _selectedAnalysisLossCdfs;
        public LossRangeCdf SelectedAnalysisLossCdfs
        {
            get { return _selectedAnalysisLossCdfs; }
            set
            {
                _selectedAnalysisLossCdfs = value;
                OnPropertyChanged();
            }
        }


        public ObservableCollection<LossRangeMafe> LossMafes { get; set; } = new();

        public ObservableCollection<LossRangeStackedMafe> LossMafesStacked { get; set; } = new();


        private bool _tagsShown = false;
        public bool TagsShown
        {
            get { return _tagsShown; }
            set
            {
                _tagsShown = value;
                OnPropertyChanged();
            }
        }


        private bool _structuralModelShown = false;
        public bool StructuralModelShown
        {
            get { return _structuralModelShown; }
            set
            {
                _structuralModelShown = value;
                OnPropertyChanged();
            }
        }


        private Brush _tagsColor = Brushes.Lime;
        public Brush TagsColor
        {
            get { return _tagsColor; }
            set
            {
                _tagsColor = value;
                OnPropertyChanged();
                if (TagsShown)
                {
                    DisplayPerformanceGroupTags3D();
                }
            }
        }


        private Color? _selectedTagColor = Colors.Lime;
        public Color? SelectedTagColor
        {
            get { return _selectedTagColor; }
            set
            {
                _selectedTagColor = value;
                OnPropertyChanged();
                UpdateTagColorFromSelection();
            }
        }


        private double _verticalCuttingHeight = 0.0;
        public double VerticalCuttingHeight
        {
            get { return _verticalCuttingHeight; }
            set
            {
                _verticalCuttingHeight = value;
                OnPropertyChanged();
                AddCuttingPlane();
            }
        }


        private double _maxModelHeight;
        public double MaxModelHeight
        {
            get { return _maxModelHeight; }
            set
            {
                _maxModelHeight = value;
                OnPropertyChanged();
            }
        }


        private double _minModelHeight;
        public double MinModelHeight
        {
            get { return _minModelHeight; }
            set
            {
                _minModelHeight = value;
                OnPropertyChanged();
            }
        }


        private Dictionary<string, int>? _globalIdPerformanceGroupDict = new();
        public Dictionary<string, int>? GlobalIdPerformanceGroupDict
        {
            get { return _globalIdPerformanceGroupDict; }
            set
            {
                _globalIdPerformanceGroupDict = value;
                OnPropertyChanged();
            }
        }

        private Dictionary<string, IIfcElement> _globalIdIfcElements;
        public Dictionary<string, IIfcElement> GlobalIdIfcElements
        {
            get { return _globalIdIfcElements; }
            set
            {
                _globalIdIfcElements = value;
                OnPropertyChanged();
            }
        }



        private Dictionary<IPersistEntity, int>? _entitiesPerformanceGroupNumbers;
        public Dictionary<IPersistEntity, int>? EntitiesPerformanceGroupNumbers
        {
            get { return _entitiesPerformanceGroupNumbers; }
            set
            {
                _entitiesPerformanceGroupNumbers = value;
                OnPropertyChanged();
            }
        }


        private Dictionary<IIfcElement, InventoryItem?>? _entitiesInventoryItems;
        public Dictionary<IIfcElement, InventoryItem?>? EntitiesInventoryItems
        {
            get { return _entitiesInventoryItems; }
            set
            {
                _entitiesInventoryItems = value;
                OnPropertyChanged();
            }
        }


        private Dictionary<int, Color>? _performanceGroupsColorsDict;


        private HashSet<PerformanceGroupColor>? _performanceGroupsColors;
        public HashSet<PerformanceGroupColor>? PerformanceGroupsColors
        {
            get { return _performanceGroupsColors; }
            set
            {
                if (value is not null)
                {
                    _performanceGroupsColors = value;
                    OnPropertyChanged();
                    _performanceGroupsColorsDict = _performanceGroupsColors.ToDictionary(i => i.PerformanceGroupNumber, i => i.PerformanceGroupVisualColor);
                    //if (ColouredByPerformanceGroupNumber)
                    //{
                    //    ColourEntitiesByPerformanceGroup();
                    //}
                }                
            }
        }

        private Color _selectedItemPGColour;
        public Color SelectedItemPGColour
        {
            get { return _selectedItemPGColour; }
            set
            {
                _selectedItemPGColour = value;
                
                if (EntitiesPerformanceGroupNumbers is not null)
                {
                    if (EntitiesPerformanceGroupNumbers.TryGetValue(SelectedItem!, out int pgNum))
                    {
                        _performanceGroupsColorsDict![pgNum] = _selectedItemPGColour;
                        var pgNumColors = PerformanceGroupsColors?.Where(i => i.PerformanceGroupNumber == pgNum);

                        if (pgNumColors is not null && pgNumColors.Any())
                        {
                            pgNumColors.FirstOrDefault()!.PerformanceGroupVisualColor = _selectedItemPGColour;
                        }
                    }

                    if (ColouredByPerformanceGroupNumber)
                    {
                        ColourEntitiesByPerformanceGroup();
                    }
                }
                OnPropertyChanged();
            }
        }


        public PlotModel LossCdfPlotModel { get; private set; }

        public PlotModel LossMafePlotModel { get; private set; }


        private double _expectedAnnualLoss;
        public double ExpectedAnnualLoss
        {
            get { return _expectedAnnualLoss; }
            set
            {
                _expectedAnnualLoss = value;
                OnPropertyChanged();
            }
        }

        private double _expectedAnnualLossInCurrency;
        public double ExpectedAnnualLossInCurrency
        {
            get { return _expectedAnnualLossInCurrency; }
            set
            {
                _expectedAnnualLossInCurrency = value;
                OnPropertyChanged();
            }
        }


        private double _ealFractionInPlot = 0.85;
        public double EalFractionInPlot
        {
            get { return _ealFractionInPlot; }
            set
            {
                _ealFractionInPlot = value;
                OnPropertyChanged();
                ComputeLossMafes(RepairCostNormalizationConstant);
            }
        }


        public List<OxyColor> PlotColors { get; set; } = new ()
        {
            OxyColors.DarkViolet,
            OxyColors.Fuchsia,
            OxyColors.Red,
            OxyColors.Orange,
            OxyColors.Yellow,
            OxyColors.LimeGreen,
            OxyColors.Cyan,
            OxyColors.DodgerBlue,            
            OxyColors.Blue,
            OxyColors.Wheat,
            OxyColors.Cornsilk //Considers up to 11 intensity analysis
        };


        private int _pgNumbToAssign;
        public int PgNumbToAssign
        {
            get { return _pgNumbToAssign; }
            set
            {
                _pgNumbToAssign = value;
                OnPropertyChanged();
                var selectedItemIds = SelectedItems!.Where(i => i is IIfcElement).Select(i => (i as IIfcElement)!.GlobalId);
                var selectedItems = selectedItemIds.Select(guid => BuildingInventory!.BuildingComponents!.Where(i => i.GlobalId == guid).FirstOrDefault());
                AssignCustomPerformanceGroupNumber(selectedItems!, _pgNumbToAssign);
                UpdateObservableBuildingComponents();
            }
        }


        private int _openingIfcProgressPercent;
        public int OpeningIfcProgressPercent
        {
            get { return _openingIfcProgressPercent; }
            set
            {
                _openingIfcProgressPercent = value;
                OnPropertyChanged();
            }
        }

        private string _openingIfcProgressStatus = String.Empty;
        public string OpeningIfcProgressStatus
        {
            get { return _openingIfcProgressStatus; }
            set
            {
                _openingIfcProgressStatus = value;
                OnPropertyChanged();
            }
        }





        #endregion

        #region COMMANDS


        public ICommand SelectClassificationCommand
            => new RelayCommand(async obj => await GetModelInventoryAsync(),
                                      obj => obj is IIfcClassification);

        
        public ICommand SelectGroupCommand
            => new RelayCommand(obj => SelectElementsFromSelectedGroup(),
                                obj => obj is IfcGroupOverview);

        
        public ICommand HideGroupCommand
            => new RelayCommand(obj => HideElementsFromSelectedGroup(),
                                obj => obj is IfcGroupOverview);
        public ICommand HideElementsInSelectedStoreyCommand
            => new RelayCommand(obj => HideEntities(GetElementsInSelectedStorey()),
                                obj => SelectedStorey is IIfcBuildingStorey);
        public ICommand HideByIfcClassCommand
            => new RelayCommand(obj => HideEntities(GetElementsOfSelectedIfcClass()),
                                obj => true);
        public ICommand HideByIfcTypeCommand
            => new RelayCommand(obj => HideEntities(GetElementsOfSelectedIfcType()),
                                obj => true);



        public ICommand IsolateByClassificationCodeCommand
            => new RelayCommand(obj => IsolateEntities(GetClassifiedElementsBySelectedClassification()),
                                obj => obj is IIfcClassification);
        public ICommand IsolateByIfcClassCommand
            => new RelayCommand(obj => IsolateEntities(GetElementsOfSelectedIfcClass()),
                                obj => true);
        public ICommand IsolateByIfcTypeCommand
            => new RelayCommand(obj => IsolateEntities(GetElementsOfSelectedIfcType()),
                                obj => true);
        public ICommand IsolateByIfcGroupOfElementCommand
            => new RelayCommand(obj => IsolateEntities(GetElementsInElementSameGroup()),
                                obj => true);
        public ICommand IsolateGroupCommand
            => new RelayCommand(obj => IsolateElementsFromSelectedGroup(),
                                obj => obj is IfcGroupOverview);
        public ICommand IsolateByStoreyCommand
            => new RelayCommand(obj => HideEntities(GetElementsInOtherStoreys()),
                                obj => true);
        public ICommand IsolateByAnalysisStoreyCommand
            => new RelayCommand(obj => IsolateEntities(GetElementsOfSelectedElementAnalysisStorey()),
                                obj => true);
        public ICommand IsolateElementsInSelectedStoreyCommand
            => new RelayCommand(obj => IsolateEntities(GetElementsInSelectedStorey()),
                                obj => obj is IIfcBuildingStorey);
        public ICommand IsolateUnclassifiedElementsCommand
            => new RelayCommand(obj => IsolateEntities(GetUnclassifiedElements()),
                                obj => obj is IIfcClassification);



        public ICommand GroupInventoryByStoreyAndClassificationCommand
            => new RelayCommand(obj => CreateGroupedInventory(false),
                                buildingComponents => buildingComponents is not null);

        public ICommand ComputeGroupedInventoryCommand
            => new RelayCommand(obj => CreateGroupedInventory(),
                                buildingComponents => buildingComponents is not null);

        public ICommand GroupInventoryByPerformanceGroupCommand
            => new RelayCommand(obj => CreateGroupedInventory(true),
                                buildingComponents => buildingComponents is not null);

        public ICommand SelectByIfcEntityCommand
            => new RelayCommand(obj => SelectGeometry3DFromElements(GetElementsOfSelectedIfcClass()),
                                obj => obj is IIfcElement);

        public ICommand SelectByIfcTypeCommand
            => new RelayCommand(obj => SelectGeometry3DFromElements(GetElementsOfSelectedIfcType()),
                                obj => obj is IIfcElement);

        public ICommand SelectByPerformanceGroupCommand
            => new RelayCommand(obj => SelectGeometry3DFromElements(GetElementsWithSamePGNumber(DrawingControl.SelectedEntity)),
                                obj => true);

        public ICommand SelectCurtainWallCommand
            => new RelayCommand(obj => SelectGeometry3DFromElements(GetCurtainWallFromPlate(DrawingControl.SelectedEntity)),
                                obj => true);

        public ICommand SelectElementsInSelectedStoreyCommand
            => new RelayCommand(obj => SelectGeometry3DFromElements(GetElementsInSelectedStorey()),
                                obj => true);
        

        

        public ICommand AddStructuralAnalysisModelCommand
            => new RelayCommand(obj => AddStructuralAnalysisModel(),
                                obj => obj is IfcStore);

        public ICommand DisplayStructuralAnalysisNodeTagsCommand
            => new RelayCommand(obj => DisplayStructuralAnalysisNodeTags(),
                                obj => obj is StructuralAnalysisModel);

        public ICommand HideStructuralAnalysisCommand
            => new RelayCommand(obj => HideStructuralAnalysisModel(),
                                obj => obj is true);

        public ICommand DisplayPerformanceGroupTags3DCommand
            => new RelayCommand(obj => DisplayPerformanceGroupTags3D(),
                                obj => BuildingComponents is not null);

        public ICommand DisplayPerformanceGroupTags3DHorizontalCommand
            => new RelayCommand(obj => DisplayPerformanceGroupTags3D(true),
                                obj => BuildingComponents is not null);

        public ICommand ClearOverlaysCommand
            => new RelayCommand(obj => ClearOverlays(),
                                obj => obj is true);

        public ICommand AddCuttingPlaneCommand
            => new RelayCommand(obj => AddCuttingPlane(),
                                obj => obj is not null);

        public ICommand ComputeDistanceFromAnalysisNodesCommand
            => new RelayCommand(obj => ComputeDistanceFromNodes(),
                                obj => obj is StructuralAnalysisResults);

        public ICommand AssignCommonPGNumberCommand
            => new RelayCommand(obj => AssignCommonPGNumber(),
                                obj => obj is IEnumerable<InventoryItem>);

        public ICommand AssignPerformanceGroupFromPerformanceZoneCommand
            => new RelayCommand(obj => AssignPerformanceGroupsFromPerformanceZones(),
                                obj => true);

        public ICommand WritePerformanceGroupsToFileCommand
            => new RelayCommand(obj => PactInputGen.WritePerformanceGroupsToPactFile(PerformanceGroups, PactBaseInputFile),
                                obj => obj is not null && PerformanceGroups.Count > 0);

        public ICommand WriteEdpArraysToFileCommand
            => new RelayCommand(obj => PactInputGen.WriteEdpArraysToPactFile(EdpArrays, PactBaseInputFile),
                                obj => obj is not null && EdpArrays.Count > 0);

        public ICommand WriteToPactInputFileCommand
            => new RelayCommand(obj => PactInputGen.WriteToPactFile(PerformanceGroups.Where(pg => pg.EdpGroupName != "None"), EdpArrays, PactBaseInputFile),
                                obj => obj is not null && EdpArrays.Count > 0);

        
        public ICommand LoadModelCommand
            => new RelayCommand(obj => LoadModel(), obj => true);
        public ICommand LoadPactInputXmlCommand
            => new RelayCommand(obj => LoadFileInput(InputFileType.PactBaseXml), obj => true);
        public ICommand LoadStructuralAnalysisNodesCommand
            => new RelayCommand(obj => LoadFileInput(InputFileType.StructuralAnalysisNodes), obj => true);
        public ICommand LoadStructuralAnalysisElementsCommand
            => new RelayCommand(obj => LoadFileInput(InputFileType.StructuralAnalysisElements), obj => true);
        public ICommand LoadStructuralAnalysisResultsNodesCommand
            => new RelayCommand(obj => LoadFileInput(InputFileType.StructuralAnalysisResultsNodes), obj => true);
        public ICommand LoadStructuralAnalysisResultsDriftsCommand
            => new RelayCommand(obj => LoadFileInput(InputFileType.StructuralAnalysisResultsDrifts), obj => true);

        public InventoryGridSelectionToVMSelectionCommand DataGridSelectionToVMCommand => new(this);
        public SaveInventoryToCsvCommand SaveInventoryToCsvCommand => new(this);
        
        public ICommand LoadStructuralAnalysisResultsCommand
            => new RelayCommand(obj => LoadStructuralAnalysisResults(), obj => obj is StructuralAnalysisModel);

        public ICommand CreatePerformanceGroupsCommand
            => new RelayCommand(obj => CreatePerformanceGroups(), obj => GroupedBuildingComponents.Count > 0);

        public ICommand CreateEDPArraysCommand
            => new RelayCommand(obj => CreateEdpArrays(), obj => GroupedBuildingComponents.Count > 0);

        public ICommand ModifyFragilitiesCommand
            => new RelayCommand(obj => ModifyFragilities(), obj => true);

        public ICommand ComputeAnalysisMeanPgResultsCommand
            => new RelayCommand(obj => ComputeAnalysisMeanPgResults(), obj => obj is not null);

        public ICommand ComputeTimeBasedPgResultsCommand
            => new RelayCommand(obj => ComputeTimeBasedPgResults(), obj => obj is not null);

        public ICommand GroupPgResultObjectsCommand
            => new RelayCommand(obj => GroupPgResultObjects(), obj => !ResultsAreAggregated);

        //public ICommand GetPactXmlResultsCommand
        //    => new RelayCommand(obj => LoadPactXmlResults(), obj => true);


        public ICommand GetPactXmlResultsMatrixCommand
            => new RelayCommand(async obj => await LoadPactXmlResultsMatrixAsync(new Progress<int>(e => PactResultProgress = e), PactFileType.BimAnalysis),
                                obj => true);
        public ICommand GetPactXmlResultsMatrixStandardCommand
            => new RelayCommand(async obj => await LoadPactXmlResultsMatrixAsync(new Progress<int>(e => PactResultProgress = e), PactFileType.Standard),
                                obj => true);

        //public ICommand GetPactXmlResultsMatrixCommand
        //    => new RelayCommand(async obj => await LoadPactXmlResultsMatrixAsync(new Progress<int>(i => Application.Current.Dispatcher.Invoke(() => PactResultProgress = i))),
        //                        obj => true);

        public ICommand ColourEntitiesCommand
            => new RelayCommand(obj => ColourEntitiesByState(), obj => true);

        public ICommand ColourEntitiesByCommand
            => new RelayCommand(obj => ColourEntitiesBy(), obj => true);

        public ICommand ReColourByCommand
            => new RelayCommand(obj => ReColour(), obj => true);

        public ICommand ReColourReDoCategoriesCommand
            => new RelayCommand(obj => ReColour(true), obj => true);

        public ICommand ColourEntitiesByPerformanceGroupCommand
            => new RelayCommand(obj => ColourEntitiesByPerformanceGroup(), obj => true);

        public ICommand LaunchTestingChainCommand
            => new RelayCommand(obj => TestingChain(), obj => true);

        public ICommand CreateNewInventoryCommand
            => new RelayCommand(obj => CreateNewInventory(), obj => true);

        public ICommand LoadSavedInventoryCommand
            => new RelayCommand(obj => LoadInventoryFromStorage(), obj => true);

        public ICommand LoadSavedInventory2Command
            => new RelayCommand(obj => LoadInventoryFromStorage(2), obj => true);

        public ICommand LoadThisSavedInventoryCommand
            => new RelayCommand(async obj => await LoadInventoryFromStorage(SelectedMasterInventoryInventory!.StorageDbFile!), obj => SelectedMasterInventoryInventory is not null);

        public ICommand LoadThisSavedInventory2Command
            => new RelayCommand(async obj => await LoadInventoryFromStorage(SelectedMasterInventoryInventory!.StorageDbFile!, 2), obj => SelectedMasterInventoryInventory is not null);

        public ICommand RenamePerformanceGroupsCommand
            => new RelayCommand(obj => RenamePerformanceGroups(), obj => true);

        public ICommand SaveInventoryChangesCommand
            => new RelayCommand(obj => SaveInventoryChanges(), obj => obj is IEnumerable<InventoryItem>);

        public ICommand SaveInventory2ChangesCommand
            => new RelayCommand(obj => SaveInventoryChanges(2), obj => obj is IEnumerable<InventoryItem>);

        public ICommand SaveThisInventoryChangesCommand
            => new RelayCommand(obj => SaveInventoryChanges(SelectedMasterInventoryInventory!), obj => SelectedMasterInventoryInventory is not null);

        public ICommand SaveThisInventory2ChangesCommand
            => new RelayCommand(obj => SaveInventoryChanges(SelectedMasterInventoryInventory!, 2), obj => SelectedMasterInventoryInventory is not null);

        public ICommand SaveInventoryAsCommand
            => new RelayCommand(obj => SaveInventoryAs(), obj => obj is IEnumerable<InventoryItem>);

        public ICommand SaveInventory2AsCommand
            => new RelayCommand(obj => SaveInventoryAs(2), obj => obj is IEnumerable<InventoryItem>);

        public ICommand RestoreViewCommand
            => new RelayCommand(obj => RestoreDrawingView(),
                                obj => obj is DrawingControl3D);
        public ICommand OpenAssignPGNumberWindowCommand
            => new RelayCommand(obj => OpenAssignCustomPGNumberWindow(),
                                obj => true);

        public ICommand CreatePerformanceZoneCommand
            => new RelayCommand(obj => CreatePerformanceZone(),
                                obj => true);

        public ICommand GetPerformanceZoneFromDrawingCommand
            => new RelayCommand(obj => GetZoneFromDrawing(),
                                obj => true);

        public ICommand DrawPerformanceZoneCommand
            => new RelayCommand(obj => Draw3DRectangle(),
                                obj => obj is PerformanceZone);

        public ICommand CreateNewMasterInventoryCommand
            => new RelayCommand(obj => CreateMasterInventory(),
                                obj => true);

        public ICommand CreateNewMasterInventoryFromInventoriesCommand
            => new RelayCommand(async obj => await CreateMasterInventoryFromInventories(),
                                obj => true);

        public ICommand CreateNewMasterInventoryFromInventories2Command
            => new RelayCommand(async obj => await CreateMasterInventoryFromInventories(2),
                                obj => true);

        public ICommand AddCurrentInventoryToMasterCommand
            => new RelayCommand(obj =>  AddCurrentInventoryToMaster(),
                                obj => true);

        public ICommand SubstituteConsolidatedMasterComponents
            => new RelayCommand(obj => SubstituteConsolidateMasterComponents(),
                                obj => obj is MasterInventory);

        public ICommand AssignStoreyNumberFromItemZcgCommand
            => new RelayCommand(obj => AssignStoreyNumberFromItemZcg(),
                                obj => obj is Inventory inv && inv.BuildingComponents is not null);


        #endregion

        #region CONSTRUCTOR
        public InventoryCreatorVM()
        {
            FilePath = String.Empty;
            ModelOverview = new IfcModelOverview();
            BuildingComponents = new ObservableCollection<InventoryItem>();
            GroupedBuildingComponents = new ObservableCollection<InventoryItem>();
            SelectedInventoryItems = new ObservableCollection<InventoryItem>();
            PerformanceGroups = new ObservableCollection<PerformanceGroup>();
            EdpArrays = new ObservableCollection<EdpArray>();
            RealizationNumber = new ObservableCollection<int>();
            UpdatingGUI = false;
            TagsShown = false;
            StructuralModelShown = false;
        }



        #endregion

        #region METHODS

        private void OnPactResultMatrixChanged()
        {
            if (_pactResultMatrix is not null)
            {
                AnalysisSeries.Clear();
                foreach (var analysis in _pactResultMatrix.AnalysisSeries)
                {
                    AnalysisSeries.Add(analysis);
                }

                PactPgToIntPg.Clear();
                foreach (string pgId in _pactResultMatrix.PerformanceGroupResultMatrix.PerformanceGroupIdIndexes.Keys)
                {
                    bool hasXorY = pgId.Contains('X') || pgId.Contains('Y');
                    int pgIdnum = hasXorY ? int.Parse(pgId[..^1]): int.Parse(pgId);
                    PactPgToIntPg.Add(pgId, pgIdnum);
                }
                IntPgToPactPg = PactPgToIntPg.GroupBy(e => e.Value)
                                             .ToDictionary(grp => grp.First().Value,
                                                           grp => grp.First().Key);

                TimeRegionCostFactor = _pactResultMatrix.PerformanceGroupResultMatrix.DateMultiplier * _pactResultMatrix.PerformanceGroupResultMatrix.RegionMultiplier;
                RepairCostNormalizationConstant = _pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost;

                ReplacePactResultObjects();
                ComputeMafeIntervals();
                ComputeLossMafes(RepairCostNormalizationConstant);

                TimeBasedAnalysisPgResults.Clear();
            }
        }

        private void ComputeLossMafes(double normalizationConstant)
        {
            if (PactResultMatrix is not null)
            {
                LossRangeMafes lossMafes = ResultPostProcess.ComputeLossMafe(PactPerformanceGroupsResults, TimeRegionCostFactor, MafeIntervals, NumberOfBins, GeometricRatio, normalizationConstant);
                double[] lossRange = lossMafes.LossRange;

                LossMafes.Clear();
                foreach (double[] lossMafe in lossMafes.LossMafes)
                {
                    LossMafes.Add(new LossRangeMafe(lossRange, lossMafe));
                }

                List<LossRangeStackedMafe> lossMafesStacked = ResultPostProcess.StackLossMafes(lossRange, lossMafes.LossMafes);

                LossMafesStacked.Clear();
                foreach (var lossRangeLossMafe in lossMafesStacked)
                {
                    LossMafesStacked.Add(lossRangeLossMafe);
                }
                List<double[]> mafesStacked = LossMafesStacked.Select(l => l.LossStackedMafe).ToList();
                (double area, double xAtFraction) = MathFunctions.ComputeCurveAreaAndFraction(lossRange, mafesStacked.First(), EalFractionInPlot);
                double[] intensityAreas = LossMafes.Select(ll => MathFunctions.ComputeCurveArea(ll.LossRange, ll.LossMafe)).ToArray();
                ExpectedAnnualLoss = area;
                ExpectedAnnualLossInCurrency = area * RepairCostNormalizationConstant;
                PlotLossMafe(lossRange, mafesStacked, intensityAreas, xAtFraction);
            }
        }


        private void ComputeMafeIntervals()
        {
            if (PactResultMatrix is not null)
            {
                MafeIntervals.Clear();
                PactResultMatrix.AddMafeIntervalsToAnalysisRunResult();
                foreach (var analysis in PactResultMatrix.AnalysisSeries)
                {
                    double deltaLambda = analysis.MafeInterval;
                    MafeIntervals.Add(analysis, deltaLambda);
                }
            }
        }

        private void ReplacePactResultObjects()
        {
            PactPerformanceGroupsResults.Clear();

            if (PactResultMatrix is not null)
            {
                PactPerformanceGroupsResults = ResultPostProcess.GetPactResultObjects(PactResultMatrix);
            }
        }

        //TODO: ADD BUTTONS TO SUM REPAIR COST OVER STOREYS, FRAGILITIES, AND SO ON, on SelectedAnalysisPgResults
        public void SumPactResultsAccrossFragilities()
        {
            if (SelectedAnalysisPgResults.Count > 0)
            {
                var groupedAnalysisPgResults = SelectedAnalysisPgResults.GroupBy(pgr => pgr.FragilityId);
                //TODO: write functions to sum accross different properties of a list of pgResults and return an equivalent object. Write it in the respective class
            }
        }




        public void UpdateObservableBuildingComponents()
        {
            BuildingComponents.Clear();
            GroupedBuildingComponents.Clear();

            if (BuildingInventory is not null)
            {
                if (BuildingInventory.BuildingComponents is not null)
                {
                    foreach (var item in BuildingInventory.BuildingComponents)
                    {
                        BuildingComponents.Add(item);
                    }
                }                

                if (BuildingInventory.GroupedBuildingComponents is not null)
                {
                    foreach (var item in BuildingInventory.GroupedBuildingComponents)
                    {
                        GroupedBuildingComponents.Add(item);
                    }
                }
                GlobalIdPerformanceGroupDict = BuildingInventory!.BuildingComponents!.ToDictionary(c => c.GlobalId!, c => c.PerformanceGroup);
                UpdatePGInventoryItemDict();
                EntitiesPerformanceGroupNumbers = Model!.Instances.OfType<IIfcElement>()
                    .ToDictionary(e => e as IPersistEntity,
                                  e => GlobalIdPerformanceGroupDict.GetValueOrDefault(e.GlobalId, 0));

                //TODO: change the PG number of IfcPlates that are contained in curtain walls

                UpdatePerformanceGroupColours();
            }
        }

        public void UpdatePerformanceGroupColours()
        {
            List<int> pgNumbers = BuildingInventory!.BuildingComponents!
                .Select(i => i.PerformanceGroup)
                .Distinct()
                .OrderBy(n => n)
                .ToList();

            int whiteColourNumb = 0;
            Dictionary<int, Color> colors = PerformanceGroupColor.GetRandomColoursFromPGNumbers(pgNumbers, whiteColourNumb);

            PerformanceGroupsColors = pgNumbers.Select(n => new PerformanceGroupColor(n, colors[n])).ToHashSet();

            if (ColouredByPerformanceGroupNumber)
            {
                ColourEntitiesByPerformanceGroup();
            }
        }

        private void UpdateSelectedItemPGColour()
        {
            if (ColouredByPerformanceGroupNumber)
            {
                if (SelectedItem is not null && EntitiesPerformanceGroupNumbers is not null)
                {
                    if (EntitiesPerformanceGroupNumbers.TryGetValue(SelectedItem, out int pgNum))
                    {
                        var color = _performanceGroupsColorsDict?.GetValueOrDefault(pgNum, Colors.White);
                        if (color is Color selectedColor)
                        {
                            SelectedItemPGColour = selectedColor;
                        }
                    }
                }
            }            
        }

        
        public void AssignCommonPGNumber()
        {
            EntitySelectionToInventoryItems();
            var items = SelectedInventoryItems.ToList();
            var newItems = Inventory.ApplyUniformPG(SelectedInventoryItems);
            foreach (var item in items)
            {
                BuildingInventory!.BuildingComponents!.Remove(item); //TODO: is this reliable? Am I getting the elements?
            }
            foreach (var item in newItems)
            {
                BuildingInventory!.BuildingComponents!.Add(item);
            }
            
            OnPropertyChanged(nameof(BuildingInventory));
            
            if (TagsShown)
            {
                DisplayPerformanceGroupTags3D();
            }

            UpdateGroupedComponents();

            UpdateObservableBuildingComponents();
        }

        public void UpdateGroupedComponents()
        {
            BuildingInventory!.CreateGroupedComponents(Inventory.InventoryGroupCriteria.ByPerformanceGroup);
            ComputeDistanceFromNodes();
        }

        public void CreateGroupedInventory(bool groupByPerformanceGroup = true)
        {
            Inventory.InventoryGroupCriteria criterion =
                groupByPerformanceGroup
                ? Inventory.InventoryGroupCriteria.ByPerformanceGroup
                : Inventory.InventoryGroupCriteria.ByStoreyAndClassification;
            
            BuildingInventory!.CreateGroupedComponents(criterion);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
        }

        public void CreateGroupedInventory()
        {
            Inventory.InventoryGroupCriteria criterion = SelectedInventoryGroupingCriterion switch
            {
                nameof(Inventory.InventoryGroupCriteria.ByPerformanceGroup) => Inventory.InventoryGroupCriteria.ByPerformanceGroup,
                nameof(Inventory.InventoryGroupCriteria.ByStoreyAndClassification) => Inventory.InventoryGroupCriteria.ByStoreyAndClassification,
                nameof(Inventory.InventoryGroupCriteria.ByStoreyAndClassificationAndAngle) => Inventory.InventoryGroupCriteria.ByStoreyAndClassificationAndAngle,
                _ => Inventory.InventoryGroupCriteria.None
            };                

            BuildingInventory!.CreateGroupedComponents(criterion);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
        }

        public void ShowSelectedItemOnInventory()
        {
            if (SelectedItem is IIfcElement selectedElement && BuildingInventory is not null)
            {
                if (SelectedInventoryItem != null)
                {
                    if (SelectedInventoryItem.GlobalId != selectedElement.GlobalId)
                    {
                        SelectedInventoryItem = BuildingInventory!.BuildingComponents!
                                                   .Where(i => i.GlobalId == selectedElement.GlobalId)
                                                   .FirstOrDefault()!;
                    }
                }
                else
                {
                    SelectedInventoryItem = BuildingInventory!.BuildingComponents!
                                                .Where(i => i.GlobalId == selectedElement.GlobalId)
                                                .FirstOrDefault()!;
                }
                OnPropertyChanged(nameof(SelectedInventoryItem));
            }
        }

        public void EntitySelectionToInventoryItems()
        {
            if (BuildingInventory is not null)
            {
                if (SelectedItems is EntitySelection selectedItems)
                {
                    SelectedInventoryItems.Clear();

                    foreach (var item in selectedItems)
                    {
                        if (item is IIfcPlate plate)
                        {
                            var curtainWall = ElementGeometry.GetIfcCurtainWallFromIfcPlate(plate);
                            SelectedInventoryItems.Add(
                                BuildingInventory.BuildingComponents!
                                                 .Where(i => i.GlobalId == (curtainWall as IIfcElement)!.GlobalId)
                                                 .FirstOrDefault()!);
                        }
                        else
                        {
                            SelectedInventoryItems.Add(
                                BuildingInventory.BuildingComponents!
                                                 .Where(i => i.GlobalId == (item as IIfcElement)!.GlobalId)
                                                 .FirstOrDefault()!);
                        }
                        SelectedInventoryItemsNumber = SelectedInventoryItems.Count;
                    }
                    OnPropertyChanged(nameof(SelectedInventoryItems));
                }
            }
        }

        private void OpenAssignCustomPGNumberWindow()
        {            
            AssignCustomPGWindow pgNumbWindow = new(this);
            var pgNumbVM = pgNumbWindow.DataContext as AssignCustomPGNumberVM;
            if (pgNumbVM is not null)
            {
                var numbs = SelectedItems!.Select(i => EntitiesPerformanceGroupNumbers![i]);
                pgNumbVM.MaximumPGNumber = PeformanceGroupToInventoryItemDict!.Keys.OrderByDescending(n => n).FirstOrDefault();
                pgNumbVM.SetAvailablePGNumbs(numbs);
                pgNumbWindow.Show();
            }
        }

        private void OnSelectedAnalysisRunResultChanged()
        {
            if (SelectedAnalysisRun is not null && PactResultMatrix is not null)
            {
                _selectedAnalysisDamageStatesMatrix = PactResultMatrix.PerformanceGroupResultMatrix.DamageStates[SelectedAnalysisRun];

                //if (SelectedAnalysisRun.NumberOfRealizations != RealizationNumber.Count)
                //{
                    
                //}

                PactPerformanceGroupsResults.TryGetValue(
                    SelectedAnalysisRun,
                    out Dictionary<int, List<IPerformanceGroupResult>>? pgsAndRealizationResults);

                if (pgsAndRealizationResults is not null)
                {
                    PactSelectedAnalysisRunAllRealizationsResults = pgsAndRealizationResults;
                    UpdateAnalysisLossStatistics(PactSelectedAnalysisRunAllRealizationsResults);
                }

                UpdateRealizationNumberList();
                //UpdateSelectedPerformanceGroupsDamageStates();
                //UpdateRealizationResults();
                //TODO: compute mean and median repair cost of each PG
                //TODO: compute EAL for each PG
            }
        }

        private void UpdateRealizationNumberList()
        {
            if (SelectedAnalysisRun is not null)
            {
                RealizationNumber.Clear();

                foreach (int real in Enumerable.Range(1, SelectedAnalysisRun.NumberOfRealizations))
                {
                    RealizationNumber.Add(real);
                }
                if (PactSelectedAnalysisRunAllRealizationsResults.TryGetValue(0, out _))
                {
                    RealizationNumber.Add(0);
                }
                
                SelectedRealizationNumber = RealizationNumber.First();
            }
        }


        private void UpdateAnalysisLossStatistics(Dictionary<int, List<IPerformanceGroupResult>> pgsAndRealizationResults)
        {
            if (SelectedAnalysisRun is not null)
            {
                LossStatistics lossCdf = ResultPostProcess.ComputeRepairCostCdf(
                    SelectedAnalysisRun,
                    pgsAndRealizationResults,
                    TimeRegionCostFactor,
                    GeometricRatio,
                    RepairCostNormalizationConstant,
                    NumberOfBins);
                SelectedAnalysisLossCdfs = new LossRangeCdf(lossCdf.LossRange, lossCdf.LossCdf);
                MedianRepairCost = lossCdf.MedianRepairCost;
                MeanRepairCost = lossCdf.MeanRepairCost;
                NormalizedMedianRepairCost = MedianRepairCost / RepairCostNormalizationConstant;
                NormalizedMeanRepairCost = MeanRepairCost / RepairCostNormalizationConstant;
                PlotLossCdf();
            }
        }


        public void PlotLossCdf()
        {
            LossCdfPlotModel = new PlotModel
            {
                Title = "Loss CDF"
            };
            
            var scatterSeries = new ScatterSeries
            {
                MarkerType = MarkerType.Circle,
                MarkerFill = OxyColors.DodgerBlue,
                MarkerStroke = OxyColors.Black,
                MarkerSize = 3
            };
            
            for (int i = 0; i < SelectedAnalysisLossCdfs.LossRange.Length; i++)
            {
                scatterSeries.Points.Add(new ScatterPoint(SelectedAnalysisLossCdfs.LossRange[i], SelectedAnalysisLossCdfs.LossCdf[i]));
            }
            LossCdfPlotModel.Series.Add(scatterSeries);

            LossCdfPlotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Minimum = 0,
                Maximum = SelectedAnalysisLossCdfs.LossRange.Last(),
                Title = "C [$] / RC"
            });
            LossCdfPlotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Minimum = 0,
                Maximum = 1,
                Title = "P(Loss \u2264 C)"
            });

            OnPropertyChanged(nameof(LossCdfPlotModel));
        }


        public void PlotLossMafe(double[] lossRange, List<double[]> mafesStacked, double[] intensityAreas, double xAtFraction)
        {
            LossMafePlotModel = new PlotModel { Title = "Loss MAFE" };

            LossMafePlotModel.Legends.Add(new Legend()
            {
                LegendPosition = LegendPosition.TopRight
            });

            double[][] mafesStackedArray = mafesStacked.ToArray();
            double[] previousMafeStacked = mafesStackedArray[0].Select(l => 0.0).ToArray();
            
            for (int j = 0; j < mafesStackedArray.Length; j++)
            {
                int ind = mafesStackedArray.Length - 1 - j;
                double areaFraction = intensityAreas[ind] / ExpectedAnnualLoss;
                var areaSeries = new AreaSeries
                {
                    Title = $"{PactResultMatrix!.AnalysisSeries[ind].AnalysisName} ({areaFraction:P1})",
                    Color = OxyColors.Black,
                    StrokeThickness = 1,
                    Fill = PlotColors[j],
                    RenderInLegend = true,
                };

                var lineSeries = new LineSeries (); //Without this empty series the legend does not appear
                
                for (int i = 0; i < lossRange.Length; i++)
                {
                    areaSeries.Points.Add(new DataPoint(lossRange[i], previousMafeStacked[i]));
                    areaSeries.Points2.Add(new DataPoint(lossRange[i], mafesStackedArray[ind][i]));
                }
                
                LossMafePlotModel.Series.Add(areaSeries);
                LossMafePlotModel.Series.Add(lineSeries);
                previousMafeStacked = mafesStackedArray[ind];
            }

            LossMafePlotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Minimum = 0,
                Maximum = xAtFraction,
                Title = "C [$] / RC"
            });
            LossMafePlotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Minimum = 0,
                Title = "\u03BB (Loss > C)"
            });

            OnPropertyChanged(nameof(LossMafePlotModel));
        }


        public void ComputeTotalRepairCost()
        {
            RealizationRepairCost = SelectedAnalysisPgResults.Select(r => r.RepairCost).Sum();
            RealizationRepairCostAdjusted = RealizationRepairCost * TimeRegionCostFactor;
            double collapsedRepairCost = SelectedAnalysisRun!.TotalRepairCost[_selectedRealizationNumberIndex];
            RealizationRepairCostIncludingCollapseOrResDrift = (collapsedRepairCost > 0.0) ? collapsedRepairCost : RealizationRepairCostAdjusted;
        }

        public void UpdateSelectedPerformanceGroupsDamageStates()
        {
            if (PactResultMatrix is not null && _selectedAnalysisDamageStatesMatrix is not null)
            {
                if (SelectedRealizationNumber != 0)
                {
                    int realIndex = RealizationNumber.ToList().FindIndex(n => n == SelectedRealizationNumber);
                    //SelectedAnalysisPerformanceGroupResult = PactResultMatrix.PgIdToDamageState(PactResultMatrix, _selectedAnalysisDamageStatesMatrix, realIndex);
                    SelectedAnalysisPerformanceGroupResult = SelectedAnalysisPgResults.ToDictionary(p => p.Id, p => p.DamageState);
                }
            }
        }


        private void UpdateRealizationPgResultsList() //TODO: compute mean per each analysis and add method to display them. Compute time-based EAL contribution as well.
        {
            if (SelectedAnalysisRun is not null)
            {
                if (PactSelectedAnalysisRunAllRealizationsResults is not null)
                {
                    PactSelectedAnalysisRunAllRealizationsResults.TryGetValue(SelectedRealizationNumber, out List<IPerformanceGroupResult>? pgResults);
                    if (pgResults is not null)
                    {
                        SelectedAnalysisPgResults.Clear();
                        foreach (IPerformanceGroupResult singlePgResult in pgResults)
                        {
                            SelectedAnalysisPgResults.Add(singlePgResult);
                        }
                        SelectedRealizationCollapsed = SelectedAnalysisRun.CollapseFailed[_selectedRealizationNumberIndex];
                        SelectedRealizationResDriftFailed = SelectedAnalysisRun.ResidualDriftFailed[_selectedRealizationNumberIndex];
                        ComputeTotalRepairCost();
                    }
                }
            }
        }

        private void UpdateAnalysisStatsPgValues()
        {
            if (SelectedAnalysisPgResults.First() is IPerformanceGroupResultGroup)
            {
                Func<IPerformanceGroupResultGroup, double>? criteria = ColorObjectsBy switch
                {
                    Inventory.ObjectColorCriteria.ByRepairCost => ipgr => (double)ipgr.RepairCost,
                    Inventory.ObjectColorCriteria.ByRepairCostContribution => ipgr => (double)ipgr.TotalRepairCostContribution,
                    Inventory.ObjectColorCriteria.ByEal => ipgr => (double)ipgr.Eal,
                    Inventory.ObjectColorCriteria.ByEalContribution => ipgr => (double)ipgr.EalContribution,
                    _ => null,
                };
                if (criteria is not null)
                {
                    Dictionary<List<string>, double> aggregatedResultsDict = SelectedAnalysisPgResults.Cast<IPerformanceGroupResultGroup>().ToDictionary(ipgr => ipgr.Ids, criteria);

                    AnalysisStatsPerformanceGroupValue = new Dictionary<string, double>();

                    foreach ((List<string> ids, double result) in aggregatedResultsDict)
                    {
                        foreach (string id in ids)
                        {
                            AnalysisStatsPerformanceGroupValue.Add(id, result);
                        }
                    }
                }                
            }
            else
            {
                Func<IPerformanceGroupResult, double>? criteria = ColorObjectsBy switch
                {
                    Inventory.ObjectColorCriteria.ByRepairCost => ipgr => (double)ipgr.RepairCost,
                    Inventory.ObjectColorCriteria.ByRepairCostContribution => ipgr => (double)ipgr.TotalRepairCostContribution,
                    Inventory.ObjectColorCriteria.ByEal => ipgr => (double)ipgr.Eal,
                    Inventory.ObjectColorCriteria.ByEalContribution => ipgr => (double)ipgr.EalContribution,
                    _ => null,
                };

                AnalysisStatsPerformanceGroupValue = criteria switch
                {
                    Func<IPerformanceGroupResult, double> => SelectedAnalysisPgResults.ToDictionary(ipgr => ipgr.Id, criteria),
                    _ => null,
                };
            }
        }

        //TODO: compute these once, and store them //Before that, colour elements by contribution (allow for grouping by storey, fragility)
        private void ComputeAnalysisMeanPgResults()
        {
            if (PactResultMatrix is not null && SelectedAnalysisRun is not null)
            {
                var pgResults = ResultPostProcess.GetPactMeanAnalysisResultObjects(PactResultMatrix, SelectedAnalysisRun);
                if (pgResults is not null)
                {
                    SelectedAnalysisPgResults.Clear();
                    foreach (IPerformanceGroupResult real in pgResults)
                    {
                        SelectedAnalysisPgResults.Add(real);
                    }
                    SelectedRealizationCollapsed = false;
                    SelectedRealizationResDriftFailed = false;
                    ComputeTotalRepairCost();
                    UpdateAnalysisStatsPgValues();
                    ColourEntitiesBy();
                    ResultsAreAggregated = false;
                }
            }
        }

        private void ComputeTimeBasedPgResults() //TODO: ifc elements for which there's no results should be colored white
        {
            if (PactResultMatrix is not null)
            {
                if (!TimeBasedAnalysisPgResults.Any())
                {
                    var pgResults = ResultPostProcess.GetPactTimeBasedAnalysisResultsObjects(PactResultMatrix);
                    if (pgResults is not null)
                    {
                        SelectedAnalysisPgResults.Clear();
                        TimeBasedAnalysisPgResults.Clear();
                        foreach (IPerformanceGroupResult real in pgResults)
                        {
                            SelectedAnalysisPgResults.Add(real);
                            TimeBasedAnalysisPgResults.Add(real);
                        }
                        SelectedRealizationCollapsed = false;
                        SelectedRealizationResDriftFailed = false;
                        ComputeTotalRepairCost();
                        UpdateAnalysisStatsPgValues();
                        ColourEntitiesBy();
                        ResultsAreAggregated = false;
                    }
                }
                else
                {
                    SelectedAnalysisPgResults.Clear();
                    foreach (IPerformanceGroupResult real in TimeBasedAnalysisPgResults)
                    {
                        SelectedAnalysisPgResults.Add(real);
                    }
                    ResultsAreAggregated = false;
                }
            }
        }

        public void GroupPgResultObjects()//TODO: add command for this, create button and bind
        {
            var groupedResults = SelectedAnalysisPgResults.ToList().GroupPgResultObjects(SelectedPgResultGroupCriterion);
            SelectedAnalysisPgResults.Clear();
            foreach (var groupedResult in groupedResults)
            {
                SelectedAnalysisPgResults.Add(groupedResult);
            }
            ResultsAreAggregated = true;
        }

        public async void ProgressReporting(int progress, object status)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                OpeningIfcProgressPercent = progress;
                OpeningIfcProgressStatus = (string)status;
            });

        }

        public async void ProgressReporting(int progress)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                PactResultProgress = progress;
            });

        }

        public async Task GetModelOverviewAsync()
        {
            
            if (_filePath != null)
            {
                //The instruction below is recommended by the Xbim Team for performance,
                //but in here it caused the process to take longer, and for the Clinic MEP _model
                //besides taking too long, it caused an error about different threads using the same object

                //IfcStore.ModelProviderFactory.UseHeuristicModelProvider();


                await Task.Run(() =>
                {
                    var model = IfcStore.Open(_filePath, null, null, ProgressReporting);

                    //Creating the mesh geometry (in XbimXplorer this is done in a try-catch...)
                    var context = new Xbim3DModelContext(model);
                    context.CreateContext(ProgressReporting);
                    DrawingControl.ProgressReport = ProgressReporting;
                    Model = model;
                    GlobalIdIfcElements = Model.Instances
                                               .OfType<IIfcElement>()
                                               .ToDictionary(e => e.GlobalId.ToString(), e => e);

                    OpeningIfcProgressPercent = 0;
                    OpeningIfcProgressStatus = "Ready";
                });
                
                //Only after creating the geometry we assign the _model so the DrawingControl3D will render it
                //(changes to the _model field don't reflect as property changes for the control)
                
                ModelOverview = await ComputeModelOverviewAsync();
            }
        }

        async Task<IfcModelOverview> ComputeModelOverviewAsync()
        {
            return await Task.Run(() => new IfcModelOverview(Model!));
        }

        public void DoAfterLoadingInventory(List<StoreyAlias>? savedAliases = null)
        {
            if (BuildingInventory is not null)
            {
                if (savedAliases is null)
                {
                    var aliases = StoreyAliases is not null ? new List<StoreyAlias>(StoreyAliases) : null;
                    AddBuildingStoreysAlias(aliases);
                }
                else
                {
                    AddBuildingStoreysAlias(savedAliases);
                }

                var items = BuildingInventory!.BuildingComponents!.ToHashSet();
                EntitiesInventoryItems = Model!.Instances!.OfType<IIfcElement>()!.ToDictionary(i => i, i => items.FirstOrDefault(e => e.GlobalId == i.GlobalId));

                //Analysis storeys
                if (StoreyAliases is not null)
                {
                    AnalysisStoreyAliases = StoreyAlias.GetStoreyElevationRange(StoreyAliases);
                    AnalysisStoreys = AnalysisStoreyAliases.Select(e => e.Value).Distinct().ToList();
                }

                UpdateObservableBuildingComponents();

                XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
                MaxModelHeight = BuildingComponents.Select(c => c.Zcoord + c.LengthZ / 2).OrderBy(c => c).Last();// - graphicalOffset.Z;
                MinModelHeight = BuildingComponents.Select(c => c.Zcoord - c.LengthZ / 2).OrderBy(c => c).First();// - graphicalOffset.Z;
            }
        }


        public async Task GetModelInventoryAsync(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {
            Stopwatch timer = new();
            timer.Start();
            BuildingInventory = await ComputeModelInventoryAsync(classificationName, performanceGroups);
            timer.Stop();
            ComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();

            DoAfterLoadingInventory();
        }

        public async Task<Inventory> ComputeModelInventoryAsync(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {
            var globalIdPerformanceGroups = performanceGroups is null ? GlobalIdPerformanceGroupDict : performanceGroups;
            return (classificationName is null)
                ? await InventoryFunctions.GenerateInventoryFromModelAsync(
                    Model!, SelectedClassification!.Name.ToString(), DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups)
                : await InventoryFunctions.GenerateInventoryFromModelAsync(
                    Model!, classificationName, DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups);
        }


        

        /// <summary>
        /// Return an inventory from given IFC model. Model is opened "silently", not displayed on the visual control of the GUI.
        /// </summary>
        /// <param name="modelFilePath"></param>
        /// <param name="classificationName"></param>
        /// <param name="performanceGroups"></param>
        /// <returns></returns>
        public static async Task<Inventory> ComputeModelInventorySilentAsync(string modelFilePath, string classificationName, Dictionary<string, int> performanceGroups, List<Type> excludedIfcTypes, bool doAllFromGeometry = true)
        {
            IfcStore model = IfcStore.Open(modelFilePath);

            //Creating the mesh geometry (in XbimXplorer this is done in a try-catch...)
            Xbim3DModelContext context = new (model);
            context.CreateContext();

            return await InventoryFunctions.GenerateInventoryFromModelAsync(model, classificationName, doAllFromGeometry, excludedIfcTypes, performanceGroups);
        }


        public void AddBuildingStoreysAlias(IEnumerable<StoreyAlias>? storeyAlias)
        {
            var storeys = Model!.Instances.OfType<IIfcBuildingStorey>();

            if (storeyAlias is not null)
            {
                //BuildingInventory.BuildingStoreyAliases = new List<StoreyAlias>(storeyAlias);
                StoreyAliases = new List<StoreyAlias>(storeyAlias);
            }
            else
            {
                //BuildingInventory.BuildingStoreyAliases = new List<StoreyAlias>(Inventory.IfcStoreysToStoreyAlias(storeys));
                StoreyAliases = new List<StoreyAlias>(Inventory.IfcStoreysToStoreyAlias(storeys));
            }

            var oldInventory = BuildingInventory!.BuildingComponents!.ToList();

            foreach (var item in oldInventory)
            {
                string storeyName = item.ContainedIn!;
                item.Storey = BuildingInventory!.BuildingStoreyAliases!
                                               .Where(s => s.IfcStoreyName == storeyName)
                                               .Select(s => s.StoreyNumber)
                                               .FirstOrDefault();
            }
            BuildingInventory.UpdateComponents(oldInventory!);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));

            //Analysis storeys
            AnalysisStoreyAliases = StoreyAlias.GetStoreyElevationRange(StoreyAliases);

            AnalysisStoreys = AnalysisStoreyAliases.Select(e => e.Value).Distinct().ToList();
        }

        public async void LoadModel()
        {
            ClearModel();

            // Process open file dialog box results
            string? resultFile = LoadFileName("ifc", "Ifc files (.ifc)|*.ifc");
            if (resultFile is not null)
            {
                FilePath = resultFile;
                await GetModelOverviewAsync();
            }
        }

        public void LoadFileInput(InputFileType fileType)
        {
            // Process open file dialog box results
            (string ext, string filter) = fileType switch
            {
                InputFileType.PactBaseXml => ("xml", "XML files (.xml)|*.xml"),
                InputFileType.StructuralAnalysisNodes => ("csv", "CSV files (.csv)|*.csv"),
                InputFileType.StructuralAnalysisElements => ("csv", "CSV files (.csv)|*.csv"),
                InputFileType.StructuralAnalysisResultsNodes => ("csv", "CSV files (.csv)|*.csv"),
                InputFileType.StructuralAnalysisResultsDrifts => ("csv", "CSV files (.csv)|*.csv"),
                _ => (String.Empty, String.Empty)
            };
            if (ext != String.Empty)
            {
                string? resultFile = LoadFileName(ext, filter);
                if (resultFile is not null)
                {
                    switch (fileType)
                    {
                        case InputFileType.PactBaseXml:
                            PactBaseInputFile = resultFile;
                            break;
                        case InputFileType.StructuralAnalysisNodes:
                            StructuralAnalysisNodesFile = resultFile;
                            break;
                        case InputFileType.StructuralAnalysisElements:
                            StructuralAnalysisElementsFile = resultFile;
                            break;
                        case InputFileType.StructuralAnalysisResultsNodes:
                            NodeOutputFile = resultFile;
                            break;
                        case InputFileType.StructuralAnalysisResultsDrifts:
                            DriftOutputFile = resultFile;
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        public enum InputFileType
        {
            PactBaseXml,
            StructuralAnalysisNodes,
            StructuralAnalysisElements,
            StructuralAnalysisResultsNodes,
            StructuralAnalysisResultsDrifts
        }

        public static string? LoadFileName(string ext, string filter)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = "File", // Default file name
                DefaultExt = $".{ext}", // Default file extension
                Filter = filter
            };

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                return dialog.FileName;                
            }
            return null;
        }

        public static List<string>? LoadFileNames(string ext, string filter)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = "", // Default file name
                DefaultExt = $".{ext}", // Default file extension
                Filter = filter,
                Multiselect = true
            };

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                return dialog.FileNames.ToList();
            }
            return null;
        }

        public static string? SaveFileName(string ext, string filter)
        {
            // Configure save file dialog box
            Microsoft.Win32.SaveFileDialog dlg = new()
            {
                FileName = "Document", // Default file name
                DefaultExt = ext, // Default file extension
                Filter = filter, // Filter files by extension
                InitialDirectory = Environment.CurrentDirectory
            };

            // Show save file dialog box
            bool? result = dlg.ShowDialog();

            // Process save file dialog box results
            if (result == true)
            {
                // Save document
                return dlg.FileName;
            }
            else
            {
                return null;
            }
        }

        public void CreateNewInventory(bool silent = false)
        {
            var fileName = SaveFileName("db3", "(.db3)|*.db3");
            
            if (!silent)
            {
                if (fileName is not null)
                {
                    InventoryStorageDbFile = fileName;
                }
            }
        }

        public async void LoadInventoryFromStorage(int version = 1)
        {
            string? fileName = LoadFileName("db3", "(.db3)|*.db3");

            ClearModel();

            if (fileName is not null)
            {
                await LoadInventoryFromStorage(fileName, version);
            }
        }


        
        /// <summary>
        /// Void method to create inventory from saved inventory. It basically loads the PG assignments, loads the IFC model, and computes everything else.
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="version"></param>
        /// <param name="defaultClassificationName"></param>
        /// <returns></returns>
        public async Task LoadInventoryFromStorage(string fileName, int version = 1, string defaultClassificationName = "FEMAP58")
        {
            if (fileName is not null)
            {
                InventoryStorageDbFile = fileName;

                Inventory? inventory = await GetInventoryFromStorage(fileName, ExcludedIfcTypes, DoAllFromGeom, version, defaultClassificationName);

                if (inventory is not null)
                {
                    FilePath = inventory.IfcModelName;

                    await GetModelOverviewAsync();

                    BuildingInventory = inventory;

                    string classificationName = inventory.ClassificationName ?? defaultClassificationName;

                    SelectedClassification = ModelOverview!.ClassificationSchemes!
                                            .Where(c => c.Name == classificationName)
                                            .FirstOrDefault();

                    DoAfterLoadingInventory(inventory.BuildingStoreyAliases);

                    //AddBuildingStoreysAlias(inventory.BuildingStoreyAliases);
                    AssignStoreyNumberFromItemZcg(); //Doing this again because the AddBuildingStoreyAlias undoes the effect
                    AddStructuralAnalysisModel();
                    HideStructuralAnalysisModel();
                    LoadStructuralAnalysisResults();
                    UpdateGroupedComponents();
                    UpdateObservableBuildingComponents();
                    OnPropertyChanged(nameof(BuildingInventory));
                    ComputeDistanceFromNodes();
                    CreatePerformanceGroups();
                    CreateEdpArrays();
                }
            }
        }


        /// <summary>
        /// Return an inventory object from stored inventory.
        /// </summary>
        /// <param name="fileDbName"></param>
        /// <param name="excludedIfcTypes"></param>
        /// <param name="doAllFromGeometry"></param>
        /// <param name="version"></param>
        /// <param name="defaultClassificationName"></param>
        /// <returns></returns>
        public static async Task<Inventory?> GetInventoryFromStorage(string fileDbName, List<Type> excludedIfcTypes, bool doAllFromGeometry, int version = 1, string defaultClassificationName = "FEMAP58")
        {
            if (fileDbName is not null)
            {
                InventoryStorage? inventoryInStore = DatabaseHelper.Read<InventoryStorage>(fileDbName)
                                                                   .FirstOrDefault(); // Assumes just one inventory per db file

                if (inventoryInStore != null)
                {
                    Dictionary<string, int> itemsInStoreDict;

                    if (version == 1)
                    {
                        itemsInStoreDict = DatabaseHelper.Read<InventoryItemStorage>(fileDbName)
                                                         .Where(i => i.InventoryId == inventoryInStore.Id)
                                                         .ToDictionary(i => i.GlobalId!, i => i.PerformanceGroup);
                    }
                    else
                    {
                        itemsInStoreDict = DatabaseHelper.Read<InventoryItemStorage2>(fileDbName)
                                                         .Where(i => i.InventoryId == inventoryInStore.Id)
                                                         .ToDictionary(i => i.GlobalId!, i => i.PerformanceGroup);
                    }

                    string? ifcFilePath = inventoryInStore.IfcModelFilePath;
                    string classificationName = inventoryInStore.ClassificationName ?? defaultClassificationName;

                    Inventory? inventory = await ComputeModelInventorySilentAsync(ifcFilePath!, classificationName, itemsInStoreDict, excludedIfcTypes, doAllFromGeometry);

                    inventory!.Id = inventoryInStore.Id;
                    inventory!.Description = inventoryInStore.Description;
                    inventory!.StorageDbFile = fileDbName;

                    var aliases = DatabaseHelper.Read<StoreyAliasStorage>(fileDbName)
                                                .Where(i => i.InventoryId == inventoryInStore.Id)
                                                .Select(s => new StoreyAlias(s.GlobalId, s.IfcStoreyName, s.StoreyNumber, s.Elevation is null ? 0.0 : (double)s.Elevation))
                                                .ToList();

                    inventory.BuildingStoreyAliases = aliases;
                    
                    foreach (var item in inventory.BuildingComponents!)
                    {
                        string storeyName = item.ContainedIn!;
                        item.Storey = aliases.Where(s => s.IfcStoreyName == storeyName)
                                             .Select(s => s.StoreyNumber)
                                             .FirstOrDefault();
                    }

                    AssignStoreyNumberFromItemZcg(inventory.BuildingComponents!, aliases);

                    return inventory;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }


        public void RestoreDrawingView()
        {
            ColouredByPerformanceGroupNumber = false;
            DrawingControl.RestoreView();
        }

        public void AssignCustomPerformanceGroupNumber(IEnumerable<InventoryItem>? items, int newPgNumb)
        {
            if (items is not null)
            {
                foreach (InventoryItem item in items)
                {
                    item.PerformanceGroup = newPgNumb;
                }
                BuildingInventory!.CreateGroupedComponents(Inventory.InventoryGroupCriteria.ByPerformanceGroup);
                UpdateObservableBuildingComponents();
            }            
        }

        public void RenamePerformanceGroups()
        {
            if (BuildingInventory is not null && BuildingInventory.BuildingComponents is not null)
            {
                InventoryItem.RenamePerformanceGroups(BuildingInventory!.BuildingComponents!);
                UpdateObservableBuildingComponents();
                OnPropertyChanged(nameof(BuildingInventory));
                ComputeDistanceFromNodes();
            }
        }
                
                
        
        public void SaveInventoryChanges(int version = 1)
        {
            if (BuildingInventory is not null && InventoryStorageDbFile is not null)
            {
                BuildingInventory.StorageDbFile = InventoryStorageDbFile;
                SaveInventoryChanges(BuildingInventory, version);
            }
            else
            {
                CreateNewInventory();
                SaveInventoryChanges(version);
            }
        }


        //TODO: test this function.
        /// <summary>
        /// Saves changes in an inventory object to a storage file. This function was created for inventory objects
        /// that are part of a MasterInventory, which were created from individual inventories already stored.
        /// </summary>
        /// <param name="inventory"></param>
        /// <param name="version"></param>
        public static void SaveInventoryChanges(Inventory inventory, int version = 1)
        {
            if (inventory.StorageDbFile is not null)
            {
                // First update or save Inventory
                var saveInventory = new InventoryStorage
                {
                    Id = inventory!.Id,
                    Description = inventory!.Description,
                    IfcModelFilePath = inventory.IfcModelName,
                    IfcModelName = Path.GetFileName(inventory.IfcModelName),
                    ClassificationName = inventory.ClassificationName,
                };

                //DatabaseHelper.SaveItem(saveInventory, inventory.StorageDbFile, x => x.Id == saveInventory.Id);
                DatabaseHelper.SaveItem(saveInventory, inventory.StorageDbFile, x => x.Id >= 0); //Using a dummy filter for elements (>=0) to be able to change the inventory Id number

                // Then update or save InventoryItem
                if (version == 1)
                {
                    List<InventoryItemStorage> saveItems = inventory.BuildingComponents!.Select(item => new InventoryItemStorage
                    {
                        Id = item.EntityLabel,
                        InventoryId = saveInventory.Id,
                        GlobalId = item.GlobalId!,
                        PerformanceGroup = item.PerformanceGroup
                    })
                    .ToList();
                    //DatabaseHelper.SaveItems(saveItems, inventory.StorageDbFile, x => x.InventoryId == saveInventory.Id, x => x.GlobalId!);
                    DatabaseHelper.SaveItems(saveItems, inventory.StorageDbFile, x => x.InventoryId >= 0, x => x.GlobalId!); //Using a dummy filter for elements (>=0) to be able to change the inventory Id number
                }
                else
                {
                    List<InventoryItemStorage2> saveItems = inventory.BuildingComponents!.Select(item => new InventoryItemStorage2
                    {
                        Id = item.EntityLabel,
                        InventoryId = saveInventory.Id,
                        GlobalId = item.GlobalId!,
                        PerformanceGroup = item.PerformanceGroup,
                        Storey = item.Storey is null ? int.MinValue : (int)item.Storey!
                    })
                    .ToList();
                    //DatabaseHelper.SaveItems(saveItems, inventory.StorageDbFile, x => x.InventoryId == saveInventory.Id, x => x.GlobalId!);
                    DatabaseHelper.SaveItems(saveItems, inventory.StorageDbFile, x => x.InventoryId >= 0, x => x.GlobalId!); //Using a dummy filter for elements (>=0) to be able to change the inventory Id number
                }

                // Update or save StoreyAlias
                List<StoreyAliasStorage> saveStoreyAliases = inventory!.BuildingStoreyAliases!.Select(s => new StoreyAliasStorage
                {
                    InventoryId = saveInventory.Id,
                    GlobalId = s.GlobalId,
                    IfcStoreyName = s.IfcStoreyName,
                    StoreyNumber = s.StoreyNumber,
                    Elevation = s.Elevation,
                })
                .ToList();

                //DatabaseHelper.SaveItems(saveStoreyAliases, inventory.StorageDbFile, x => x.InventoryId == saveInventory.Id, x => x.GlobalId);
                DatabaseHelper.SaveItems(saveStoreyAliases, inventory.StorageDbFile, x => x.InventoryId >= 0, x => x.GlobalId); //Using a dummy filter for elements (>=0) to be able to change the inventory Id number
            }
        }

        public void SaveInventoryAs(int version = 1)
        {
            CreateNewInventory();
            SaveInventoryChanges(version);
        }


        public void CreatePerformanceZone()
        {
            int pzNum = PerformanceZones.Any()
                ? PerformanceZones.OrderByDescending(pz => pz.ZoneNumber).First().ZoneNumber + 1
                : 1;

            PerformanceZone zone = new()
            {
                ZoneNumber = pzNum
            };

            PerformanceZones.Add(zone);
            
            //TODO: performance zones can be edited from gridview control
        }

        public void GetZoneFromDrawing()
        {
            if (SelectedPerformanceZone is not null)
            {
                PerformanceZone pz = PerformanceZones.Where(pz => pz.ZoneNumber ==  SelectedPerformanceZone.ZoneNumber).FirstOrDefault()!;
                
                pz.Xcg = DrawingControl.DrawingRectangle.Centre.X;
                pz.Ycg = DrawingControl.DrawingRectangle.Centre.Y;
                pz.Zcg = DrawingControl.DrawingRectangle.Centre.Z;
                pz.LengthX = DrawingControl.DrawingRectangle.LengthX;
                pz.LengthY = DrawingControl.DrawingRectangle.LengthY;
                pz.LengthZ = DrawingControl.DrawingRectangle.LengthZ;

                OnPropertyChanged(nameof(PerformanceZones));
            }
        }

        public void Draw3DRectangle()
        {
            if (SelectedPerformanceZone is not null)
            {
                Color colour = SelectedPerformanceZone!.ZoneColour;
                int tag = SelectedPerformanceZone.ZoneNumber;

                DrawingControl.SetPlanView();

                DrawingControl.DrawingRectangle.InitialColour = colour;
                DrawingControl.DrawingRectangle.Tag = tag;
                DrawingControl.DrawingRectangle.Zmax = MaxModelHeight;
                DrawingControl.DrawingRectangle.Zmin = MinModelHeight;

                DrawingControl.Canvas.MouseDown += DrawingControl.DrawingRectangle.ViewPort_MouseDown;
            }
        }

        public int GetLastPgNumber()
        {
            if (BuildingInventory is not null && BuildingInventory.BuildingComponents is not null)
            {
                return BuildingInventory.BuildingComponents.Select(i => i.PerformanceGroup).OrderByDescending(n => n).FirstOrDefault();
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Define performance groups based on performance zones, assigning pg numbers. It only acts
        /// on items inside performance zones.
        /// </summary>
        public void AssignPerformanceGroupsFromPerformanceZones()
        {
            AssignInventoryItemsToPerformanceZones();

            int nextPgNum = GetLastPgNumber() + 1;

            foreach (PerformanceZone pz in PerformanceZones)
            {
                var itemsPerStorey = pz.ContainedInventoryItems.GroupBy(i => i.Storey);
                foreach (var storeyPzItems in itemsPerStorey)
                {
                    var directionalItems = storeyPzItems.Where(InventoryItem.ItemIsDirectional)
                                                        .OfType<InventoryItem>();
                    var nonDirectionalItems = storeyPzItems.Where(i => !InventoryItem.ItemIsDirectional(i))
                                                           .OfType<InventoryItem>();

                    if (directionalItems is not null)
                    {
                        var fragilityGroups = directionalItems.GroupBy(i => i.FragilityCode);
                        foreach (var fragilityGroup in fragilityGroups)
                        {
                            var itemsWithSameOrient = fragilityGroup.GroupBy(i => i.Angle);
                            foreach (var items in itemsWithSameOrient)
                            {
                                nextPgNum++;
                                AssignCustomPerformanceGroupNumber(items.ToList(), nextPgNum);
                            }
                        }
                    }

                    if (nonDirectionalItems is not null)
                    {
                        var fragilityGroups = nonDirectionalItems.GroupBy(i => i.FragilityCode);
                        foreach (var fragilityGroup in fragilityGroups)
                        {
                            nextPgNum++;
                            AssignCustomPerformanceGroupNumber(fragilityGroup.ToList(), nextPgNum);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Distribute inventory items into performance zones based on cg coordinates.
        /// </summary>
        public void AssignInventoryItemsToPerformanceZones()
        {
            foreach (var pz in PerformanceZones)
            {
                pz.AddInventoryItems(BuildingInventory!.BuildingComponents!);
            }
        }

        public async Task LoadPactXmlResultsMatrixAsync(IProgress<int> progress, PactFileType pactFileType)
        {
            string? resultFile = LoadFileName("xml", "Xml files (.xml)|*.xml");
            if (resultFile is not null)
            {
                PactResultsFilePath = resultFile;
                await Task.Yield();//It seems to help with the progress bar
                Stopwatch timer = new ();
                timer.Start();
                PactResultMatrix = await GetPactXmlResultsMatrixAsync(resultFile, progress, pactFileType);
                timer.Stop();
                ComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();
            }
        }

        public static async Task<PactResultMatrix> GetPactXmlResultsMatrixAsync(string resultFile, IProgress<int> progress, PactFileType pactFileType)
        {
            return await Task.Run(() => PactResultMatrix.ReadResultsFromXmlFile(resultFile, progress, pactFileType));
        }


        public void CloseModel()
        {
            
            Model?.Dispose();
            Model = null;
        }

        public void ClearModel()
        {
            CloseModel();
            DrawingControl.ClearGraphics();
            if (DrawingControl.DefaultLayerStyler is null)
            {
                DrawingControl.DefaultLayerStyler = new SurfaceLayerStyler();
                //ConnectStylerFeedBack();
                DrawingControl.ReloadModel();
            }
                
            //Model = null;
            ModelOverview = null;
            BuildingInventory = null;
            BuildingComponents.Clear();
            GroupedBuildingComponents.Clear();
            SelectedClassification = null;
            ComputationTime = string.Empty;
            StoreyAliases = null;
            ColouredByPerformanceGroupNumber = false;
            StructuralAnalysisResults = null;
            PerformanceGroups.Clear();
            EdpArrays.Clear();
            //PactResultMatrix = null; It may be the case of changing an IFC model but keeping the same Pact results
            //PactResult = null;
        }

        #region Selection Methods

        #region Basic Selection Methods
        //The following two methods use logic copied from XbimXplorer
        public void HideEntities(IEnumerable<IPersistEntity>? entities)
        {
            if (entities != null)
            {
                if (DrawingControl.HiddenInstances != null && DrawingControl.HiddenInstances.Count > 0)
                {
                    IEnumerable<IPersistEntity>? singleEntities = DrawingControl.HiddenInstances
                                                                .Concat(entities)
                                                                .Distinct()
                                                                .ToList()
                                                                .AsParallel();
                    DrawingControl.HiddenInstances.Clear();
                    DrawingControl.HiddenInstances.AddRange(singleEntities);
                }
                else
                {
                    DrawingControl.HiddenInstances = new List<IPersistEntity>(entities);
                }
                DrawingControl.ReloadModel(DrawingControl3D.ModelRefreshOptions.ViewPreserveCameraPosition);
            }
        }

        #region IsolateFunctions
        public void IsolateEntities(IEnumerable<IPersistEntity>? entities)
        {
            if (entities != null)
            {
                entities = entities.ToHashSet();

                if (DrawingControl.IsolateInstances != null && DrawingControl.IsolateInstances.Count > 0)
                {                    
                    IEnumerable<IPersistEntity> singleEntities = DrawingControl.IsolateInstances
                                                                .Where(i => entities.Contains(i))
                                                                .ToList()
                                                                .AsParallel();                    
                    DrawingControl.IsolateInstances.Clear();
                    DrawingControl.IsolateInstances.AddRange(singleEntities);
                }
                else
                {
                    DrawingControl.IsolateInstances = new List<IPersistEntity>(entities);
                }

                DrawingControl.ReloadModel(DrawingControl3D.ModelRefreshOptions.ViewPreserveCameraPosition);
            }
        }


        

        public void IsolateElementsFromSelectedGroup()
        {
            if (SelectedGroup != null)
            {
                var elementsFromGroup = GetElementsFromSelectedGroup();
                if (elementsFromGroup != null)
                {
                    IsolateEntities(elementsFromGroup);
                }
            }
        }

        #endregion
        //private void SelectByIfcGroup() => SelectGeometry3DFromElements(GetElementsInElementSameGroup());

        public void SelectGeometry3DFromElements(IEnumerable<IPersistEntity>? entities)
        {
            if (entities != null)
            {
                var selected = new EntitySelection();
                selected.SetRange(entities);
                DrawingControl.SelectedEntity = entities.FirstOrDefault(); //Trick to make possible to unselect all the components after clicking in a blank area
                DrawingControl.Selection = selected;
            }
        }

        

        public void ColourEntitiesBy(bool redefineCategories = true)
        {
            switch (ColorObjectsBy)
            {
                case Inventory.ObjectColorCriteria.ByDamageState:
                    ColourEntitiesByState();
                    break;
                case Inventory.ObjectColorCriteria.ByRepairCost:
                    ColourEntitiesByPropertyValue(redefineCategories);
                    break;
                case Inventory.ObjectColorCriteria.ByRepairCostContribution:
                    ColourEntitiesByPropertyValue(redefineCategories);
                    break;
                case Inventory.ObjectColorCriteria.ByEal:
                    ColourEntitiesByPropertyValue(redefineCategories);
                    break;
                case Inventory.ObjectColorCriteria.ByEalContribution:
                    ColourEntitiesByPropertyValue(redefineCategories);
                    break;
                default:
                    break;
            }
        }

        public void ReColour(bool redefineCategories = false)
        {
            UpdateSelectedPerformanceGroupsDamageStates();
            UpdateAnalysisStatsPgValues();
            ColourEntitiesBy(redefineCategories);
        }

        public void ColourEntitiesByState()
        {
            Dictionary<IPersistEntity, int> entitiesValue = new();
            List<IPersistEntity> currentPgEntities = new();

            if (PactResultMatrix is not null && PeformanceGroupToInventoryItemDict is not null)
            {
                int pgIdNum;
                int previousDs;
                foreach ((string pgId, DamageState ds) in SelectedAnalysisPerformanceGroupResult)
                {
                    pgIdNum = PactPgToIntPg[pgId];

                    if (PeformanceGroupToInventoryItemDict!.TryGetValue(pgIdNum, out List<InventoryItem>? items))
                    {
                        if (items is not null && items.Any())
                        {
                            currentPgEntities.AddRange(GetEntitiesFromInventoryItems(items, GlobalIdIfcElements));

                            foreach (IPersistEntity entity in currentPgEntities)
                            {
                                if (!entitiesValue.TryAdd(entity, (int)ds))
                                {
                                    previousDs = entitiesValue[entity];
                                    entitiesValue[entity] = Math.Max((int)previousDs, (int)ds);
                                }
                            }
                        }
                    }
                    currentPgEntities.Clear();
                }
                
                //TODO: use the version of ColorMesh that takes in the category colors
                DrawingControl.ColorMesh(entitiesValue);
            }
        }

        public void ColourEntitiesByPropertyValue(bool redefineCategories = true) //TODO: Extend this to colour components by percentage of cost.
        {
            Dictionary<IPersistEntity, double> entitiesValue = new();
            List<IPersistEntity> currentPgEntities = new();

            if (AnalysisStatsPerformanceGroupValue is not null && PeformanceGroupToInventoryItemDict is not null)
            {
                int pgIdNum;
                double pgPropValue;
                double pgPreviousPropValue;
                foreach (var resultEntry in AnalysisStatsPerformanceGroupValue)
                {
                    pgIdNum = PactPgToIntPg[resultEntry.Key];
                    pgPropValue = resultEntry.Value;

                    if (PeformanceGroupToInventoryItemDict!.TryGetValue(pgIdNum, out List<InventoryItem>? items))
                    {
                        if (items is not null && items.Any())
                        {
                            currentPgEntities.AddRange(GetEntitiesFromInventoryItems(items, GlobalIdIfcElements));

                            foreach (IPersistEntity entity in currentPgEntities)
                            {
                                if (!entitiesValue.TryAdd(entity, pgPropValue))
                                {
                                    pgPreviousPropValue = entitiesValue[entity];
                                    entitiesValue[entity] = Math.Max(pgPreviousPropValue, pgPropValue);
                                }
                            }
                        }
                    }
                    currentPgEntities.Clear();
                }
                //TODO: compute this in a different method
                double[] propRange = entitiesValue.Select(e => e.Value).ToArray();

                if (redefineCategories || !ColoringCategories.Any())
                {
                    CreateCategories(propRange);
                }

                Dictionary<IPersistEntity, int> entitiesCategories = new();
                foreach (var entVal in entitiesValue)
                {
                    foreach (var cat in ColoringCategories)
                    {
                        if (cat.ContainsValue(entVal.Value))
                        {
                            entitiesCategories.Add(entVal.Key, cat.CategoryNumber);
                            break;
                        }
                    }
                }
                DrawingControl.ColorMesh(ColoringCategories.ToDictionary(c => c.CategoryNumber, c => c.CategoryColor), entitiesCategories);
            }
        }

        public static List<ResultCategory<double>> GetCategories(double[] propRange) //TODO: more automation here
        {
            double max = propRange.Max();
            double min = propRange.Min();
            double interval = max - min;

            List<ResultCategory<double>> categories = new()
            {
                new ResultCategory<double>(0, Colors.White, double.NegativeInfinity, min >= 0 ? -0.99*min : 1.01*min), //for ifcelements without PG number
                new ResultCategory<double>(1, Colors.Aqua, min, min + 0.25*interval),
                new ResultCategory<double>(2, Colors.LimeGreen, min + 0.25*interval, min + 0.50*interval),
                new ResultCategory<double>(3, Colors.Yellow, min + 0.50*interval, min + 0.75*interval),
                new ResultCategory<double>(4, Colors.Red, min + 0.75*interval, max),
            };
            
            return categories;
        }

        public void CreateCategories(double[] propRange)
        {
            ColoringCategories.Clear(); //TODO: make categories interactive

            List<ResultCategory<double>> categories = GetCategories(propRange);

            foreach (var cat in categories)
            {
                ColoringCategories.Add(cat);
            };
        }


        private static List<IPersistEntity> GetEntitiesFromInventoryItems(List<InventoryItem> items, Dictionary<string, IIfcElement> guidToIfcElementDict)
        {
            List<IPersistEntity> matchingEntities = new();

            var curtainWallItems = items.Where(i => i.ExpressType == "IfcCurtainWall");

            if (!curtainWallItems.Any())
            {
                matchingEntities.AddRange(items.Select(i => guidToIfcElementDict[i.GlobalId!] as IPersistEntity));
            }
            else
            {
                foreach (var item in curtainWallItems)
                {
                    var singleCurtainWall = guidToIfcElementDict[item.GlobalId!] as IIfcCurtainWall;
                    if (singleCurtainWall is not null)
                    {
                        var plates = ElementGeometry.GetIfcCurtainWallPlates(singleCurtainWall);
                        if (plates is not null)
                        {
                            matchingEntities.AddRange(plates);
                        }
                    }
                }
                if (curtainWallItems.Count() < items.Count)
                {
                    foreach (var item in items.Where(i => i.ExpressType != "IfcCurtainWall"))
                    {
                        matchingEntities.Add(guidToIfcElementDict[item.GlobalId!] as IPersistEntity);
                    }
                }
            }
            return matchingEntities;
        }


        public void ColourEntitiesByPerformanceGroup()
        {
            //TODO: curtain walls are not coloured
            if (PerformanceGroupsColors is not null)
            {
                var colorDict = PerformanceGroupsColors.ToDictionary(
                    p => p.PerformanceGroupNumber,
                    p => p.PerformanceGroupVisualColor);

                var visibleItems = GetVisibleItems();

                var pgNumColors = visibleItems.OfType<InventoryItem>()
                                              .GroupBy(i => i!.PerformanceGroup)
                                              .ToDictionary(grp => grp.Key, grp => colorDict[grp.Key]);

                DrawingControl.ColorMesh(colorDict, EntitiesPerformanceGroupNumbers);
                ColouredByPerformanceGroupNumber = true;
            }            
        }

        #endregion

        private void UpdateCumulativeQuantities()
        {
            if (SelectedItems is not null && BuildingInventory is not null)
            {
                var selectedIfcElements = SelectedItems.OfType<IIfcElement>(); //Other entities like relationships can be selected through the Ifc properties control
                if (selectedIfcElements is not null && selectedIfcElements.Any())
                {
                    SelectedItemsNumber = selectedIfcElements.Count();
                    var items = selectedIfcElements.Select(i => EntitiesInventoryItems!.GetValueOrDefault(i, null))
                                                   .OfType<InventoryItem>();
                    double q = items.Select(i => i!.NormalizedQuantity).Sum();
                    SelectedItemsCumulativeQuantityX = items.Select(i => i!.NormalizedQuantityX).Sum();
                    SelectedItemsCumulativeQuantityY = items.Select(i => i!.NormalizedQuantityY).Sum();
                    SelectedItemsCumulativeQuantity = (SelectedItemsCumulativeQuantityX > 0 || SelectedItemsCumulativeQuantityY > 0) ? 0 : q;
                }                
            }
            else
            {
                SelectedItemsNumber = 0;
                SelectedItemsCumulativeQuantityX = 0.0;
                SelectedItemsCumulativeQuantityY = 0.0;
                SelectedItemsCumulativeQuantity = 0.0;
            }
        }

        public IEnumerable<IIfcElement>? GetClassifiedElementsBySelectedClassification()
        {
            var element = SelectedItem as IIfcElement;
            return SelectedClassification is not null
                    ? GetClassifiedElements(Model!, element!, SelectedClassification.Name.ToString())
                    : null;
        }

        public static IEnumerable<IIfcElement>? GetClassifiedElements(IfcStore model, IIfcElement element, string classificationTag)
        {
            string? elementCode = InventoryFunctions.ElementClassificationFacet(element, classificationTag);

            return elementCode != null
                    ? model.Instances.OfType<IIfcRelAssociatesClassification>()
                                     .Where(r => InventoryFunctions.AssociatesThisClassificationCode(r, classificationTag, elementCode))
                                     .SelectMany(r => r.RelatedObjects)
                                     .OfType<IIfcElement>()
                    : null;
        }

        public IEnumerable<IIfcElement>? GetElementsWithItemAnalysisStorey(IfcStore model, IIfcElement element)
        {
            if (EntitiesInventoryItems is not null && EntitiesInventoryItems.TryGetValue(element, out InventoryItem? item))
            {
                if (item is not null && item.Storey is int analysisStorey)
                {
                    var itemGUIDsWithSameAnalysisStorey = BuildingInventory!.BuildingComponents!
                                                                        .Where(i => i.Storey == analysisStorey)
                                                                        .Select(i => i.GlobalId)
                                                                        .ToList();

                    List<IIfcElement> correspondingElements = new();

                    foreach (var guid in itemGUIDsWithSameAnalysisStorey)
                    {
                        if (model.Instances.OfType<IIfcElement>().FirstOrDefault(e => e.GlobalId == guid) is IIfcElement elem)
                            correspondingElements.Add(elem);
                    }

                    return correspondingElements;
                }
            }
            return null;            
        }


        /// <summary>
        /// Return the elements whithin and element's IfcGroup. Only first group is considered.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IIfcElement>? GetElementsInElementSameGroup()
        {
            SelectedItem = DrawingControl.SelectedEntity;

            if (SelectedItem is IIfcElement ifcElement)
            {
                IIfcRelAssignsToGroup? assignsTosystem = ifcElement.HasAssignments.OfType<IIfcRelAssignsToGroup>()?.FirstOrDefault();
                return assignsTosystem?.RelatedObjects.OfType<IIfcElement>();
            }
            
            return null;
        }

        public IEnumerable<IIfcElement>? GetElementsFromSelectedGroup()
        {
            return SelectedGroup?.IfcGroupEntity?.IsGroupedBy?.FirstOrDefault()?.RelatedObjects.OfType<IIfcElement>();
        }

        public void SelectElementsFromSelectedGroup()
        {
            if (SelectedGroup != null)
            {
                var elementsFromGroup = GetElementsFromSelectedGroup();
                if (elementsFromGroup != null)
                {
                    SelectGeometry3DFromElements(elementsFromGroup);
                }                
            }
        }

        public void HideElementsFromSelectedGroup()
        {
            if (SelectedGroup != null)
            {
                var elementsFromGroup = GetElementsFromSelectedGroup();
                if (elementsFromGroup != null)
                {
                    HideEntities(elementsFromGroup);
                }
            }
        }

        

        public IEnumerable<IIfcElement> GetElementsOfSelectedIfcClass()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            ExpressType type = SelectedItem.ExpressType;
            return Model!.Instances.OfType<IIfcElement>()
                                  .Where(elem => elem.ExpressType == type);
        }

        public IEnumerable<IIfcElement>? GetElementsOfSelectedElementAnalysisStorey()
        {
            SelectedItem = DrawingControl.SelectedEntity;

            if (SelectedItem is IIfcElement element)
            {
                return GetElementsWithItemAnalysisStorey(Model!, element);
            }
            else
            {
                return null;
            }
        }

        public IEnumerable<IIfcElement>? GetCurtainWallFromPlate(IPersistEntity? entity)
        {
            if (entity is IIfcPlate plate)
            {
                return new List<IIfcElement> { ElementGeometry.GetIfcCurtainWallFromIfcPlate(plate) };
            }
            return null;
        }


        public IEnumerable<IIfcElement>? GetElementsWithSamePGNumber(IPersistEntity? entity)
        {
            //SelectedItem = DrawingControl.SelectedEntity;
            if (entity is not null)
            {
                var matchingItem = BuildingInventory!.BuildingComponents!.FirstOrDefault(item => item.GlobalId! == ((IIfcElement)entity)!.GlobalId);
                if (matchingItem is not null)
                {
                    int pg = matchingItem.PerformanceGroup;
                    var itemsWithSamePg = BuildingInventory.BuildingComponents!.Where(item => item.PerformanceGroup == pg);
                    List<IIfcElement> elementsWithSamePg = new();
                    foreach (var item in itemsWithSamePg)
                    {
                        if (item.ExpressType == "IfcCurtainWall")
                        {
                            var curtainWall = Model!.Instances.OfType<IIfcElement>().FirstOrDefault(e => e.GlobalId == item.GlobalId)! as IIfcCurtainWall;
                            var plates = ElementGeometry.GetIfcCurtainWallPlates(curtainWall);
                            foreach (var plate in plates)
                            {
                                elementsWithSamePg.Add(plate as IIfcElement);
                            }
                        }
                        else
                        {
                            elementsWithSamePg.Add(Model!.Instances.OfType<IIfcElement>().FirstOrDefault(e => e.GlobalId == item.GlobalId)!);
                        }
                    }
                    return elementsWithSamePg;
                }
                else
                {
                    if (SelectedItem is IIfcPlate plate)
                    {
                        var curtainWall = ElementGeometry.GetIfcCurtainWallFromIfcPlate(plate);
                        if (curtainWall is not null)
                        {
                            return GetElementsWithSamePGNumber(curtainWall as IPersistEntity);
                        }
                    }
                }
            }
            
            return null;
        }

        public IEnumerable<IIfcElement>? GetElementsOfSelectedIfcType()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            IIfcRelDefinesByType? definesByType = (SelectedItem as IIfcElement)?.IsTypedBy.OfType<IIfcRelDefinesByType>().FirstOrDefault();
            return definesByType?.RelatedObjects.OfType<IIfcElement>();
                                  
        }

        public IEnumerable<IIfcElement> GetUnclassifiedElements()
        {//TODO: this still is very slow!
            string classificationTag = SelectedClassification!.Name.ToString();
            var relations = Model!.Instances.OfType<IIfcRelAssociatesClassification>()
                                            .Where(r => ((r!.RelatingClassification as IIfcClassificationReference)!.ReferencedSource as IIfcClassification)!.Name == classificationTag);
            var classifiedElements = relations.SelectMany(r => r.RelatedObjects).ToHashSet();
            return Model.Instances.OfType<IIfcElement>().Where(e => !classifiedElements.Contains(e));
        }

        /// <summary>
        /// Return all the elements contained in storeys other than the selected element's storey.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IIfcElement> GetElementsInOtherStoreys()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            return HelperContainers.GetAllElementsInOtherStoreys(Model, SelectedItem as IIfcElement);
        }

        /// <summary>
        /// Return all the elements contained in storeys other than the selected IfcBuildingStorey.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IIfcElement> GetElementsInStoreysOtherThanSelected()
        {
            return HelperContainers.GetAllElementsInOtherStoreys(Model, SelectedStorey);
        }

        /// <summary>
        /// Return all the elements contained in the selected IfcBuildingStorey.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IIfcElement>? GetElementsInSelectedStorey()
        {
            if (SelectedStorey is not null)
            {
                var storeyDict = HelperContainers.GetEntitiesFromStoreysAndInnerSpaces(Model, new List<IIfcBuildingStorey> { SelectedStorey });
                if (storeyDict != null)
                {
                    return storeyDict.Keys.ToList();
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public void AssignStoreyNumberFromItemZcg()
        {
            AssignStoreyNumberFromItemZcg(BuildingInventory!.BuildingComponents!, AnalysisStoreys);
            UpdateObservableBuildingComponents();
        }

        public static void AssignStoreyNumberFromItemZcg(IEnumerable<InventoryItem> items, IEnumerable<AnalysisStorey> storeys)
        {
            foreach (InventoryItem item in items)
            {
                foreach (AnalysisStorey storey in storeys)
                {
                    if (storey.IsContainedInStorey(item.Zcoord))
                    {
                        item.Storey = storey.StoreyNumberUser;
                        break;
                    }
                }
            }
        }

        public static void AssignStoreyNumberFromItemZcg(IEnumerable<InventoryItem> items, IEnumerable<StoreyAlias> storeyAliases)
        {
            var analysisStoreys = StoreyAlias.GetStoreyElevationRange(storeyAliases).Select(e => e.Value).Distinct();

            AssignStoreyNumberFromItemZcg(items, analysisStoreys);
        }

        #endregion

        /// <summary>
        /// Return a list with the InventoryItem corresponding to entities that are visible on the DrawingControl.
        /// </summary>
        /// <returns></returns>
        public List<InventoryItem?> GetVisibleItems()
        {
            var isolatedEntities = new List<InventoryItem>();
            var unhiddenEntities = new List<InventoryItem>();
            var visibleBuildingComponents = new List<InventoryItem?>();            

            if (DrawingControl.IsolateInstances is List<IPersistEntity> isolated && isolated.Count > 0)
            {
                var drawingIsolated = DrawingControl.IsolateInstances.Select(i => i.EntityLabel).ToHashSet();
                isolatedEntities.AddRange(
                    BuildingInventory!.BuildingComponents!.Where(c => drawingIsolated.Contains(c.EntityLabel)));
            }

            if (DrawingControl.HiddenInstances is List<IPersistEntity> hidden && hidden.Count > 0)
            {
                var drawingHidden = DrawingControl.HiddenInstances.Select(i => i.EntityLabel).ToHashSet();
                unhiddenEntities.AddRange(
                    BuildingInventory!.BuildingComponents!.Where(c => !drawingHidden.Contains(c.EntityLabel)));
            }

            if (unhiddenEntities.Count > 0 && isolatedEntities.Count > 0)
            {
                visibleBuildingComponents.AddRange(
                    unhiddenEntities.Where(isolatedEntities.Contains)
                                    .Distinct());
            }
            else if (unhiddenEntities.Count == 0 && isolatedEntities.Count > 0)
            {
                visibleBuildingComponents.AddRange(isolatedEntities);
            }
            else
            {
                visibleBuildingComponents.AddRange(BuildingInventory!.BuildingComponents!);
            }

            return visibleBuildingComponents.Where(c => c  is not null && c.PerformanceGroup > 0).ToList();
        }

                

        public List<ModelVisual3D> GetPerformanceGroupTags3D(bool horizontalTags = false)
        {
            List<InventoryItem?> visibleBuildingComponents = GetVisibleItems();
            XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));

            return horizontalTags ? TextTag3D.Get3DTagsHorizontal(graphicalOffset, TagsColor, visibleBuildingComponents)
                                  : TextTag3D.Get3DTagsAligned(graphicalOffset, TagsColor, visibleBuildingComponents);
        }

        public void DisplayPerformanceGroupTags3D(bool horizontalTags = false)
        {
            ClearOverlays();

            if (GetPerformanceGroupTags3D(horizontalTags) is List<ModelVisual3D> tags)
            {
                foreach (var tag in tags)
                {
                    DrawingControl.Overlays.Children.Add(tag);
                }

                TagsShown = true;
            }
        }

        public void UpdateTagColorFromSelection()
        {
            if (SelectedTagColor is Color color)
            {
                byte a = color.A;
                byte r = color.R;
                byte g = color.G;
                byte b = color.B;
                TagsColor = new SolidColorBrush(Color.FromArgb(a, r, g, b));
            }
        }

        public void ClearOverlays()
        {
            DrawingControl.Overlays.Children.Clear();
            DrawingControl.Extras.Children.Clear();
            TagsShown = false;
        }

        public void HideStructuralAnalysisModel()
        {            
            DrawingControl.Extras.Children.Clear();
            StructuralModelShown = false;
        }

        #endregion




        #region Experimenting
        public void CreateMasterInventory()
        {
            MasterInventory = new MasterInventory();
            AddStructuralAnalysisModelToMaster();
        }

        public async Task CreateMasterInventoryFromInventories(int version = 1, string defaultClassificationName = "FEMAP58")
        {
            List<string>? inventoryDbFileNames = LoadFileNames("db3", "(.db3)|*.db3");

            if (inventoryDbFileNames != null)
            {
                List<Inventory> inventories = new();

                foreach (string inventoryDbFile in  inventoryDbFileNames)
                {
                    Inventory? inventory = await GetInventoryFromStorage(inventoryDbFile, ExcludedIfcTypes, DoAllFromGeom, version, defaultClassificationName);
                    if (inventory != null)
                    {
                        inventories.Add(inventory);
                    }
                }
                
                MasterInventory = MasterInventory.CreateFromInventories(inventories.OrderBy(i => i.Id));
                AddStructuralAnalysisModelToMaster();
                ReplaceObservableMasterInventoryInventories();
            }            
        }

        public void AddCurrentInventoryToMaster()
        {
            if (MasterInventory is not null && BuildingInventory is not null)
            {
                MasterInventory.AddInventory(BuildingInventory);                
            }
            ReplaceObservableMasterInventoryInventories();
        }

        public void SubstituteConsolidateMasterComponents()
        {
            if (MasterInventory is not null && BuildingInventory is not null)
            {
                MasterInventory.ConsolidateInventories();
                BuildingInventory = MasterInventory.ConsolidatedInventory;
            }
        }

        public void ReplaceObservableMasterInventoryInventories()
        {
            if (MasterInventory is not null)
            {
                MasterInventoryInventories.Clear();

                foreach (var inventory in MasterInventory.Inventories)
                {
                    MasterInventoryInventories.Add(inventory);
                }
            }
        }

        public void AddStructuralAnalysisModelToMaster()
        {
            if (MasterInventory is not null && StructuralAnalysisModel is not null)
            {
                MasterInventory.AddStructuralAnalysisModel(StructuralAnalysisModel);
            }
        }


        public void AddCuttingPlane()
        {
            DrawingControl.SetCutPlane(0, 0, VerticalCuttingHeight, 0, 0, -1);
            //DrawingControl.SetCutPlane(1, 1, 1, -1, 0, 0);
        }
            

        //Testing chain
        public async void TestingChain()
        {
            FilePath = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Revit\2011-09-14-Clinic-RVT\R2023\Clinic_A_Rev1.ifc";
            await GetModelOverviewAsync();
            await GetModelInventoryAsync("FEMAP58");
            var storeyAliases = new List<StoreyAlias>
            {
                new StoreyAlias("", "TOF Footing", 0, 0),
                new StoreyAlias("", "First Floor", 0, 0),
                new StoreyAlias("", "Second Floor", 1, 0),
                new StoreyAlias("", "Roof - Main", 1, 0)
            };
            AddBuildingStoreysAlias(storeyAliases);
            AddStructuralAnalysisModel();
            LoadStructuralAnalysisResults();
            UpdateGroupedComponents();
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
            ComputeDistanceFromNodes();
            CreatePerformanceGroups();
            CreateEdpArrays();

            //string resultFile = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Pact_BIMinventory_1\XdocumentText_2023-06-05_15-01-02_results_2023-06-06T13.13.22.xml";
            //foreach (var res in PactResultSet.ReadResultsFromXmlFile(resultFile))
            //{
            //    PactResults.Add(res);
            //}

        }


        public void LoadStructuralAnalysisResults()
        {
            StructuralAnalysisResults = new StructuralAnalysisResults(NodeOutputFile, DriftOutputFile);

            List<int> nodesWithDrift = StructuralAnalysisResults.DriftsOutput.Select(dr => dr.TopNodeId).Distinct().ToList();
            List<int> nodesWithResp = StructuralAnalysisResults.NodesOutput.Select(d => d.NodeId).Distinct().ToList();

            foreach (int nodeId in nodesWithDrift)
            {
                if (StructuralAnalysisModel?.GetNodeById(nodeId) is Node node)
                {
                    node.HasDrift = true;
                }                
            }
            foreach (int nodeId in nodesWithResp)
            {
                if (StructuralAnalysisModel?.GetNodeById(nodeId) is Node node)
                {
                    node.HasResponse = true;
                }
            }
        }

        public void CreatePerformanceGroups()
        {
            PerformanceGroups.Clear();            
            var pgs = PactInputGen.InventoryItemToPactPG(GroupedBuildingComponents, PopultationName);            
            foreach ( var pg in pgs )
            {
                PerformanceGroups.Add(pg);
            }
            UpdatePGInventoryItemDict();

        }

        private void UpdatePGInventoryItemDict()
        {
            if (BuildingInventory is not null && BuildingInventory.BuildingComponents is not null)
            {
                PeformanceGroupToInventoryItemDict = BuildingInventory.BuildingComponents.GroupBy(e => e.PerformanceGroup)
                                                                            .ToDictionary(grp => grp.Key,
                                                                                          grp => grp.ToList());
            }            
        }

        public void CreateEdpArrays() //TODO: transfer the logic to when structural analysis results are loaded.
        {
            EdpArrays.Clear();

            if (StructuralAnalysisResults is not null)
            {
                List<string> structuralAnalysisNames = StructuralAnalysisResults.NodesOutput
                    .Select(no => no.AnalysisSeriesName)
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();

                StructuralAnalysisToPactSeriesName.Clear();

                List<string> pactAnalysis = new();
                var settings = new XmlReaderSettings
                {
                    ConformanceLevel = ConformanceLevel.Fragment,
                    IgnoreWhitespace = true
                };
                using (XmlReader reader = XmlReader.Create(PactBaseInputFile, settings))
                {
                    while (reader.ReadToFollowing("AnalysisName"))
                    {
                        string analysisName = reader.ReadElementContentAsString();
                        pactAnalysis.Add(analysisName);
                    }
                }

                for (int i = 0; i < pactAnalysis.Count; i++)
                {
                    StructuralAnalysisToPactSeriesName.Add(new AnalysisSeriesNameMap(structuralAnalysisNames[i], pactAnalysis[i]));
                }

                var analysisNameAlias = StructuralAnalysisToPactSeriesName.ToDictionary(e => e.StructuralAnalysisName, e => e.PactSeriesName);

                foreach (var analysis in analysisNameAlias)
                {
                    var edpArrays = PactInputGen.StructuralAnalysisResultsToEdpArrays(PerformanceGroups.Where(pg => pg.EdpGroupName != "None"), StructuralAnalysisResults, analysis.Key, analysisNameAlias).OrderBy(e => e.EdpTypeName);

                    foreach (var edpArr in edpArrays)
                    {
                        EdpArrays.Add(edpArr);
                    }
                }
            }            
        }


        public void ShowProjectOrigin()
        {
            double arrowLength = 1.5;
            double arrowHeadLength = 4; //Don't know what these units are, but 4 looks OK
            Point3D point = new(0, 0, 0);
            Point3D pointX = new(arrowLength, 0, 0);
            Point3D pointY = new(0, arrowLength, 0);
            Point3D pointZ = new(0, 0, arrowLength);

            MeshBuilder meshBuilder = new();
            meshBuilder.AddBox(point, 0.15, 0.15, 0.15);
            meshBuilder.AddArrow(point, pointX, 0.1, arrowHeadLength);
            meshBuilder.AddArrow(point, pointY, 0.1, arrowHeadLength);
            meshBuilder.AddArrow(point, pointZ, 0.1, arrowHeadLength);


            ModelVisual3D mvisual = new();
            MeshGeometry3D meshGeometry = meshBuilder.ToMesh();

            DiffuseMaterial material = new()
            {
                Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0))
            };

            var graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            Transform3D transform = new TranslateTransform3D(-graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z);

            GeometryModel3D geom = new()
            {
                Material = material,
                Transform = transform,
                Geometry = meshGeometry
            };

            mvisual.Content = geom;
            DrawingControl.OpaquesVisual3D.Children.Add(mvisual);
        }

        public void ShowProjectBounds() // does not work right
        {
            XbimRect3D bounds = DrawingControl.ModelPositions.ViewSpaceBounds;
            Point3D point = new(0.5*(bounds.Min.X + bounds.Max.X), 0.5 * (bounds.Min.Y + bounds.Max.Y), 0.5 * (bounds.Min.Z + bounds.Max.Z));
            XbimPoint3D bounds2 = DrawingControl.ModelPositions.GetPoint(new XbimPoint3D(0, 0, 0));
            Point3D point2 = new(bounds2.X, bounds2.Y, bounds2.Z);
            MeshBuilder meshBuilder = new();
            meshBuilder.AddBox(point2, bounds.SizeX, bounds.SizeY, bounds.SizeZ);

            ModelVisual3D mvisual = new();
            MeshGeometry3D meshGeometry = meshBuilder.ToMesh();

            DiffuseMaterial material = new()
            {
                Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0))
            };

            var graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            Transform3D transform = new TranslateTransform3D(-graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z);
            //Transform3D transform = new TranslateTransform3D(0, 0, 0);

            GeometryModel3D geom = new()
            {
                Material = material,
                Transform = transform,
                Geometry = meshGeometry
            };

            mvisual.Content = geom;
            DrawingControl.OpaquesVisual3D.Children.Add(mvisual);
        }


        public void DisplayStructuralAnalysisNodeTags()
        {
            if (StructuralAnalysisModel is not null)
            {
                IEnumerable<TextOverlay> nodeNumberOverlay = StructuralAnalysisModelVisual.GetStructuralAnalysisNodeTags(StructuralAnalysisModel);

                foreach (var text in nodeNumberOverlay)
                {
                    DrawingControl.AddTextOverlay(text);
                }
                TagsShown = true;
            }
        }

        public void AddStructuralAnalysisModel()
        {
            XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            var x = StructuralAnalysisModelVisual.GetStructuralAnalysisVisual(StructuralAnalysisNodesFile, StructuralAnalysisElementsFile, graphicalOffset, ModelOffsetX, ModelOffsetY, ModelOffsetZ);
            StructuralAnalysisModel = x.StructuralAnalysisModel;
            DrawingControl.Extras.Children.Add(x.NodesVisual);
            DrawingControl.Extras.Children.Add(x.LinesVisual);
            StructuralModelShown = true;
        }
                

        public void ComputeDistanceFromNodes()
        {
            //TODO: check my calculations agains what's obtained from unions of bounding boxes.


            if (BuildingInventory is not null && StructuralAnalysisResults is not null)
            {
                if (BuildingInventory.BuildingComponents is not null)
                {
                    BuildingInventory.BuildingComponents = new List<InventoryItem>(
                        Utils.AddClosestNodeNumber(BuildingInventory.BuildingComponents!, StructuralAnalysisModel!, StructuralAnalysisResults));
                }
                
                if (BuildingInventory.GroupedBuildingComponents is not null)
                {
                    BuildingInventory.GroupedBuildingComponents = new List<InventoryItem>(
                        Utils.AddClosestNodeNumber(BuildingInventory.GroupedBuildingComponents!, StructuralAnalysisModel!, StructuralAnalysisResults));
                }
                
                UpdateObservableBuildingComponents();
            }            
        }

        public static void ModifyFragilities()
        {
            AdaptFragilityLibrary.Main();
        }
        #endregion
    }
}
