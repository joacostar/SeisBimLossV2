using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using System.Xml;
using CsvHelper;
using HelixToolkit.Wpf;
using IfcMethodsLibrary;
using InventoryCreator.PerformanceModel;
using InventoryCreator.PerformanceModel.Functions;
using InventoryCreator.PerformanceModel.InventoryClasses;
using InventoryCreator.PerformanceModel.SeismicLoss;
using InventoryCreator.PerformanceModel.StructuralAnalysis;
using InventoryCreator.Storage;
using InventoryCreator.View;
using InventoryCreator.ViewModel.Commands;
using Microsoft.Win32;
using NPOI.HPSF;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using PactHelper.Classes;
using Xbim.Common;
using Xbim.Common.Configuration;
using Xbim.Common.Geometry;
using Xbim.Common.Metadata;
using Xbim.Ifc;
using Xbim.Ifc4.ExternalReferenceResource;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.Kernel;
using Xbim.Ifc4.MeasureResource;
using Xbim.Ifc4.PropertyResource;
using Xbim.ModelGeometry.Scene;
using Xbim.Presentation;
using Xbim.Presentation.LayerStyling;
using Xbim.Presentation.Overlay;
using Selection = InventoryCreator.PerformanceModel.Functions.Selection;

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

        private const double _xbimMemoryModelThreshold = -1; //Use MemoryModel always, otherwise inventory creation takes too long

        public XbimEditorCredentials? XbimEditorCredentials { get; set; } = null;

        private string _nodeOutputFile = @"C:\Users\Joaquin\Dropbox\Research_Journal\Doctoral_Dissertation_WriteUp\Article_3\sframe\node_output_df.csv";
        public string NodeOutputFile
        {
            get { return _nodeOutputFile; }
            set
            {
                _nodeOutputFile = value;
                OnPropertyChanged();
            }
        }

        private string _driftOutputFile = @"C:\Users\Joaquin\Dropbox\Research_Journal\Doctoral_Dissertation_WriteUp\Article_3\sframe\drift_output_df.csv";
        public string DriftOutputFile
        {
            get { return _driftOutputFile; }
            set
            {
                _driftOutputFile = value;
                OnPropertyChanged();
            }
        }


        private string _pactBaseInputFile = @"C:\Users\Joaquin\Dropbox\Research_Journal\Doctoral_Dissertation_WriteUp\Article_3\sframe\BaseInput.xml";
        public string PactBaseInputFile
        {
            get { return _pactBaseInputFile; }
            set
            {
                _pactBaseInputFile = value;
                OnPropertyChanged();
            }
        }


        private string _structuralAnalysisNodesFile = @"C:\Users\Joaquin\Dropbox\Research_Journal\Doctoral_Dissertation_WriteUp\Article_3\sframe\Nodes.csv";
        public string StructuralAnalysisNodesFile
        {
            get { return _structuralAnalysisNodesFile; }
            set
            {
                _structuralAnalysisNodesFile = value;
                OnPropertyChanged();
            }
        }

        private string _structuralAnalysisElementsFile = @"C:\Users\Joaquin\Dropbox\Research_Journal\Doctoral_Dissertation_WriteUp\Article_3\sframe\Elements.csv";
        public string StructuralAnalysisElementsFile
        {
            get { return _structuralAnalysisElementsFile; }
            set
            {
                _structuralAnalysisElementsFile = value;
                OnPropertyChanged();
            }
        }

        private double _modelOffsetX = -42.5;
        public double ModelOffsetX
        {
            get { return _modelOffsetX; }
            set
            {
                _modelOffsetX = value;
                OnPropertyChanged();
            }
        }

        private double _modelOffsetY = -12;
        public double ModelOffsetY
        {
            get { return _modelOffsetY; }
            set
            {
                _modelOffsetY = value;
                OnPropertyChanged();
            }
        }

        private double _modelOffsetZ = 0.0;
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

        public ObservableCollection<string> ListOfModels { get; set; } = [];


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
            => new(Enum.GetNames(typeof(InventoryGroupCriteria)));


        public static ObservableCollection<ObjectColorCriteria> ColorByOptions
            => new(Enum.GetValues(typeof(ObjectColorCriteria)).Cast<ObjectColorCriteria>());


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



        private ObjectColorCriteria _colorObjectsBy = ObjectColorCriteria.ByDamageState;
        public ObjectColorCriteria ColorObjectsBy
        {
            get { return _colorObjectsBy; }
            set
            {
                _colorObjectsBy = value;
                OnPropertyChanged();
                IsPactLossInPercentage = value switch
                {
                    ObjectColorCriteria.ByRepairCostContribution => true,
                    ObjectColorCriteria.ByEalContribution => true,
                    _ => false
                };
            }
        }



        private InventoryGroupCriteria _selectedInventoryGroupingCriterion;
        public string SelectedInventoryGroupingCriterion
        {
            get
            {
                return Enum.GetName(typeof(InventoryGroupCriteria), _selectedInventoryGroupingCriterion)!;
            }
            set
            {
                _selectedInventoryGroupingCriterion = (InventoryGroupCriteria)Enum.Parse(typeof(InventoryGroupCriteria), value);
                if (BuildingComponents.Count > 0)
                {
                    CreateGroupedInventory();
                }
            }
        }

        public bool DoAllFromGeom { get; set; } = true;

        private string _propertyValuePair = "BuildingId,1";
        public string PropertyValuePair
        {
            get { return _propertyValuePair; }
            set
            {
                _propertyValuePair = value;
                OnPropertyChanged();
            }
        }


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
                ModelOverview = (_model is not null)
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

        private IIfcMaterial? _selectedMaterial;
        public IIfcMaterial? SelectedMaterial
        {
            get { return _selectedMaterial; }
            set
            {
                _selectedMaterial = value;
                OnPropertyChanged();
            }
        }


        //private List<IfcElementTypeOverview> _selectedIfcElementTypes;
        //public List<IfcElementTypeOverview> SelectedIfcElementTypes
        //{
        //    get { return _selectedIfcElementTypes; }
        //    set
        //    {
        //        _selectedIfcElementTypes = value;
        //        OnPropertyChanged();
        //    }
        //}
        public ObservableCollection<IfcElementTypeOverview> SelectedIfcElementTypes { get; set; } = [];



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
                if (_selectedAnalysisRun is not null)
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
                RealizationRepairCostAdjusted = _timeRegionalCostFactor * RealizationRepairCost;
            }
        }


        private LossMetric _medianRepairCost;
        public LossMetric MedianRepairCost
        {
            get { return _medianRepairCost; }
            set
            {
                _medianRepairCost = value;
                OnPropertyChanged();
            }
        }

        private LossMetric _normalizedMedianRepairCost;
        public LossMetric NormalizedMedianRepairCost
        {
            get { return _normalizedMedianRepairCost; }
            set
            {
                _normalizedMedianRepairCost = value;
                OnPropertyChanged();
            }
        }



        private LossMetric _meanRepairCost;
        public LossMetric MeanRepairCost
        {
            get { return _meanRepairCost; }
            set
            {
                _meanRepairCost = value;
                OnPropertyChanged();
            }
        }

        private LossMetric _normalizedMeanRepairCost;
        public LossMetric NormalizedMeanRepairCost
        {
            get { return _normalizedMeanRepairCost; }
            set
            {
                _normalizedMeanRepairCost = value;
                OnPropertyChanged();
            }
        }

        private LossMetric _realizationRepairCost;
        public LossMetric RealizationRepairCost
        {
            get { return _realizationRepairCost; }
            set
            {
                _realizationRepairCost = value;
                OnPropertyChanged();
            }
        }

        private LossMetric _realizationRepairCostAdjusted;
        public LossMetric RealizationRepairCostAdjusted
        {
            get { return _realizationRepairCostAdjusted; }
            set
            {
                _realizationRepairCostAdjusted = value;
                OnPropertyChanged();
            }
        }

        private LossMetric _realizationRepairCostIncludingCollapseOrResDrift;
        public LossMetric RealizationRepairCostIncludingCollapseOrResDrift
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
        public ObservableCollection<ResultCategory<double>> ColoringCategories { get; set; } = [];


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


        private LossMetric _repairCostNormalizationConstant;
        public LossMetric RepairCostNormalizationConstant
        {
            get { return _repairCostNormalizationConstant; }
            set
            {
                _repairCostNormalizationConstant = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<AnalysisRunResult> AnalysisSeries { get; set; } = [];

        private Dictionary<AnalysisRunResult, Dictionary<int, IPerformanceGroupResult[]>> PactPerformanceGroupsResults { get; set; } = new();

        private Dictionary<int, IPerformanceGroupResult[]> PactSelectedAnalysisRunAllRealizationsResults { get; set; } = new();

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


        public Dictionary<AnalysisRunResult, AnnualFrequencyInterval> MafeIntervals { get; set; } = [];

        //public LossRangeCdf SelectedAnalysisLossCdfs { get; set; }

        private LossRangeCdf? _selectedAnalysisLossCdfs;
        public LossRangeCdf? SelectedAnalysisLossCdfs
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

        private Dictionary<string, IIfcElement> _globalIdIfcElements = [];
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


        public PlotModel? LossCdfPlotModel { get; private set; }

        public PlotModel? LossMafePlotModel { get; private set; }


        private LossMetric _expectedAnnualLoss;
        public LossMetric ExpectedAnnualLoss
        {
            get { return _expectedAnnualLoss; }
            set
            {
                _expectedAnnualLoss = value;
                OnPropertyChanged();
            }
        }

        private LossMetric _expectedAnnualLossInCurrency;
        public LossMetric ExpectedAnnualLossInCurrency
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

        private bool _isPactLossInPercentage = false;
        public bool IsPactLossInPercentage
        {
            get { return _isPactLossInPercentage; }
            set
            {
                _isPactLossInPercentage = value;
                OnPropertyChanged();
            }
        }



        #endregion

        #region COMMANDS


        public ICommand SelectClassificationCommand
            => new RelayCommandLocal(async obj => await GetModelInventoryAsync(),
                                      obj => obj is IIfcClassification);

        public ICommand RunInventoryCommand
            => new RelayCommandLocal(obj => GetModelInventory(),
                                      obj => SelectedClassification is IIfcClassification);

        public ICommand GetInventoryFromListOfModelsCommand
            => new RelayCommandLocal(async obj => await GetInventoryFromListOfModelsAsync(),
                                           obj => true);

        public ICommand SelectGroupCommand
            => new RelayCommandLocal(obj => SelectElementsFromSelectedGroup(),
                                obj => obj is IfcGroupOverview);

        public ICommand AddSelectGroupCommand
            => new RelayCommandLocal(obj => AddSelectElementsFromSelectedGroup(),
                                obj => obj is IfcGroupOverview);

        public ICommand SelectTypesCommand
            => new RelayCommandLocal(obj => SelectElementsFromSelectedTypes(),
                                     obj => true);

        public ICommand SelectElementsInAnyGroupCommand
            => new RelayCommandLocal(obj => SelectElementsInAnyGroup(), obj => true);

        public ICommand SelectElementsNotInAnyGroupCommand
            => new RelayCommandLocal(obj => SelectElementsNotInAnyGroup(), obj => true);

        public ICommand SelectElementsMadeOfSelectedMaterialCommand
            => new RelayCommandLocal(obj => SelectElementsMadeOfSelectedMaterial(), obj => SelectedMaterial is not null);

        public ICommand SelectVisibleEntitiesCommand
            => new RelayCommandLocal(obj => SelectVisibleEntities(), obj => true);

        public ICommand IsolateElementsInAnyGroupCommand
            => new RelayCommandLocal(obj => IsolateElementsNotInAnyGroup(), obj => true);

        public ICommand HideGroupCommand
            => new RelayCommandLocal(obj => HideElementsFromSelectedGroup(),
                                obj => obj is IfcGroupOverview);
        public ICommand HideElementsInSelectedStoreyCommand
            => new RelayCommandLocal(obj => HideEntities(GetElementsInSelectedStorey()),
                                obj => SelectedStorey is IIfcBuildingStorey);
        public ICommand HideByIfcClassCommand
            => new RelayCommandLocal(obj => HideEntities(GetElementsOfSelectedIfcClass()),
                                obj => true);
        public ICommand HideByIfcTypeCommand
            => new RelayCommandLocal(obj => HideEntities(GetElementsOfSelectedIfcType()),
                                obj => true);



        public ICommand IsolateByClassificationCodeCommand
            => new RelayCommandLocal(obj => IsolateEntities(GetClassifiedElementsBySelectedClassification()),
                                obj => obj is IIfcClassification);
        public ICommand IsolateByIfcClassCommand
            => new RelayCommandLocal(obj => IsolateEntities(GetElementsOfSelectedIfcClass()),
                                obj => true);
        public ICommand IsolateByIfcTypeCommand
            => new RelayCommandLocal(obj => IsolateEntities(GetElementsOfSelectedIfcType()),
                                obj => true);
        public ICommand IsolateByIfcGroupOfElementCommand
            => new RelayCommandLocal(obj => IsolateEntities(GetElementsInElementSameGroup()),
                                obj => true);
        public ICommand IsolateGroupCommand
            => new RelayCommandLocal(obj => IsolateElementsFromSelectedGroup(),
                                obj => obj is IfcGroupOverview);
        public ICommand IsolateByStoreyCommand
            => new RelayCommandLocal(obj => HideEntities(GetElementsInOtherStoreys()),
                                obj => true);
        public ICommand IsolateByAnalysisStoreyCommand
            => new RelayCommandLocal(obj => IsolateEntities(GetElementsOfSelectedElementAnalysisStorey()),
                                obj => true);
        public ICommand IsolateElementsInSelectedStoreyCommand
            => new RelayCommandLocal(obj => IsolateEntities(GetElementsInSelectedStorey()),
                                obj => obj is IIfcBuildingStorey);
        public ICommand IsolateUnclassifiedElementsCommand
            => new RelayCommandLocal(obj => IsolateEntities(GetUnclassifiedElements()),
                                obj => obj is IIfcClassification);



        public ICommand GroupInventoryByStoreyAndClassificationCommand
            => new RelayCommandLocal(obj => CreateGroupedInventory(false),
                                buildingComponents => buildingComponents is not null);

        public ICommand ComputeGroupedInventoryCommand
            => new RelayCommandLocal(obj => CreateGroupedInventory(),
                                buildingComponents => buildingComponents is not null);

        public ICommand GroupInventoryByPerformanceGroupCommand
            => new RelayCommandLocal(obj => CreateGroupedInventory(true),
                                buildingComponents => buildingComponents is not null);

        public ICommand SelectByIfcEntityCommand
            => new RelayCommandLocal(obj => SelectGeometry3DFromElements(GetElementsOfSelectedIfcClass()),
                                obj => obj is IIfcElement);

        public ICommand SelectByIfcTypeCommand
            => new RelayCommandLocal(obj => SelectGeometry3DFromElements(GetElementsOfSelectedIfcType()),
                                obj => obj is IIfcElement);

        public ICommand SelectPipesByDiameterCommand
            => new RelayCommandLocal(obj => SelectGeometry3DFromElements(Selection.SelectPipesWithDiameterLarger(Model, 0.0635)),
                                     obj => true);

        public ICommand SelectByPropertyValueCommand
            => new RelayCommandLocal(obj => SelectGeometry3DFromElements(Selection.SelectByPropertyValue(Model, PropertyValuePair)), obj => PropertyValuePair is not null);

        public ICommand SelectByPerformanceGroupCommand
            => new RelayCommandLocal(obj => SelectGeometry3DFromElements(GetElementsWithSamePGNumber(DrawingControl.SelectedEntity)),
                                obj => true);

        public ICommand SelectCurtainWallCommand
            => new RelayCommandLocal(obj => SelectGeometry3DFromElements(DrawingControl.SelectedEntity.GetCurtainWallFromPlate()),
                                obj => true);

        public ICommand SelectElementsInSelectedStoreyCommand
            => new RelayCommandLocal(obj => SelectGeometry3DFromElements(GetElementsInSelectedStorey()),
                                obj => true);
        

        

        public ICommand AddStructuralAnalysisModelCommand
            => new RelayCommandLocal(obj => AddStructuralAnalysisModel(),
                                obj => obj is IfcStore);

        public ICommand DisplayStructuralAnalysisNodeTagsCommand
            => new RelayCommandLocal(obj => DisplayStructuralAnalysisNodeTags(),
                                obj => obj is StructuralAnalysisModel);

        public ICommand HideStructuralAnalysisCommand
            => new RelayCommandLocal(obj => HideStructuralAnalysisModel(),
                                obj => obj is true);

        public ICommand DisplayPerformanceGroupTags3DCommand
            => new RelayCommandLocal(obj => DisplayPerformanceGroupTags3D(),
                                obj => BuildingComponents is not null);

        public ICommand DisplayPerformanceGroupTags3DHorizontalCommand
            => new RelayCommandLocal(obj => DisplayPerformanceGroupTags3D(true),
                                obj => BuildingComponents is not null);

        public ICommand ClearOverlaysCommand
            => new RelayCommandLocal(obj => ClearOverlays(),
                                obj => obj is true);

        public ICommand AddCuttingPlaneCommand
            => new RelayCommandLocal(obj => AddCuttingPlane(),
                                obj => obj is not null);

        public ICommand ComputeDistanceFromAnalysisNodesCommand
            => new RelayCommandLocal(obj => ComputeDistanceFromNodes(),
                                obj => obj is StructuralAnalysisResults);

        public ICommand AssignCommonBuildingIdValueCommand
            => new RelayCommandLocal(obj => AssignCommonBuildingIdProperty(),
                                     obj => true);
        public ICommand UnifyBuildingIdPropertyUsageCommand
            => new RelayCommandLocal(obj => UnifyPropertyUsage("BuildingId"),
                                     obj => true);
        public ICommand AssignCommonPGNumberCommand
            => new RelayCommandLocal(obj => AssignCommonPGNumber(),
                                obj => obj is IEnumerable<InventoryItem>);

        public ICommand AssignPerformanceGroupFromPerformanceZoneCommand
            => new RelayCommandLocal(obj => AssignPerformanceGroupsFromPerformanceZones(),
                                obj => true);

        public ICommand WritePerformanceGroupsToFileCommand
            => new RelayCommandLocal(obj => PactInputGen.WritePerformanceGroupsToPactFile(PerformanceGroups, PactBaseInputFile),
                                obj => obj is not null && PerformanceGroups.Count > 0);

        public ICommand WriteEdpArraysToFileCommand
            => new RelayCommandLocal(obj => PactInputGen.WriteEdpArraysToPactFile(EdpArrays, PactBaseInputFile),
                                obj => obj is not null && EdpArrays.Count > 0);

        public ICommand WriteToPactInputFileCommand
            => new RelayCommandLocal(obj => PactInputGen.WriteToPactFile(PerformanceGroups.Where(pg => pg.EdpGroupName != "None"), EdpArrays, PactBaseInputFile),
                                obj => obj is not null && EdpArrays.Count > 0);

        
        public ICommand LoadModelCommand
            => new RelayCommandLocal(obj => LoadModel(), obj => true);
        public ICommand LoadPactInputXmlCommand
            => new RelayCommandLocal(obj => LoadFileInput(InputFileType.PactBaseXml), obj => true);
        public ICommand LoadStructuralAnalysisNodesCommand
            => new RelayCommandLocal(obj => LoadFileInput(InputFileType.StructuralAnalysisNodes), obj => true);
        public ICommand LoadStructuralAnalysisElementsCommand
            => new RelayCommandLocal(obj => LoadFileInput(InputFileType.StructuralAnalysisElements), obj => true);
        public ICommand LoadStructuralAnalysisResultsNodesCommand
            => new RelayCommandLocal(obj => LoadFileInput(InputFileType.StructuralAnalysisResultsNodes), obj => true);
        public ICommand LoadStructuralAnalysisResultsDriftsCommand
            => new RelayCommandLocal(obj => LoadFileInput(InputFileType.StructuralAnalysisResultsDrifts), obj => true);

        public InventoryGridSelectionToVMSelectionCommand DataGridSelectionToVMCommand => new(this);
        public SaveInventoryToCsvCommand SaveInventoryToCsvCommand => new(this);
        
        public ICommand LoadStructuralAnalysisResultsCommand
            => new RelayCommandLocal(obj => LoadStructuralAnalysisResults(), obj => obj is StructuralAnalysisModel);

        public ICommand CreatePerformanceGroupsCommand
            => new RelayCommandLocal(obj => CreatePerformanceGroups(), obj => GroupedBuildingComponents.Count > 0);

        public ICommand CreateEDPArraysCommand
            => new RelayCommandLocal(obj => CreateEdpArrays(), obj => GroupedBuildingComponents.Count > 0);

        public ICommand ModifyFragilitiesCommand
            => new RelayCommandLocal(obj => ModifyFragilities(), obj => true);

        public ICommand ComputeAnalysisMeanPgResultsCommand
            => new RelayCommandLocal(obj => ComputeAnalysisMeanPgResults(), obj => obj is not null);

        public ICommand ComputeTimeBasedPgResultsCommand
            => new RelayCommandLocal(obj => ComputeTimeBasedPgResults(), obj => obj is not null);

        public ICommand GroupPgResultObjectsCommand
            => new RelayCommandLocal(obj => GroupPgResultObjects(), obj => !ResultsAreAggregated);

        
        public ICommand GetPactXmlResultsMatrixCommand
            => new RelayCommandLocal(async obj => await LoadPactXmlResultsMatrixAsync(new Progress<int>(e => PactResultProgress = e), PactFileType.BimAnalysis),
                                obj => true);
        public ICommand GetPactXmlResultsMatrixStandardCommand
            => new RelayCommandLocal(async obj => await LoadPactXmlResultsMatrixAsync(new Progress<int>(e => PactResultProgress = e), PactFileType.Standard),
                                obj => true);

        public ICommand ColourEntitiesCommand
            => new RelayCommandLocal(obj => ColourEntitiesByState(), obj => true);

        public ICommand ColourEntitiesByCommand
            => new RelayCommandLocal(obj => ColourEntitiesBy(), obj => true);

        public ICommand ReColourByCommand
            => new RelayCommandLocal(obj => ReColour(), obj => true);

        public ICommand ReColourReDoCategoriesCommand
            => new RelayCommandLocal(obj => ReColour(true), obj => true);

        public ICommand ColourEntitiesByPerformanceGroupCommand
            => new RelayCommandLocal(obj => ColourEntitiesByPerformanceGroup(), obj => true);

        public ICommand LaunchTestingChainCommand
            => new RelayCommandLocal(obj => TestingChain(), obj => true);

        public ICommand CreateNewInventoryCommand
            => new RelayCommandLocal(obj => CreateNewInventory(), obj => true);

        public ICommand LoadSavedInventoryCommand
            => new RelayCommandLocal(obj => LoadInventoryFromStorage(), obj => true);
        public ICommand LoadModelsCommand
            => new RelayCommandLocal(obj => LoadModels(), obj => true);
        public ICommand LoadSavedInventory2Command
            => new RelayCommandLocal(obj => LoadInventoryFromStorage(InventoryStorageVersion.VersionTwo), obj => true);

        public ICommand LoadThisSavedInventoryCommand
            => new RelayCommandLocal(async obj => await LoadInventoryFromStorage(SelectedMasterInventoryInventory!.StorageDbFile!), obj => SelectedMasterInventoryInventory is not null);

        public ICommand LoadThisSavedInventory2Command
            => new RelayCommandLocal(async obj => await LoadInventoryFromStorage(SelectedMasterInventoryInventory!.StorageDbFile!, InventoryStorageVersion.VersionTwo), obj => SelectedMasterInventoryInventory is not null);

        public ICommand RenamePerformanceGroupsCommand
            => new RelayCommandLocal(obj => RenamePerformanceGroups(), obj => true);

        public ICommand ClearAllPerformanceGroupsAndAssignDefaultCommand
            => new RelayCommandLocal(obj => ClearAllPerformanceGroupsAndAssignDefault(), obj => BuildingComponents is not null);

        public ICommand SaveInventoryChangesCommand
            => new RelayCommandLocal(obj => SaveInventoryChanges(), obj => obj is IEnumerable<InventoryItem>);

        public ICommand SaveInventory2ChangesCommand
            => new RelayCommandLocal(obj => SaveInventoryChanges(2), obj => obj is IEnumerable<InventoryItem>);

        public ICommand SaveThisInventoryChangesCommand
            => new RelayCommandLocal(obj => SaveInventoryChanges(SelectedMasterInventoryInventory!), obj => SelectedMasterInventoryInventory is not null);

        public ICommand SaveThisInventory2ChangesCommand
            => new RelayCommandLocal(obj => SaveInventoryChanges(SelectedMasterInventoryInventory!, 2), obj => SelectedMasterInventoryInventory is not null);

        public ICommand SaveInventoryAsCommand
            => new RelayCommandLocal(obj => SaveInventoryAs(), obj => obj is IEnumerable<InventoryItem>);

        public ICommand SaveInventory2AsCommand
            => new RelayCommandLocal(obj => SaveInventoryAs(2), obj => obj is IEnumerable<InventoryItem>);

        public ICommand RestoreViewCommand
            => new RelayCommandLocal(obj => RestoreDrawingView(),
                                obj => obj is DrawingControl3D);
        public ICommand OpenAssignPGNumberWindowCommand
            => new RelayCommandLocal(obj => OpenAssignCustomPGNumberWindow(),
                                obj => true);

        public ICommand CreatePerformanceZoneCommand
            => new RelayCommandLocal(obj => CreatePerformanceZone(),
                                obj => true);

        public ICommand GetPerformanceZoneFromDrawingCommand
            => new RelayCommandLocal(obj => GetZoneFromDrawing(),
                                obj => true);

        public ICommand DrawPerformanceZoneCommand
            => new RelayCommandLocal(obj => Draw3DRectangle(),
                                obj => obj is PerformanceZone);

        public ICommand CreateNewMasterInventoryCommand
            => new RelayCommandLocal(obj => CreateMasterInventory(),
                                obj => true);

        public ICommand CreateNewMasterInventoryFromInventoriesCommand
            => new RelayCommandLocal(async obj => await CreateMasterInventoryFromInventories(),
                                obj => true);

        public ICommand CreateNewMasterInventoryFromInventories2Command
            => new RelayCommandLocal(async obj => await CreateMasterInventoryFromInventories(InventoryStorageVersion.VersionTwo),
                                obj => true);

        public ICommand AddCurrentInventoryToMasterCommand
            => new RelayCommandLocal(obj =>  AddCurrentInventoryToMaster(),
                                obj => true);

        public ICommand SubstituteConsolidatedMasterComponents
            => new RelayCommandLocal(obj => SubstituteConsolidateMasterComponents(),
                                obj => obj is MasterInventory);

        public ICommand AssignStoreyNumberFromItemZcgCommand
            => new RelayCommandLocal(obj => AssignStoreyNumberFromItemZcg(),
                                obj => obj is Inventory inv && inv.BuildingComponents is not null);

        public ICommand ExportPlotMafeToSvgCommand
            => new RelayCommandLocal(obj => ExportPlotMafeToSvg(), obj => LossMafePlotModel is not null);

        public ICommand ExportPlotMafeToPdfCommand
            => new RelayCommandLocal(obj => ExportPlotMafeToPdf(), obj => LossMafePlotModel is not null);

        public ICommand ExportGroupInventoryCommand
            => new RelayCommandLocal(obj => ExportGroupInventory(), obj => GroupedBuildingComponents.Count > 1);

        public ICommand ExportLossCdfToCsvCommand
            => new RelayCommandLocal(obj => ExportLossCdfToCsv(), obj => SelectedAnalysisLossCdfs is not null);


        #endregion

        #region CONSTRUCTOR
        public InventoryCreatorVM()
        {
            FilePath = String.Empty;
            ModelOverview = new IfcModelOverview();
            BuildingComponents = [];
            GroupedBuildingComponents = [];
            SelectedInventoryItems = [];
            PerformanceGroups = [];
            EdpArrays = [];
            RealizationNumber = [];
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
                RepairCostNormalizationConstant = new LossMetric(_pactResultMatrix.PerformanceGroupResultMatrix.ReplacementCost);

                ReplacePactResultObjects();
                ComputeMafeIntervals();
                ComputeLossMafes(RepairCostNormalizationConstant);

                TimeBasedAnalysisPgResults.Clear();
            }
        }

        private void ComputeLossMafes(LossMetric normalizationConstant)
        {
            if (PactResultMatrix is not null)
            {
                LossRangeMafes lossMafes = ResultPostProcess.ComputeLossMafe(PactPerformanceGroupsResults, TimeRegionCostFactor, MafeIntervals, NumberOfBins, GeometricRatio, normalizationConstant);
                LossMetric[] lossRange = lossMafes.LossRange;

                LossMafes.Clear();
                foreach (AnnualFrequency[] lossMafe in lossMafes.LossMafes)
                {
                    LossMafes.Add(new LossRangeMafe(lossRange, lossMafe));
                }

                List<LossRangeStackedMafe> lossMafesStacked = ResultPostProcess.StackLossMafes(lossRange, lossMafes.LossMafes);

                LossMafesStacked.Clear();
                foreach (var lossRangeLossMafe in lossMafesStacked)
                {
                    LossMafesStacked.Add(lossRangeLossMafe);
                }
                List<AnnualFrequency[]> mafesStacked = LossMafesStacked.Select(l => l.LossStackedMafe).ToList();
                (double area, double xAtFraction) = LossComputation.ComputeCurveAreaAndFraction(lossRange, mafesStacked.First(), EalFractionInPlot);
                double[] intensityAreas = LossMafes.Select(ll => LossComputation.ComputeCurveArea(ll.LossRange, ll.LossMafe)).ToArray();
                ExpectedAnnualLoss = new(area);
                ExpectedAnnualLossInCurrency = area * RepairCostNormalizationConstant;
                PlotLossMafe(lossRange.ToDouble(), mafesStacked.ToDouble(), intensityAreas, xAtFraction);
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
                    AnnualFrequencyInterval deltaLambda = new(analysis.MafeInterval);
                    MafeIntervals.Add(analysis, deltaLambda);
                }
            }
        }

        private void ReplacePactResultObjects()
        {
            PactPerformanceGroupsResults.Clear();

            if (PactResultMatrix is not null)
            {
                PactPerformanceGroupsResults = PactResultMatrix.GetPactResultObjects();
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

                GlobalIdPerformanceGroupDict = [];

                foreach (var c in BuildingInventory!.BuildingComponents!)
                {
                    GlobalIdPerformanceGroupDict.TryAdd($"{c.GlobalId!}_{c.EntityLabel}", c.PerformanceGroup);
                }

                //GlobalIdPerformanceGroupDict = BuildingInventory!.BuildingComponents!.ToDictionary(c => $"{c.GlobalId!}_{c.EntityLabel}", c => c.PerformanceGroup);

                UpdatePGInventoryItemDict();

                EntitiesPerformanceGroupNumbers
                    = Model!.Instances.OfType<IIfcElement>().ToDictionary(e => e as IPersistEntity,
                                  e => GlobalIdPerformanceGroupDict.GetValueOrDefault($"{e.GlobalId}_{e.EntityLabel}", 0));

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

            if (SelectedInventoryItems.Count > 0)
            {
                var items = SelectedInventoryItems.ToList();
                var newItems = SelectedInventoryItems.ApplyUniformPG();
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
        }

        public void UpdateGroupedComponents()
        {
            BuildingInventory!.CreateGroupedComponents(InventoryGroupCriteria.ByPerformanceGroup);
            ComputeDistanceFromNodes();
        }

        public void CreateGroupedInventory(bool groupByPerformanceGroup = true)
        {
            InventoryGroupCriteria criterion =
                groupByPerformanceGroup
                ? InventoryGroupCriteria.ByPerformanceGroup
                : InventoryGroupCriteria.ByStoreyAndClassification;
            
            BuildingInventory!.CreateGroupedComponents(criterion);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
        }

        public void CreateGroupedInventory()
        {
            InventoryGroupCriteria criterion = SelectedInventoryGroupingCriterion switch
            {
                nameof(InventoryGroupCriteria.ByClassification) => InventoryGroupCriteria.ByClassification,
                nameof(InventoryGroupCriteria.ByPerformanceGroup) => InventoryGroupCriteria.ByPerformanceGroup,
                nameof(InventoryGroupCriteria.ByStoreyAndClassification) => InventoryGroupCriteria.ByStoreyAndClassification,
                nameof(InventoryGroupCriteria.ByStoreyAndClassificationAndAngle) => InventoryGroupCriteria.ByStoreyAndClassificationAndAngle,
                nameof(InventoryGroupCriteria.ByIfcType) => InventoryGroupCriteria.ByIfcType,
                nameof(InventoryGroupCriteria.ByClassificationAndIfcType) => InventoryGroupCriteria.ByClassificationAndIfcType,
                nameof(InventoryGroupCriteria.ByClassificationAndNameAndIfcType) => InventoryGroupCriteria.ByClassificationAndNameAndIfcType,
                _ => InventoryGroupCriteria.None
            };                

            BuildingInventory!.CreateGroupedComponents(criterion);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
        }

        public void ExportGroupInventory()
        {
            var workbook = new XSSFWorkbook();
            var sheet = workbook.GetSheet("Inventory");

            var cellStart = new CellReference("A1");

            int rowCount = cellStart.Row;
            
            foreach (InventoryItem item in GroupedBuildingComponents)
            {
                var existingRow = sheet.GetRow(rowCount);
                var row = existingRow is null ? sheet.CreateRow(rowCount) : existingRow;
                var rotCell = row.CreateCell(cellStart.Col);
                
                
                rowCount++;
                int colCount = 0;
                foreach (PropertyInfo prop in item.GetType().GetProperties())
                {
                    var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    //if (type == typeof(DateTime))
                    //{
                    //    Console.WriteLine(prop.GetValue(car, null).ToString());
                    //}
                    var currentCell = row.CreateCell(colCount);
                    //var currentVal = prop.GetValue(item);
                    //switch (type)
                    //{
                    //    case TypeCode.String:
                    //        currentCell.SetCellValue(prop.GetValue(item).ToString());

                    //}
                    currentCell.SetCellValue(prop.GetValue(item).ToString());
                    colCount++;
                }
            }

            SaveFileDialog saveFileDialog = new()
            {
                Filter = "Excel file|*.xlsx",
                Title = $"Save results to Excel file",
                FileName = $"GroupedInventory_{DateTime.Now:yyyy_MM_dd_hh_mm_ss}.xlsx"
            };
            saveFileDialog.ShowDialog();

            if (saveFileDialog.FileName != "")
            {
                using FileStream stream = File.Create(saveFileDialog.FileName);
                {
                    workbook.Write(stream);
                    stream.Close();
                }
            }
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

                    foreach (var item in selectedItems.OfType<IIfcElement>())
                    {
                        if (item is IIfcPlate plate)
                        {
                            var curtainWall = ElementGeometry.GetIfcCurtainWallFromIfcPlate(plate);
                            if (curtainWall is not null)
                            {
                                SelectedInventoryItems.Add(
                                BuildingInventory.BuildingComponents!
                                                 .Where(i => i.GlobalId == (curtainWall as IIfcElement)!.GlobalId)
                                                 .FirstOrDefault()!);
                            }
                        }
                        else
                        {
                            //SelectedInventoryItems.Add(
                            //    BuildingInventory.BuildingComponents!
                            //                     .Where(i => i.GlobalId == (item as IIfcElement)!.GlobalId)
                            //                     .FirstOrDefault()!);

                            foreach (var invItem in BuildingInventory.BuildingComponents)
                            {
                                if (invItem.GlobalId == (item as IIfcElement)!.GlobalId)
                                {
                                    SelectedInventoryItems.Add(invItem);
                                }
                            }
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

                var pgsAndRealizationResults = PactPerformanceGroupsResults.GetValueOrDefault(SelectedAnalysisRun);

                if (pgsAndRealizationResults is not null)
                {
                    PactSelectedAnalysisRunAllRealizationsResults = pgsAndRealizationResults;
                    UpdateAnalysisLossStatistics(PactSelectedAnalysisRunAllRealizationsResults);
                }

                UpdateRealizationNumberList();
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


        private void UpdateAnalysisLossStatistics(Dictionary<int, IPerformanceGroupResult[]> pgsAndRealizationResults)
        {
            if (SelectedAnalysisRun is not null)
            {
                LossStatistics lossCdf = SelectedAnalysisRun.ComputeRepairCostCdf(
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
                PlotLossCdf(SelectedAnalysisLossCdfs);
            }
        }

        private void ExportLossCdfToCsv()
        {
            if (SelectedAnalysisLossCdfs is not null)
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Csv file (*.csv)|*.csv",
                    DefaultExt = "csv"
                };

                bool? result = dialog.ShowDialog();

                if (result == true)
                {
                    using var writer = new StreamWriter(dialog.FileName);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    var (loss, range) = SelectedAnalysisLossCdfs;
                    for (int i = 0; i < SelectedAnalysisLossCdfs.LossRange.Length; i++)
                    {
                        //csv.WriteRecord($"{loss[i].Value},{range[i].Value}");
                        csv.WriteRecord(loss[i].Value);
                        csv.WriteRecord(range[i].Value);
                        csv.NextRecord();
                    }
                }
            }
            
        }

        public void PlotLossCdf(LossRangeCdf analysisLossCdfs)
        {
            LossCdfPlotModel = new PlotModel { Title = "Loss CDF" };

            var scatterSeries = new ScatterSeries
            {
                MarkerType = MarkerType.Circle,
                MarkerFill = OxyColors.DodgerBlue,
                MarkerStroke = OxyColors.Black,
                MarkerSize = 3
            };
            
            for (int i = 0; i < analysisLossCdfs.LossRange.Length; i++)
            {
                scatterSeries.Points.Add(new ScatterPoint(analysisLossCdfs.LossRange[i].Value, analysisLossCdfs.LossCdf[i].Value));
            }
            LossCdfPlotModel.Series.Add(scatterSeries);

            LossCdfPlotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Minimum = 0,
                Maximum = analysisLossCdfs.LossRange.Last().Value,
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
                double areaFraction = intensityAreas[ind] / ExpectedAnnualLoss.Value;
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

        public void ExportPlotMafeToSvg()
        {
            string? fileName = SaveFileName("svg", "(.svg)|*.svg", "Mafe");

            if (fileName is not null && LossMafePlotModel is not null)
            {
                using (var stream = File.Create(fileName))
                {
                    var exporter = new SvgExporter { Width = LossMafePlotModel.Width, Height = LossMafePlotModel.Height };
                    exporter.Export(LossMafePlotModel, stream);
                }
            }            
        }

        public void ExportPlotMafeToPdf()
        {
            string? fileName = SaveFileName("pdf", "(.pdf)|*.pdf", "Mafe");

            if (fileName is not null && LossMafePlotModel is not null)
            {
                using (var stream = File.Create(fileName))
                {
                    var exporter = new OxyPlot.SkiaSharp.PdfExporter { Width = (float)LossMafePlotModel.Width, Height = (float)LossMafePlotModel.Height };
                    exporter.Export(LossMafePlotModel, stream);
                }
            }
        }

        public void ComputeTotalRepairCost()
        {
            RealizationRepairCost = new(SelectedAnalysisPgResults.Select(r => r.RepairCost).Sum());
            RealizationRepairCostAdjusted = TimeRegionCostFactor * RealizationRepairCost;
            LossMetric collapsedRepairCost = new(SelectedAnalysisRun!.TotalRepairCost[_selectedRealizationNumberIndex]);
            RealizationRepairCostIncludingCollapseOrResDrift = (collapsedRepairCost.IsNonZero()) ? collapsedRepairCost : RealizationRepairCostAdjusted;
        }

        public void UpdateSelectedPerformanceGroupsDamageStates()
        {
            if (PactResultMatrix is not null && _selectedAnalysisDamageStatesMatrix is not null)
            {
                if (SelectedRealizationNumber != 0)
                {
                    int realIndex = RealizationNumber.ToList()
                                                     .FindIndex(n => n == SelectedRealizationNumber);
                    SelectedAnalysisPerformanceGroupResult = SelectedAnalysisPgResults.ToDictionary(p => p.Id, p => p.DamageState);
                }
            }
        }


        private void UpdateRealizationPgResultsList()
        {
            if (SelectedAnalysisRun is not null)
            {
                if (PactSelectedAnalysisRunAllRealizationsResults is not null)
                {
                    PactSelectedAnalysisRunAllRealizationsResults.TryGetValue(SelectedRealizationNumber, out IPerformanceGroupResult[]? pgResults);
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
                    ObjectColorCriteria.ByRepairCost => ipgr => (double)ipgr.RepairCost,
                    ObjectColorCriteria.ByRepairCostContribution => ipgr => (double)ipgr.TotalRepairCostContribution,
                    ObjectColorCriteria.ByEal => ipgr => (double)ipgr.Eal,
                    ObjectColorCriteria.ByEalContribution => ipgr => (double)ipgr.EalContribution,
                    _ => null,
                };
                if (criteria is not null)
                {
                    Dictionary<List<string>, double> aggregatedResultsDict = SelectedAnalysisPgResults.Cast<IPerformanceGroupResultGroup>()
                                                                                                      .ToDictionary(ipgr => ipgr.Ids, criteria);

                    AnalysisStatsPerformanceGroupValue = [];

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
                    ObjectColorCriteria.ByRepairCost => ipgr => (double)ipgr.RepairCost,
                    ObjectColorCriteria.ByRepairCostContribution => ipgr => (double)ipgr.TotalRepairCostContribution,
                    ObjectColorCriteria.ByEal => ipgr => (double)ipgr.Eal,
                    ObjectColorCriteria.ByEalContribution => ipgr => (double)ipgr.EalContribution,
                    _ => null,
                };

                AnalysisStatsPerformanceGroupValue = criteria switch
                {
                    Func<IPerformanceGroupResult, double> => SelectedAnalysisPgResults.ToDictionary(ipgr => ipgr.Id, criteria),
                    _ => null,
                };
            }
        }

        
        private void ComputeAnalysisMeanPgResults()
        {
            if (PactResultMatrix is not null && SelectedAnalysisRun is not null)
            {
                var pgResults = PactResultMatrix.GetPactMeanAnalysisResultObjects(SelectedAnalysisRun);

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

        private void ComputeTimeBasedPgResults()
        {
            if (PactResultMatrix is not null)
            {
                if (!TimeBasedAnalysisPgResults.Any())
                {
                    var pgResults = PactResultMatrix.GetPactTimeBasedAnalysisResultsObjects();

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

        public void GroupPgResultObjects()
        {
            var groupedResults = SelectedAnalysisPgResults.ToList()
                                                          .GroupPgResultObjects(SelectedPgResultGroupCriterion);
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


        public async void ProgressReportingPactResults(int progress)
        {
            await Application.Current.Dispatcher.InvokeAsync(() => PactResultProgress = progress);
        }

        public async Task GetModelOverviewAsync()
        {
            if (_filePath != null)
            {
                await Task.Run(() =>
                {
                    var model = IfcStore.Open(_filePath, XbimEditorCredentials, _xbimMemoryModelThreshold, ProgressReporting);

                    

                    //Creating the mesh geometry (in XbimXplorer this is done in a try-catch...)
                    var context = new Xbim3DModelContext(model);
                    context.CreateContext(ProgressReporting);

                    // mesh references
                    foreach (var modelReference in model.ReferencedModels)
                    {
                        // creates federation geometry contexts if needed                        
                        if (modelReference.Model == null)
                            continue;
                        if (!modelReference.Model.GeometryStore.IsEmpty)
                            continue;
                        var refContext = new Xbim3DModelContext(modelReference.Model);
                       
                        //upgrade to new geometry representation, uses the default 3D model
                        refContext.CreateContext(ProgressReporting);
                    }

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

        async Task<IfcModelOverview> ComputeModelOverviewAsync() => await Task.Run(() => new IfcModelOverview(Model!));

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
                    if (AnalysisStoreyAliases is not null)
                    {
                        AnalysisStoreys = AnalysisStoreyAliases.Select(e => e.Value).Distinct().ToList();
                    }
                }

                UpdateObservableBuildingComponents();

                XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));

                if (BuildingComponents.Any())
                {
                    MaxModelHeight = BuildingComponents.Select(c => c.Zcoord + c.LengthZ / 2)
                                                       .OrderBy(c => c)
                                                       .Last();// - graphicalOffset.Z;
                    MinModelHeight = BuildingComponents.Select(c => c.Zcoord - c.LengthZ / 2)
                                                       .OrderBy(c => c)
                                                       .First();// - graphicalOffset.Z;
                }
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

        public void GetModelInventory(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {
            Stopwatch timer = new();
            timer.Start();
            BuildingInventory = ComputeModelInventory(classificationName, performanceGroups);
            timer.Stop();
            ComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();

            DoAfterLoadingInventory();
        }

        public async Task GetInventoryFromListOfModelsAsync(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {
            List<Inventory> inventories = [];

            foreach (string modelPath in ListOfModels)
            {
                FilePath = modelPath;
                await GetModelOverviewAsync();
                var inv = await ComputeModelInventoryAsync("FEMAP58", null);
                inventories.Add(inv);
                BuildingInventory = inv;
                DoAfterLoadingInventory();
            }
            //BuildingInventory.BuildingComponents.Clear();
            int N = inventories.Count;
            var items = inventories.Take(N - 1).SelectMany(i => i.BuildingComponents);

            foreach (var inventoryItem in items)
            {
                BuildingInventory.BuildingComponents.Add(inventoryItem);
            }
            BuildingInventory = BuildingInventory;
            DoAfterLoadingInventory();
        }

        public async Task<Inventory> ComputeModelInventoryAsync(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {
            var globalIdPerformanceGroups = performanceGroups is null ? GlobalIdPerformanceGroupDict : performanceGroups;
            return (classificationName is null)
                ? await Model!.GenerateInventoryFromModelAsync(SelectedClassification!.Name.ToString(), DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups)
                : await Model!.GenerateInventoryFromModelAsync(classificationName, DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups);
        }

        public Inventory ComputeModelInventory(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {
            var globalIdPerformanceGroups = performanceGroups is null ? GlobalIdPerformanceGroupDict : performanceGroups;
            return (classificationName is null)
                ? Model!.GenerateInventoryFromModel(SelectedClassification!.Name.ToString(), DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups)
                : Model!.GenerateInventoryFromModel(classificationName, DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups);
        }


        public void AddBuildingStoreysAlias(IEnumerable<StoreyAlias>? storeyAlias)
        {
            var storeys = Model!.Instances.OfType<IIfcBuildingStorey>()
                                          .OrderBy(s => s.Elevation?.Value);

            if (storeyAlias is not null)
            {
                //BuildingInventory.BuildingStoreyAliases = new List<StoreyAlias>(storeyAlias);
                StoreyAliases = new List<StoreyAlias>(storeyAlias);
            }
            else
            {
                //BuildingInventory.BuildingStoreyAliases = new List<StoreyAlias>(Inventory.IfcStoreysToStoreyAlias(storeys));
                StoreyAliases = new List<StoreyAlias>(storeys.IfcStoreysToStoreyAlias());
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

            if (AnalysisStoreyAliases is not null)
            {
                AnalysisStoreys = AnalysisStoreyAliases.Select(e => e.Value).Distinct().ToList();
            }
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

        public static string? LoadFileName(string ext, string filter, string fileName = "File")
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = fileName,
                DefaultExt = $".{ext}",
                Filter = filter,
                
                RestoreDirectory = true
            };
            
            if (dialog.ShowDialog() is true)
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

            if (dialog.ShowDialog() is true)
            {
                return dialog.FileNames.ToList();
            }
            return null;
        }

        public static string? SaveFileName(string ext, string filter, string fileName = "File")
        {
            Microsoft.Win32.SaveFileDialog dialog = new()
            {
                FileName = fileName,
                DefaultExt = ext,
                Filter = filter,
                //InitialDirectory = Environment.CurrentDirectory
            };

            // Process save file dialog box results
            if (dialog.ShowDialog() is true)
            {
                return dialog.FileName;
            }
            else
            {
                return null;
            }
        }

        public void CreateNewInventory(bool silent = false)
        {
            var fileName = SaveFileName("db3", "All files|*.*", "Inventory");
            
            if (!silent)
            {
                if (fileName is not null)
                {
                    InventoryStorageDbFile = fileName;
                }
            }
        }

        public async void LoadInventoryFromStorage(InventoryStorageVersion version = InventoryStorageVersion.VersionOne)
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
        public async Task LoadInventoryFromStorage(string fileName, InventoryStorageVersion version = InventoryStorageVersion.VersionOne, string defaultClassificationName = "FEMAP58")
        {
            if (fileName is not null)
            {
                InventoryStorageDbFile = fileName;

                Inventory? inventory = await GetInventoryFromStorage(fileName, ExcludedIfcTypes, DoAllFromGeom, version, defaultClassificationName, XbimEditorCredentials, _xbimMemoryModelThreshold);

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
        public static async Task<Inventory?> GetInventoryFromStorage(string fileDbName, List<Type> excludedIfcTypes, bool doAllFromGeometry, InventoryStorageVersion version = InventoryStorageVersion.VersionOne, string defaultClassificationName = "FEMAP58", XbimEditorCredentials? xbimEditorCredentials = null, double xbimMemoryModelThreshold = -1)
        {
            if (fileDbName is not null)
            {
                InventoryStorage? inventoryInStore = fileDbName.Read<InventoryStorage>()
                                                               .FirstOrDefault(); // Assumes just one inventory per db file

                if (inventoryInStore is not null)
                {
                    Dictionary<string, int>? itemsInStoreDict = version switch
                    {
                        InventoryStorageVersion.VersionOne => fileDbName.Read<InventoryItemStorage>()
                                                                        .Where(i => i.InventoryId == inventoryInStore.Id)
                                                                        .ToDictionary(i => i.GlobalId!, i => i.PerformanceGroup),
                        InventoryStorageVersion.VersionTwo => fileDbName.Read<InventoryItemStorage2>()
                                                                        .Where(i => i.InventoryId == inventoryInStore.Id)
                                                                        .ToDictionary(i => i.GlobalId!, i => i.PerformanceGroup),
                        _ => null,
                    };
                    string? ifcFilePath = inventoryInStore.IfcModelFilePath;
                    string classificationName = inventoryInStore.ClassificationName ?? defaultClassificationName;

                    Inventory? inventory = itemsInStoreDict is not null
                        ? await InventoryFunctions.ComputeModelInventorySilentAsync(ifcFilePath!, classificationName, itemsInStoreDict, excludedIfcTypes, doAllFromGeometry, xbimEditorCredentials, xbimMemoryModelThreshold)
                        : null;

                    if (inventory is not null)
                    {
                        inventory!.Id = inventoryInStore.Id;
                        inventory!.Description = inventoryInStore.Description;
                        inventory!.StorageDbFile = fileDbName;

                        var aliases = fileDbName.Read<StoreyAliasStorage>()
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
                foreach (InventoryItem item in items.OfType<InventoryItem>())
                {
                    item.PerformanceGroup = newPgNumb;
                }
                BuildingInventory!.CreateGroupedComponents(InventoryGroupCriteria.ByPerformanceGroup);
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

        public void ClearAllPerformanceGroupsAndAssignDefault()
        {
            BuildingInventory?.AssignDefaultPG(null);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
            ComputeDistanceFromNodes();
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

        public void AssignCommonBuildingIdProperty()
        {
            using var txn = Model.BeginTransaction("Assign common building Id property");

            var prop = Model.Instances.New<IfcPropertySingleValue>(psv =>
            {
                psv.Name = "BuildingId";
                psv.NominalValue = new IfcInteger(1);
            });

            var pset = Model.Instances.New<IfcPropertySet>(ps =>
            {
                ps.Name = "PSet_BuildingId";
                ps.HasProperties.Add(prop);
            });

            var rel = Model.Instances.New<IfcRelDefinesByProperties>(r =>
            {
                r.RelatingPropertyDefinition = pset;
                r.RelatedObjects.AddRange(Model.Instances.OfType<IIfcElement>().Cast<IfcObjectDefinition>());
            });

            txn.Commit();
            Model.SaveAs(Model.FileName);
            
        }

        public void UnifyPropertyUsage(string propName)
        {
            var propGroups = Model.Instances.OfType<IIfcPropertySingleValue>()
                                            .Where(p => p.Name.ToString().Equals(propName))
                                            .GroupBy(p => p.NominalValue);

            using var txn = Model.BeginTransaction($"Unify {propName} usage");

            foreach(var propGrp in propGroups)
            {
                List<IIfcRelDefinesByProperties> rels = [];                
                var props = propGrp.ToList();

                foreach (var prop in props)
                {
                    rels.AddRange(Model.Instances.OfType<IIfcRelDefinesByProperties>()
                                                 .Where(r => r.RelatingPropertyDefinition is IIfcPropertySet pset
                                                             && pset.HasProperties.Contains(prop)));

                    
                }

                int N = rels.Count;
                var lastRel = rels.Last();

                foreach (var rel in rels.Take(N - 1))
                {
                    lastRel.RelatedObjects.AddRange(rel.RelatedObjects);
                }

                foreach (var prop in props)
                {
                    if (lastRel.RelatingPropertyDefinition is IIfcPropertySet pset
                        && !pset.HasProperties.Contains(prop))
                    {
                        Model.Delete(prop);
                    }
                }

                foreach (var rel in rels.Take(N - 1))
                {
                    var pset = rel.RelatingPropertyDefinition as IIfcPropertySet;
                    Model.Delete(pset);
                    Model.Delete(rel);
                }

                rels.Clear();                
            }
            txn.Commit();
            Model.SaveAs(Model.FileName);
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
                    var nonDirectionalItems = storeyPzItems.Where(InventoryItem.ItemIsNonDirectional)
                                                           .OfType<InventoryItem>();

                    if (directionalItems is not null)
                    {
                        var fragilityGroups = directionalItems.GroupBy(i => i.Classification);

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
                        var fragilityGroups = nonDirectionalItems.GroupBy(i => i.Classification);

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
                Stopwatch timer = new();
                timer.Start();
                PactResultMatrix = await GetPactXmlResultsMatrixAsync(resultFile, progress, pactFileType);
                timer.Stop();
                ComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();
            }
        }
        
        
        public static async Task<PactResultMatrix> GetPactXmlResultsMatrixAsync(string resultFile, IProgress<int>? progress, PactFileType pactFileType)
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

        public void SelectVisibleEntities()
        {
            var instances = Model.Instances.OfType<IPersistEntity>();
            List<IPersistEntity> toSelect = [];

            foreach (var instance in instances)
            {
                if (!DrawingControl.HiddenInstances.Contains(instance))
                {
                    toSelect.Add(instance);
                }
            }
            SelectGeometry3DFromElements(toSelect);
            
        }

        

        public void ColourEntitiesBy(bool redefineCategories = true)
        {
            switch (ColorObjectsBy)
            {
                case ObjectColorCriteria.ByDamageState:
                    ColourEntitiesByState();
                    break;
                case ObjectColorCriteria.ByRepairCost:
                    ColourEntitiesByPropertyValue(redefineCategories);
                    break;
                case ObjectColorCriteria.ByRepairCostContribution:
                    ColourEntitiesByPropertyValue(redefineCategories);
                    break;
                case ObjectColorCriteria.ByEal:
                    ColourEntitiesByPropertyValue(redefineCategories);
                    break;
                case ObjectColorCriteria.ByEalContribution:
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
                            currentPgEntities.AddRange(items.GetEntitiesFromInventoryItems(GlobalIdIfcElements));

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

        public void ColourEntitiesByPropertyValue(bool redefineCategories = true)
        {
            Dictionary<IPersistEntity, double> entitiesValue = [];
            List<IPersistEntity> currentPgEntities = [];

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
                        if (items is not null && items.Count > 0)
                        {
                            currentPgEntities.AddRange(items.GetEntitiesFromInventoryItems(GlobalIdIfcElements));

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

                Dictionary<IPersistEntity, int> entitiesCategories = [];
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

        

        public void CreateCategories(double[] propRange)
        {
            if (propRange.Length > 0)
            {
                ColoringCategories.Clear(); //TODO: make categories interactive

                List<ResultCategory<double>> categories = propRange.GetCategories(IsPactLossInPercentage);

                foreach (var cat in categories)
                {
                    ColoringCategories.Add(cat);
                }

                ColoringCategories[0].CategoryAlias = "No Data";

                OnPropertyChanged(nameof(ColoringCategories));
            }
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
                var selectedIfcElements = SelectedItems.OfType<IIfcElement>(); //Other selectedEntities like relationships can be selected through the Ifc properties control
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

        /// <summary>
        /// Get the elements with the same classification code as the SelectedItem under the SelectedClassification reference.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IIfcElement>? GetClassifiedElementsBySelectedClassification()
        {
            var element = SelectedItem as IIfcElement;
            return SelectedClassification is not null
                    ? Model!.GetClassifiedElements(element!, SelectedClassification.Name.ToString())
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


        public IEnumerable<IIfcElement>? GetElementsFromSelectedTypes()
        {
            return SelectedIfcElementTypes.SelectMany(t => t.IfcElementType.Types.SelectMany(r => r.RelatedObjects)).Cast<IIfcElement>();
        }

        public void SelectElementsFromSelectedTypes()
        {
            if (SelectedIfcElementTypes.Count > 0)
            {
                var elementsFromTypes = GetElementsFromSelectedTypes();
                if (elementsFromTypes != null)
                {
                    SelectGeometry3DFromElements(elementsFromTypes);
                }
            }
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

        public void AddSelectElementsFromSelectedGroup()
        {
            if (SelectedGroup != null)
            {
                var elementsFromCurrentGroup = GetElementsFromSelectedGroup();
                IEnumerable<IIfcElement> elementsFromGroup;
                if (SelectedItems is not null)
                {
                    elementsFromGroup = elementsFromCurrentGroup.Concat(SelectedItems).Distinct().Cast<IIfcElement>();
                    SelectGeometry3DFromElements(elementsFromGroup);
                    return;
                }
                
                if (elementsFromCurrentGroup != null)
                {
                    SelectGeometry3DFromElements(elementsFromCurrentGroup);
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

        public IEnumerable<IIfcElement>? GetElementsInAnyGroup()
        {
            return Model?.Instances.OfType<IIfcGroup>()
                                   .Select(g => g.IsGroupedBy.FirstOrDefault())
                                   .OfType<IIfcRelAssignsToGroup>()
                                   .SelectMany(r => r.RelatedObjects.OfType<IIfcElement>())
                                   .Distinct();
        }

        public List<IIfcElement>? GetElementsNotInAnyGroup()
        {
            var groupedElements = GetElementsInAnyGroup();

            List<IIfcElement>? elementsNotInGroups;

            if (groupedElements is not null)
            {
                //var groupedElementsDict = groupedElements.ToDictionary(ge => ge.GlobalId, ge => ge);
                //var allElementsDict = Model?.Instances.OfType<IIfcElement>().ToDictionary(e => e.GlobalId, e => e);
                var allElements = Model?.Instances.OfType<IIfcElement>().ToList();
                elementsNotInGroups = allElements?.Except(groupedElements).ToList();
                return elementsNotInGroups;
            }
            return null;            
        }

        public void SelectElementsInAnyGroup()
        {
            var groupedElements = GetElementsInAnyGroup();
            if (groupedElements is not null)
            {
                SelectGeometry3DFromElements(groupedElements);
            }
        }

        public void SelectElementsNotInAnyGroup()
        {
            var ungroupedElements = GetElementsNotInAnyGroup();
            if (ungroupedElements is not null)
            {
                SelectGeometry3DFromElements(ungroupedElements);
            }
        }

        public void SelectElementsMadeOfSelectedMaterial()//TODO: add command
        {
            if (SelectedMaterial is not null)
            {
                List<IIfcElement> relatedElements = [];

                var rels = Model!.Instances.OfType<IIfcRelAssociatesMaterial>();

                foreach (var rel in rels)
                {
                    if (rel.RelatingMaterial == SelectedMaterial)
                    {
                        foreach (var relObj in rel.RelatedObjects)
                        {
                            if (relObj is IIfcElement ele)
                            {
                                relatedElements.Add(ele);
                            }
                        }
                    }

                    if (rel.RelatingMaterial is IIfcMaterialConstituentSet matSet)
                    {
                        foreach (var matConst in matSet.MaterialConstituents)
                        {
                            if (matConst.Material == SelectedMaterial)
                            {
                                foreach (var relObj in rel.RelatedObjects)
                                {
                                    if (relObj is IIfcElement ele)
                                    {
                                        relatedElements.Add(ele);
                                    }
                                }
                            }
                        }
                    }
                }
                SelectGeometry3DFromElements(relatedElements);
            }
        }

        public void IsolateElementsNotInAnyGroup()
        {
            var groupedElements = GetElementsInAnyGroup();
            if (groupedElements is not null)
            {
                IsolateEntities(groupedElements);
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
                    List<IIfcElement> elementsWithSamePg = [];
                    foreach (var item in itemsWithSamePg)
                    {
                        if (item.ExpressType == "IfcCurtainWall")
                        {
                            //var curtainWall = Model!.Instances.OfType<IIfcElement>().FirstOrDefault(e => e.GlobalId == item.GlobalId)! as IIfcCurtainWall;
                            var curtainWall = GlobalIdIfcElements[item.GlobalId!] as IIfcCurtainWall;
                            var plates = curtainWall?.GetIfcCurtainWallPlates();
                            if (plates is not null)
                            {
                                foreach (var plate in plates)
                                {
                                    elementsWithSamePg.Add(plate as IIfcElement);
                                }
                            }
                        }
                        else
                        {
                            elementsWithSamePg.Add(GlobalIdIfcElements[item.GlobalId!]);
                        }
                    }
                    return elementsWithSamePg;
                }
                else
                {
                    if (SelectedItem is IIfcPlate plate)
                    {
                        var curtainWall = plate.GetIfcCurtainWallFromIfcPlate();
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
        public IEnumerable<IIfcElement>? GetElementsInOtherStoreys()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            return Model?.GetAllElementsInOtherStoreys(SelectedItem as IIfcElement);
        }

        /// <summary>
        /// Return all the elements contained in storeys other than the selected IfcBuildingStorey.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IIfcElement>? GetElementsInStoreysOtherThanSelected()
        {
            return Model?.GetAllElementsInOtherStoreys(SelectedStorey);
        }

        /// <summary>
        /// Return all the elements contained in the selected IfcBuildingStorey.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IIfcElement>? GetElementsInSelectedStorey()
        {
            if (SelectedStorey is not null)
            {
                var storeyDict = Model!.GetEntitiesFromStoreysAndInnerSpaces([SelectedStorey]);
                if (storeyDict is not null)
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
        /// Return a list with the InventoryItem corresponding to selectedEntities that are visible on the DrawingControl.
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

        public async Task CreateMasterInventoryFromInventories(InventoryStorageVersion version = InventoryStorageVersion.VersionOne, string defaultClassificationName = "FEMAP58")
        {
            List<string>? inventoryDbFileNames = LoadFileNames("db3", "(.db3)|*.db3");

            if (inventoryDbFileNames is not null)
            {
                List<Inventory> inventories = [];

                foreach (string inventoryDbFile in  inventoryDbFileNames)
                {
                    Inventory? inventory = await GetInventoryFromStorage(inventoryDbFile, ExcludedIfcTypes, DoAllFromGeom, version, defaultClassificationName, XbimEditorCredentials, _xbimMemoryModelThreshold);
                    if (inventory is not null)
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

        public static async void ComputeMeanCostAndStdDev(PactFileType type)
        {
            var resultsFileNames = LoadAssessmentSeries();

            if (resultsFileNames is not null)
            {
                List<(int RealizationCount, string AnalysisName, double MeanCost, double StdDev)> results = new();

                foreach (string resultFile in resultsFileNames)
                {
                    var pactMatrix = await GetPactXmlResultsMatrixAsync(resultFile, null, type);

                    var resultObjs = pactMatrix.GetPactResultObjects();
                    double adjustmentFactor = pactMatrix.PerformanceGroupResultMatrix.RegionMultiplier * pactMatrix.PerformanceGroupResultMatrix.DateMultiplier;

                    int rows = pactMatrix.AnalysisSeries.First().NumberOfRealizations;
                    int cols = pactMatrix.AnalysisSeries.Count();
                    double[,] costs = new double[rows,cols];

                    int colCount = 0;
                    foreach (var analysis in pactMatrix.AnalysisSeries)
                    {                        
                        if (resultObjs.TryGetValue(analysis, out var pgResultsDict))
                        {
                            LossMetric[] realizationRepairCosts = analysis.ComputeRealizationsTotalRepairCost(pgResultsDict, adjustmentFactor);
                            for (int i = 0; i < rows; i++)
                            {
                                costs[i,colCount] = realizationRepairCosts[i].Value;
                            }
                            var stats = realizationRepairCosts.ComputeMeanAndStdDev();
                            results.Add((analysis.NumberOfRealizations, analysis.AnalysisName!, stats.Mean.Value, stats.StdDev.Value));
                        }
                        colCount++;
                    }

                    var dialog = new Microsoft.Win32.SaveFileDialog
                    {
                        Filter = "Csv file (*.csv)|*.csv",
                        DefaultExt = "csv"
                    };

                    bool? result = dialog.ShowDialog();

                    if (result == true)
                    {
                        string fileName = dialog.FileName;
                        using var writer = new StreamWriter(fileName);
                        for (int i = 0; i < rows; i++)
                        {
                            for (int j = 0; j < colCount - 1; j++)
                            {
                                writer.Write($"{costs[i, j]},");                                
                            }
                            writer.Write($"{costs[i, colCount - 1]}\n");
                        }
                    }
                }
            }
        }

        public static List<string>? LoadAssessmentSeries()
        {
            List<string>? resultsFileNames = LoadFileNames("xml", "(.xml)|*.xml");

            return resultsFileNames;
        }

        public void LoadModels()
        {
            ListOfModels.Clear();

            List<string>? modelsFileNames = LoadFileNames("ifc", "(.ifc)|*.ifc");

            if (modelsFileNames is not null)
            {
                foreach (string model in modelsFileNames)
                {
                    ListOfModels.Add(model);
                }
            }
        }

        /// <summary>
        /// Assign a new classification code to selected elements.
        /// </summary>
        /// <param name="code"></param>
        public void AssignClassificationCodeToSelection(string? code, bool deleteCode = false)
        {
            if (SelectedClassification is not null)
            {
                using ITransaction txn = Model.BeginTransaction("Change classification code");

                IEnumerable<IPersistEntity> selectedEntities = DrawingControl.Selection;
                //var classifiedElements = GetClassifiedElementsBySelectedClassification();
                

                foreach (var entity in selectedEntities)
                {
                    var element = entity as IIfcElement;

                    if (element is not null)
                    {
                        var rel = element.HasAssociations.OfType<IIfcRelAssociatesClassification>()
                                                         .Where(r => r.AssociatesThisClassification(SelectedClassification.Name.ToString()))
                                                         .FirstOrDefault();
                        if (rel is not null)
                        {
                            if (deleteCode)
                            {
                                rel.RelatedObjects.Remove(element);
                            }
                            //else//TODO: arreglar esto (if code is differente, also remove)
                            //{
                            //    var classRef = rel.RelatingClassification as IIfcClassificationReference;
                            //    if (classRef is not null)
                            //    {
                            //        classRef.Identification = new IfcIdentifier(code);
                            //    }
                            //}
                        }
                        if (code is not null)
                        {
                            var rels = Model.Instances.OfType<IIfcRelAssociatesClassification>()
                                                  .Where(r => r.RelatingClassification is IIfcClassificationReference cr
                                                              && cr.Identification is IfcIdentifier id
                                                              && id.Value.ToString().Equals(code));

                            if (rels.Any())
                            {
                                rels.FirstOrDefault().RelatedObjects.Add(element);
                            }
                            else
                            {
                                var classificationReference = Model.Instances.New<IfcClassificationReference>(cr =>
                                {
                                    cr.Identification = new IfcIdentifier(code);
                                    cr.Location = new IfcURIReference();
                                    cr.ReferencedSource = SelectedClassification;
                                });

                                var newRel = Model.Instances.New<IfcRelAssociatesClassification>();
                                newRel.RelatingClassification = classificationReference;
                                newRel.RelatedObjects.Add(element);
                            }
                        }
                    }
                }
                txn.Commit();
                Model.SaveAs(FilePath);
            }
        }

        public void DeleteClassificationCodeFromSelection()
        {

        }
        public ICommand ComputeMeanCostAndStdCommand
            => new RelayCommandLocal(obj => ComputeMeanCostAndStdDev(PactFileType.BimAnalysis), obj => true);
        public ICommand ComputeMeanCostAndStdStdCommand
            => new RelayCommandLocal(obj => ComputeMeanCostAndStdDev(PactFileType.Standard), obj => true);

        public static double XbimMemoryModelThreshold => _xbimMemoryModelThreshold;

        #endregion
    }
}
