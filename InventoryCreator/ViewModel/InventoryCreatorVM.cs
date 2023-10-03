using HelixToolkit.Wpf;
using InventoryCreator.PerformanceModel;
using InventoryCreator.PerformanceModel.Functions;
using InventoryCreator.PerformanceModel.StructuralAnalysis;
using InventoryCreator.Storage;
using InventoryCreator.View;
using InventoryCreator.ViewModel.Commands;
using MyIfcMethodsLibrary;
using PactHelper.Classes;
//using PactHelper.ResultsClasses;
//using PactHelper.ResultsClasses;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using Xbim.Common;
using Xbim.Common.Geometry;
using Xbim.Common.Metadata;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;
using Xbim.ModelGeometry.Scene;
using Xbim.Presentation;
using Xbim.Presentation.LayerStyling;
using Xbim.Presentation.Overlay;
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




        private DrawingControl3D _drawingControl;
        public DrawingControl3D DrawingControl
        {
            get { return _drawingControl; }
            set
            {
                _drawingControl = value;
                OnPropertyChanged();
            }
        }



        private string _inventoryComputationTime = String.Empty;
        public string InventoryComputationTime
        {
            get { return _inventoryComputationTime; }
            set
            {
                _inventoryComputationTime = value;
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
                UpdateCumulativeQuantities();

                if (!ColouredByPerformanceGroupNumber) // TODO: this mostly works without affecting mouse selection, but the colour shown in the context menu is lagging behind
                {
                    UpdateSelectedItemPGColour();
                }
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

        private void UpdateCumulativeQuantities()
        {
            if (SelectedItems is not null)
            {
                var selectedIfcElements = SelectedItems.Where(i => i is IIfcElement).Select(i => i as IIfcElement); //Other entities like relationships can be selected through the Ifc properties control
                SelectedItemsNumber = selectedIfcElements.Count();
                var items = selectedIfcElements.Select(i => EntitiesInventoryItems.GetValueOrDefault(i, null)).Where(i => i is not null);
                double q = items.Select(i => i!.NormalizedQuantity).Sum();
                SelectedItemsCumulativeQuantityX = items.Select(i => i!.NormalizedQuantityX).Sum();
                SelectedItemsCumulativeQuantityY = items.Select(i => i!.NormalizedQuantityY).Sum();
                SelectedItemsCumulativeQuantity = (SelectedItemsCumulativeQuantityX > 0 || SelectedItemsCumulativeQuantityY > 0) ? 0 : q;
            }
            else
            {
                SelectedItemsNumber = 0;
                SelectedItemsCumulativeQuantityX = 0.0;
                SelectedItemsCumulativeQuantityY = 0.0;
                SelectedItemsCumulativeQuantity = 0.0;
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
        private StructuralAnalysisResults? _openSeesResults;
        public StructuralAnalysisResults? OpenSeesResults
        {
            get { return _openSeesResults; }
            set { _openSeesResults = value; OnPropertyChanged(); }
        }

        // This is temporary
        private ObservableCollection<PerformanceGroup> _performanceGroups = new();
        public ObservableCollection<PerformanceGroup> PerformanceGroups
        {
            get { return _performanceGroups; }
            set { _performanceGroups = value; }
        }

        private ObservableCollection<EDPArray> _edpArrays = new();
        public ObservableCollection<EDPArray> EdpArrays
        {
            get { return _edpArrays; }
            set { _edpArrays = value; }
        }

        //public ObservableCollection<PactResultSet> PactResults { get; set; }
        public Dictionary<int, List<InventoryItem>>? PGsInventoryItemsDict { get; set; }


        private DamageState[,] _selectedAnalysisDamageStatesMatrix;


        private AnalysisRunResult? _selectedAnalysisRun;
        public AnalysisRunResult? SelectedAnalysisRun
        {
            get { return _selectedAnalysisRun; }
            set
            {
                if (value != null)
                {
                    _selectedAnalysisRun = value;
                    OnPropertyChanged();
                    if (_selectedAnalysisRun.NumberOfRealizations != RealizationNumber.Count)
                    {
                        RealizationNumber.Clear();

                        foreach (var real in Enumerable.Range(0, _selectedAnalysisRun.NumberOfRealizations))
                        {
                            RealizationNumber.Add(real);
                        }
                        SelectedRealizationNumber = RealizationNumber.First();
                    }

                    if (PactResultMatrix is not null)
                    {
                        _selectedAnalysisDamageStatesMatrix = PactResultMatrix.PerformanceGroupResultMatrix.DamageStates[_selectedAnalysisRun];

                        SelectedAnalysisPerformanceGroupResult = PactResultMatrix
                                                                    .PerformanceGroupResultMatrix
                                                                    .PerformanceGroupIdIndexes
                                                                    .ToDictionary(pgr => pgr.Key,
                                                                                  pgr => _selectedAnalysisDamageStatesMatrix[pgr.Value, SelectedRealizationNumber]);
                    }
                    

                }
            }
        }

        public ObservableCollection<int> RealizationNumber { get; set; } = new();

        private int _selectedRealizationNumber;
        public int SelectedRealizationNumber
        {
            get { return _selectedRealizationNumber; }
            set
            {
                _selectedRealizationNumber = value;
                OnPropertyChanged();
                if (_selectedAnalysisDamageStatesMatrix is not null && PactResultMatrix is not null)
                {
                    SelectedAnalysisPerformanceGroupResult = PactResultMatrix
                                                                .PerformanceGroupResultMatrix
                                                                .PerformanceGroupIdIndexes
                                                                .ToDictionary(pgr => pgr.Key,
                                                                              pgr => _selectedAnalysisDamageStatesMatrix[pgr.Value, _selectedRealizationNumber]);
                }
                
            }
        }

        //TODO: try te precompute the dictionaries needed for the coloring
        private readonly Dictionary<AnalysisRunResult, Dictionary<string, DamageState[]>> _analysisPerformanceGroupResults;

        private Dictionary<string, DamageState> _selectedAnalysisPerformanceGroupResult = new();
        public Dictionary<string, DamageState> SelectedAnalysisPerformanceGroupResult
        {
            get { return _selectedAnalysisPerformanceGroupResult; }
            set
            {
                _selectedAnalysisPerformanceGroupResult = value;
                OnPropertyChanged();
                ColourEntitiesByState();
            }
        }

        //public Dictionary<string, DamageState> SelectedAnalysisPerformanceGroupResult { get; set; }

        //private PactResult _pactResult;
        //public PactResult PactResult
        //{
        //    get { return _pactResult; }
        //    set
        //    {
        //        _pactResult = value;
        //        OnPropertyChanged();
        //    }

        //}

        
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
            }
        }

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

        private System.Windows.Media.Color? _selectedTagColor = Colors.Lime;
        public System.Windows.Media.Color? SelectedTagColor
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

        private Dictionary<IIfcElement, InventoryItem>? _entitiesInventoryItems;
        public Dictionary<IIfcElement, InventoryItem>? EntitiesInventoryItems
        {
            get { return _entitiesInventoryItems; }
            set
            {
                _entitiesInventoryItems = value;
                OnPropertyChanged();
            }
        }


        private Dictionary<int, System.Windows.Media.Color> _performanceGroupsColorsDict;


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

        private System.Windows.Media.Color _selectedItemPGColour;
        public System.Windows.Media.Color SelectedItemPGColour
        {
            get { return _selectedItemPGColour; }
            set
            {
                _selectedItemPGColour = value;
                OnPropertyChanged();
                if (EntitiesPerformanceGroupNumbers is not null)
                {
                    if (EntitiesPerformanceGroupNumbers.TryGetValue(SelectedItem!, out int pgNum))
                    {
                        _performanceGroupsColorsDict[pgNum] = _selectedItemPGColour;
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
            => new RelayCommand(obj => SelectGeometry3DFromElements(GetElementsWithSamePGNumber()),
                                obj => true);

        public ICommand SelectElementsInSelectedStoreyCommand
            => new RelayCommand(obj => SelectGeometry3DFromElements(GetElementsInSelectedStorey()),
                                obj => true);
        

        

        public ICommand AddStructuralAnalysisModelCommand
            => new RelayCommand(obj => AddStructuralAnalysisModel(),
                                obj => obj is IfcStore);

        public ICommand DisplayStructuralAnalysisNodeTagsCommand
            => new RelayCommand(obj => AddStructuralAnalysisNodeTags(),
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

        public ICommand WritePerformanceGroupsToFileCommand
            => new RelayCommand(obj => PactInputGen.WritePerformanceGroupsToPactFile(PerformanceGroups),
                                obj => obj is not null && PerformanceGroups.Count > 0);

        public ICommand WriteEdpArraysToFileCommand
            => new RelayCommand(obj => PactInputGen.WriteEdpArraysToPactFile(EdpArrays),
                                obj => obj is not null && EdpArrays.Count > 0);

        public ICommand WriteToPactInputFileCommand
            => new RelayCommand(obj => PactInputGen.WriteToPactFile(PerformanceGroups.Where(pg => pg.EDPGroupName != "None"), EdpArrays),
                                obj => obj is not null && EdpArrays.Count > 0);

        //public LoadModelCommand LoadModelCommand => new(this);
        public ICommand LoadModelCommand
            => new RelayCommand(obj => LoadModel(), obj => true);

        public InventoryGridSelectionToVMSelectionCommand DataGridSelectionToVMCommand => new(this);
        public SaveInventoryToCsvCommand SaveInventoryToCsvCommand => new(this);
        //public RectangleSelectionCommand RectangleSelectionCommand { get; set; }
        public ICommand LoadOpenSeesResultsCommand
            => new RelayCommand(obj => LoadOpenSeesResults(), obj => obj is StructuralAnalysisModel);

        public ICommand CreatePerformanceGroupsCommand
            => new RelayCommand(obj => CreatePerformanceGroups(), obj => GroupedBuildingComponents.Count > 0);

        public ICommand CreateEDPArraysCommand
            => new RelayCommand(obj => CreateEdpArrays(), obj => GroupedBuildingComponents.Count > 0);

        public ICommand ModifyFragilitiesCommand
            => new RelayCommand(obj => ModifyFragilities(), obj => true);

        //public ICommand GetPactXmlResultsCommand
        //    => new RelayCommand(obj => LoadPactXmlResults(), obj => true);

        public ICommand GetPactXmlResultsMatrixCommand
            => new RelayCommand(async obj => await LoadPactXmlResultsMatrixAsync(new Progress<int>(e => PactResultProgress = e)),
                                obj => true);

        public ICommand ColourEntitiesCommand
            => new RelayCommand(obj => ColourEntitiesByState(), obj => true);

        public ICommand ColourEntitiesByPerformanceGroupCommand
            => new RelayCommand(obj => ColourEntitiesByPerformanceGroup(), obj => true);

        public ICommand LaunchTestingChainCommand
            => new RelayCommand(obj => TestingChain(), obj => true);

        public ICommand CreateNewInventoryCommand
            => new RelayCommand(obj => CreateNewInventory(), obj => true);

        public ICommand LoadSavedInventoryCommand
            => new RelayCommand(obj => LoadIndividualStoredInventory(), obj => true);

        public ICommand RenamePerformanceGroupsCommand
            => new RelayCommand(obj => RenamePerformanceGroups(), obj => true);

        public ICommand SaveInventoryChangesCommand
            => new RelayCommand(obj => SaveInventoryChanges(), obj => obj is IEnumerable<InventoryItem>);

        public ICommand RestoreViewCommand
            => new RelayCommand(obj => RestoreDrawingView(),
                                obj => obj is DrawingControl3D);
        public ICommand OpenAssignPGNumberWindowCommand
            => new RelayCommand(obj => OpenAssignCustomPGNumberWindow(),
                                obj => true);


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
            EdpArrays = new ObservableCollection<EDPArray>();
            //PactResults = new ObservableCollection<PactResultSet>();
            //PactResult2 = new ObservableCollection<PactResult>();
            RealizationNumber = new ObservableCollection<int>();
            //IProgress<int> progress = new Progress<int>(e => PactResultProgress = e);
            UpdatingGUI = false;
            TagsShown = false;
            
            //ProgressPercentageReport = new Progress<int>(progress => OpeningIfcProgressPercent = progress);
            //ProgressStatusReport = new Progress<string>(progress => OpeningIfcProgressStatus = progress);
            //DrawingControl.ProgressPercentageReport = new Progress<int>(progress => OpeningIfcProgressPercent = progress);

        }



        #endregion

        #region METHODS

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
                UpdatePerformanceGroupColours();
            }
        }

        public void UpdatePerformanceGroupColours()
        {
            List<int> pgNumbers = BuildingInventory!.BuildingComponents!.Select(i => i.PerformanceGroup).Distinct().OrderBy(n => n).ToList();

            Dictionary<int, System.Windows.Media.Color> colors = GetRandomColorFromPGNumber(pgNumbers);

            PerformanceGroupsColors = pgNumbers.Select(n => new PerformanceGroupColor(n, colors[n])).ToHashSet();

            if (ColouredByPerformanceGroupNumber)
            {
                ColourEntitiesByPerformanceGroup();
            }
        }

        private void UpdateSelectedItemPGColour()
        {
            if (SelectedItem is not null && EntitiesPerformanceGroupNumbers is not null)
            {
                if (EntitiesPerformanceGroupNumbers.TryGetValue(SelectedItem, out int pgNum))
                {
                    var color = _performanceGroupsColorsDict.GetValueOrDefault(pgNum, Colors.White);
                    SelectedItemPGColour = color;
                }
            }
        }

        //TODO: store this in a property
        public static Dictionary<int, System.Windows.Media.Color> GetRandomColorFromPGNumber(List<int> pgNumbers)
        {
            var rnd = new Random();
            byte r;
            byte g;
            byte b;
            Dictionary<int, System.Windows.Media.Color> colors = new();

            foreach (int numb in pgNumbers.Distinct())
            {
                if (numb == 0)
                {
                    colors.Add(numb, Colors.White);
                }
                else
                {
                    r = (byte)rnd.Next(0, 255);
                    g = (byte)rnd.Next(0, 255);
                    b = (byte)rnd.Next(0, 255);                    
                    colors.Add(numb, System.Windows.Media.Color.FromRgb(r, g, b));
                }
            }
            return colors;
        }

        public void AssignCommonPGNumber()
        {
            ShowSelectedItemsOnInventory();
            var items = SelectedInventoryItems.ToList();
            var newItems = Inventory.ApplyUniformPG(SelectedInventoryItems);
            foreach (var item in items)
            {
                BuildingInventory!.BuildingComponents!.Remove(item);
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

            BuildingInventory!.CreateGroupedComponents(Inventory.InventoryGroupCriteria.ByPerformanceGroup);

            UpdateObservableBuildingComponents();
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
                _ => Inventory.InventoryGroupCriteria.None
            };                

            BuildingInventory!.CreateGroupedComponents(criterion);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
        }

        public void ShowSelectedItemOnInventory()
        {
            if (SelectedItem is IIfcElement selectedElement)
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

        public void ShowSelectedItemsOnInventory()
        {
            if (BuildingInventory is not null)
            {
                if (SelectedItems is EntitySelection selectedItems)
                {
                    SelectedInventoryItems.Clear();
                    foreach (var item in selectedItems)
                    {
                        SelectedInventoryItems.Add(BuildingInventory.BuildingComponents!
                                                        .Where(i => i.GlobalId == (item as IIfcElement)!.GlobalId)
                                                        .FirstOrDefault()!);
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
                pgNumbVM.MaximumPGNumber = PGsInventoryItemsDict!.Keys.OrderByDescending(n => n).FirstOrDefault();
                pgNumbVM.SetAvailablePGNumbs(numbs);
                pgNumbWindow.Show();
            }
        }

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
            set { _openingIfcProgressPercent = value; OnPropertyChanged(); }
        }

        private string _openingIfcProgressStatus;
        public string OpeningIfcProgressStatus
        {
            get { return _openingIfcProgressStatus; }
            set { _openingIfcProgressStatus = value; OnPropertyChanged(); }
        }


        
        //public void ProgressReporting(object s, ProgressChangedEventArgs args)
        //{
        //    ProgressReport = (args.ProgressPercentage, (string)args.UserState).ToTuple();
        //}
        //public IProgress<int> ProgressPercentageReport;
        //public IProgress<string> ProgressStatusReport;

        public async void ProgressReporting(int progress, object status)
        {
            //Application.Current.Dispatcher.Invoke(() =>
            //{
            //    OpeningIfcProgressStatus = (string)status;
            //});
            //ProgressPercentageReport.Report(progress);
            //ProgressStatusReport.Report((string)status);
            //OpeningIfcProgressPercent = progress;
            //OpeningIfcProgressStatus = (string)status;
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                OpeningIfcProgressPercent = progress;
                OpeningIfcProgressStatus = (string)status;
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
                    //OpeningIfcProgressPercent = 0;
                    //OpeningIfcProgressStatus = "Creating Visuals";
                    //var progressReport = new Progress<int>(i => OpeningIfcProgressPercent = i);
                    //Application.Current.Dispatcher.Invoke(() =>
                    //{
                    //    DrawingControl.ReloadModel();
                    //});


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
            return await Task.Run(() => new IfcModelOverview(Model));
        }

        public async Task GetModelInventoryAsync(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {            
            var aliases = StoreyAliases is not null ? new List<StoreyAlias>(StoreyAliases) : null;

            Stopwatch timer = new();
            timer.Start();
            BuildingInventory = await ComputeModelInventoryAsync(classificationName, performanceGroups);
            timer.Stop();
            InventoryComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();
            var items = BuildingInventory!.BuildingComponents!.ToHashSet();
            EntitiesInventoryItems = Model.Instances.OfType<IIfcElement>().ToDictionary(i => i, i => items.FirstOrDefault(e => e.GlobalId == i.GlobalId));
            
            AddBuildingStoreysAlias(aliases);
            UpdateObservableBuildingComponents();


            XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));            
            MaxModelHeight = BuildingComponents.Select(c => c.Zcoord + c.LengthZ / 2).OrderBy(c => c).Last() - graphicalOffset.Z;
            MinModelHeight = BuildingComponents.Select(c => c.Zcoord - c.LengthZ / 2).OrderBy(c => c).First() - graphicalOffset.Z;
        }
        async Task<Inventory> ComputeModelInventoryAsync(string? classificationName = null, Dictionary<string, int>? performanceGroups = null)
        {
            var globalIdPerformanceGroups = performanceGroups is null ? GlobalIdPerformanceGroupDict : performanceGroups;
            return (classificationName is null)
                ? await InventoryFunctions.GenerateInventoryFromModelAsync(
                    Model, SelectedClassification.Name.ToString(), DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups)
                : await InventoryFunctions.GenerateInventoryFromModelAsync(
                    Model, classificationName, DoAllFromGeom, ExcludedIfcTypes, globalIdPerformanceGroups);
        }

        public void AddBuildingStoreysAlias(IEnumerable<StoreyAlias>? storeyAlias)
        {
            var storeys = Model.Instances.OfType<IIfcBuildingStorey>();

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

            var oldInventory = BuildingInventory.BuildingComponents!.ToList();

            foreach (var item in oldInventory)
            {
                string storeyName = item.ContainedIn!;
                item.Storey = BuildingInventory.BuildingStoreyAliases
                                               .Where(s => s.IfcStoreyName == storeyName)
                                               .Select(s => s.StoreyNumber)
                                               .FirstOrDefault();
            }
            BuildingInventory.UpdateComponents(oldInventory!);
            UpdateObservableBuildingComponents();
            OnPropertyChanged(nameof(BuildingInventory));
        }

        public async void LoadModel()
        {
            ClearModel();
                        
            // Configure open file dialog box
            //var dialog = new Microsoft.Win32.OpenFileDialog
            //{
            //    FileName = "Model", // Default file name
            //    DefaultExt = ".ifc", // Default file extension
            //    Filter = "Ifc files (.ifc)|*.ifc" // Filter files by extension
            //};

            // Show open file dialog box
            //bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            string? resultFile = LoadFileName("ifc", "Ifc files (.ifc)|*.ifc");
            if (resultFile is not null)
            {
                FilePath = resultFile;
                await GetModelOverviewAsync();
            }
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

        public void CreateNewInventory()
        {
            var fileName = SaveFileName("db3", "(.db3)|*.db3");
            if (fileName is not null) {
                InventoryStorageDbFile = fileName;
            }
        }

        public async void LoadIndividualStoredInventory()
        {
            ClearModel();

            string? fileName = LoadFileName("db3", "(.db3)|*.db3");

            if (fileName is not null)
            {
                InventoryStorageDbFile = fileName;
            }

            InventoryStorage? inventoryInStore =
                    DatabaseHelper.Read<InventoryStorage>(InventoryStorageDbFile)                                  
                                  .FirstOrDefault();

            if (inventoryInStore != null)
            {
                Dictionary<string, int> itemsInStore =
                    DatabaseHelper.Read<InventoryItemStorage>(InventoryStorageDbFile)
                                  .Where(i => i.InventoryId == inventoryInStore.Id)
                                  .ToDictionary(i => i.GlobalId, i => i.PerformanceGroup);

                FilePath = inventoryInStore.IfcModelFilePath;
                await GetModelOverviewAsync();
                await GetModelInventoryAsync("FEMAP58", itemsInStore); //TODO: classification is hard-coded here

                var aliases = DatabaseHelper.Read<StoreyAliasStorage>(InventoryStorageDbFile)
                                            .Where(i => i.InventoryId == inventoryInStore.Id)
                                            .Select(s => new StoreyAlias(s.GlobalId, s.IfcStoreyName, s.StoreyNumber, s.Elevation is null ? 0.0 : (double)s.Elevation))
                                            .ToList();
                AddBuildingStoreysAlias(aliases);
                AddStructuralAnalysisModel();
                LoadOpenSeesResults();
                BuildingInventory!.CreateGroupedComponents(Inventory.InventoryGroupCriteria.ByPerformanceGroup);
                UpdateObservableBuildingComponents();
                OnPropertyChanged(nameof(BuildingInventory));
                ComputeDistanceFromNodes();
                CreatePerformanceGroups();
                CreateEdpArrays();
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
                foreach (InventoryItem item in BuildingInventory.BuildingComponents.Where(i => i.Classification is null))
                {
                    item.PerformanceGroup = 0;
                }

                var performanceGroupsItems = BuildingInventory!.BuildingComponents!
                    .Where(c => c.Classification is not null)
                    .GroupBy(c => c.PerformanceGroup)
                    .ToDictionary(grp => grp.Key, grp => grp.ToList());

                int numberOfPGs = performanceGroupsItems.Keys.Count;
                var PGnumberSwap = performanceGroupsItems.Keys.Select((c, index) => (c, index))
                                                              .ToDictionary(c => c.c, c => c.index + 1);
                
                foreach (var performanceGroup in performanceGroupsItems)
                {
                    foreach (var item in performanceGroup.Value)
                    {
                        if (item.PerformanceGroup != 0)
                        {
                            item.PerformanceGroup = PGnumberSwap[performanceGroup.Key];
                        }                        
                    }
                }

                UpdateObservableBuildingComponents();
                OnPropertyChanged(nameof(BuildingInventory));
                ComputeDistanceFromNodes();
            }
            
        }
                

        //TODO: the inventory Id is not working logically. Where should I create it? -> MasterInventory
        public void SaveInventoryChanges()
        {
            if (InventoryStorageDbFile is not null)
            {
                // First update or save Inventory
                var saveInventory = new InventoryStorage
                {
                    Id = 1,
                    IfcModelFilePath = this.FilePath,
                    IfcModelName = this.Model.FileName,
                };

                InventoryStorage? inventoryInStore =
                    DatabaseHelper.Read<InventoryStorage>(InventoryStorageDbFile)
                                  .Where(i => i.Id == saveInventory.Id)?
                                  .FirstOrDefault();

                if (inventoryInStore != null)
                {
                    if (saveInventory != inventoryInStore)
                    {
                        DatabaseHelper.Update(saveInventory, InventoryStorageDbFile);
                    }
                }
                else
                {
                    DatabaseHelper.Insert(saveInventory, InventoryStorageDbFile);
                }

                // Then update or save InventoryItem
                List<InventoryItemStorage> saveItems = BuildingComponents.Select(item => new InventoryItemStorage
                {
                    Id = item.EntityLabel,
                    InventoryId = saveInventory.Id,
                    GlobalId = item.GlobalId,
                    PerformanceGroup = item.PerformanceGroup
                })
                .ToList();

                Dictionary<int, InventoryItemStorage> itemsInStore =
                    DatabaseHelper.Read<InventoryItemStorage>(InventoryStorageDbFile)
                                  .Where(i => i.InventoryId == saveInventory.Id)
                                  .ToDictionary(i => i.Id, i => i);

                foreach (InventoryItemStorage saveItem in saveItems)
                {
                    if (itemsInStore.TryGetValue(saveItem.Id, out InventoryItemStorage itemInStore))
                    {
                        if (saveItem != itemInStore) // Value comparison
                        {
                            DatabaseHelper.Update(saveItem, InventoryStorageDbFile);
                        }
                    }
                    else
                    {
                        DatabaseHelper.Insert(saveItem, InventoryStorageDbFile);
                    }
                }

                // Update or save StoreyAlias
                List<StoreyAliasStorage> saveStoreyAliases = BuildingInventory.BuildingStoreyAliases.Select(s =>
                new StoreyAliasStorage
                {                    
                    InventoryId = saveInventory.Id,
                    GlobalId = s.GlobalId,
                    IfcStoreyName = s.IfcStoreyName,
                    StoreyNumber = s.StoreyNumber,
                    Elevation = s.Elevation,
                })
                .ToList();

                Dictionary<string, StoreyAliasStorage> storeyAliasesInStore =
                    DatabaseHelper.Read<StoreyAliasStorage>(InventoryStorageDbFile)
                                  .Where(i => i.InventoryId == saveInventory.Id)
                                  .ToDictionary(i => i.GlobalId, i => i);

                foreach (StoreyAliasStorage saveStoreyAlias in saveStoreyAliases)
                {
                    if (storeyAliasesInStore.TryGetValue(saveStoreyAlias.GlobalId, out StoreyAliasStorage storeyAliasInStore))
                    {
                        if (saveStoreyAlias != storeyAliasInStore) // Value comparison
                        {
                            DatabaseHelper.Update(saveStoreyAlias, InventoryStorageDbFile);
                        }
                    }
                    else
                    {
                        DatabaseHelper.Insert(saveStoreyAlias, InventoryStorageDbFile);
                    }
                }
            }
            else
            {
                CreateNewInventory();
                SaveInventoryChanges();
            }
        }

        //public void LoadPactXmlResults()
        //{
        //    string? resultFile = LoadFileName("xml", "Xml files (.xml)|*.xml");
        //    if (resultFile is not null)
        //    {
        //        foreach (var res in PactResultSet.ReadResultsFromXmlFile(resultFile))
        //        {
        //            PactResults.Add(res);
        //        }
        //    }
        //}

        //public void LoadPactXmlResults()
        //{
        //    string? resultFile = LoadFileName("xml", "Xml files (.xml)|*.xml");
        //    if (resultFile is not null)
        //    {
        //        PactResult = PactResult.ReadResultsFromXmlFile(resultFile);
        //    }
        //}

        public void LoadPactXmlResultsMatrix(IProgress<int> progress)
        {
            string? resultFile = LoadFileName("xml", "Xml files (.xml)|*.xml");
            if (resultFile is not null)
            {
                //PerformanceGroupResultMatrix = PerformanceGroupResultMatrix.ReadFromXmlFile2(resultFile, progress);
                PactResultMatrix = PactResultMatrix.ReadResultsFromXmlFile(resultFile, progress);
            }
        }


        public async Task LoadPactXmlResultsMatrixAsync(IProgress<int> progress)
        {
            Stopwatch timer = new();
            timer.Start();
            await Task.Run(() => LoadPactXmlResultsMatrix(progress));
            timer.Stop();
            InventoryComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();
        }

        public void CloseModel()
        {
            
            Model?.Dispose();
            Model = null;
        }

        public void ClearModel()
        {
            CloseModel();
            if (!(DrawingControl.DefaultLayerStyler is SurfaceLayerStyler))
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
            InventoryComputationTime = string.Empty;
            StoreyAliases = null;
            ColouredByPerformanceGroupNumber = false;
            OpenSeesResults = null;
            PerformanceGroups.Clear();
            EdpArrays.Clear();
            PactResultMatrix = null;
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
        private void SelectByIfcGroup() => SelectGeometry3DFromElements(GetElementsInElementSameGroup());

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

        //public void ColourEntities(int analysisNum=5, int realizationNum=1)
        //{
        //    List<System.Tuple<IPersistEntity, int>> elementStates = new();
        //    //List<IPersistEntity> entities = new();
        //    if (PactResults is not null)
        //    {
        //        var selectedResults = PactResults.Where(e => e.AnalysisNumber == SelectedAnalysisRun.AnalysisNumber)
        //                                         .Where(e => e.RealizationNumber == SelectedRealizationNumber);
        //        foreach (var resultEntry in selectedResults)
        //        {
        //            string PGId = resultEntry.PerformanceGroupId;
        //            int pgIdnum;
        //            if (PGId.Contains("X") || PGId.Contains("Y"))
        //            {
        //                pgIdnum = Int32.Parse(PGId.Substring(0, PGId.Length-1));
        //            }
        //            else
        //            {
        //                pgIdnum = Int32.Parse(PGId);
        //            }
        //            int ds = resultEntry.DamageState;
        //            InventoryItem item = BuildingInventory.BuildingComponents.Where(e => e.PerformanceGroup == pgIdnum).FirstOrDefault();
        //            var element = Model.Instances[item.EntityLabel];
        //            if (element is IPersistEntity entity)
        //            {
        //                elementStates.Add(Tuple.Create(entity, ds));
        //            }
                    
        //        }
        //        Dictionary<IPersistEntity, sbyte> elementsStates =
        //            elementStates.OrderBy(x => x.Item2)
                                 
        //                         .ToDictionary(x => x.Item1,
        //                                       x => (sbyte)x.Item2);
        //        DrawingControl.ColorMesh(elementsStates);
        //    }
        //}

        public void ColourEntitiesByState()
        {
            List<System.Tuple<IPersistEntity, DamageState>> elementStates = new();
            
            if (PactResultMatrix is not null)
            {
                foreach (var resultEntry in SelectedAnalysisPerformanceGroupResult)
                {
                    string PGId = resultEntry.Key;
                    int pgIdnum;
                    if (PGId.Contains("X") || PGId.Contains("Y"))
                    {
                        pgIdnum = Int32.Parse(PGId.Substring(0, PGId.Length - 1));
                    }
                    else
                    {
                        pgIdnum = Int32.Parse(PGId);
                    }
                    DamageState ds = resultEntry.Value;
                    if (PGsInventoryItemsDict.TryGetValue(pgIdnum, out List<InventoryItem>? items))
                    {
                        var elements = items.Select(i => Model.Instances[i.EntityLabel]);
                        foreach (var element in elements)
                        {
                            if (element is IPersistEntity entity)
                            {
                                elementStates.Add(Tuple.Create(entity, ds));
                            }
                        }
                    }
                }

                Dictionary<IPersistEntity, int> elementsStates =
                    elementStates.OrderBy(x => x.Item2)
                                 .ToDictionary(x => x.Item1,
                                               x => (int)x.Item2);

                DrawingControl.ColorMesh(elementsStates);
            }
        }

        public void ColourEntitiesByPerformanceGroup()
        {
            var colorDict = PerformanceGroupsColors.ToDictionary(
                p => p.PerformanceGroupNumber,
                p => p.PerformanceGroupVisualColor);

            var visibleItems = GetVisibleItems();
            
            var pgNumColors = visibleItems.GroupBy(i => i.PerformanceGroup).ToDictionary(grp => grp.Key, grp => colorDict[grp.Key]);
            
            //var entityPgNum = visibleItems.ToDictionary(i => Model.Instances.OfType<IIfcElement>().Where(e => e.GlobalId == i.GlobalId).FirstOrDefault()! as IPersistEntity, i => i.PerformanceGroup);

            DrawingControl.ColorMesh(colorDict, EntitiesPerformanceGroupNumbers);
            ColouredByPerformanceGroupNumber = true;
        }
        #endregion

        
        public IEnumerable<IIfcElement>? GetClassifiedElementsBySelectedClassification()
        {
            var element = SelectedItem as IIfcElement;
            return SelectedClassification is not null
                    ? GetClassifiedElements(Model, element!, SelectedClassification.Name.ToString())
                    : null;
        }

        public static IEnumerable<IIfcElement>? GetClassifiedElements(IfcStore model, IIfcElement element, string classificationTag)
        {
            string? elementCode = InventoryFunctions.ElementClassificationFacet(element, classificationTag);

            return elementCode != null
                    ? model.Instances.OfType<IIfcRelAssociatesClassification>()
                                     .Where(r => InventoryFunctions.AssociatesThisClassificationCode(r, classificationTag, elementCode))
                                     .SelectMany(r => r.RelatedObjects)
                                     .Select(r => r as IIfcElement)
                    : null;
        }
                
        //public IEnumerable<IIfcElement> SelectClassifiedElements()
        //{
        //    SelectedItem = DrawingControl.SelectedEntity;
        //    return GetClassifiedElementsBySelectedClassification();
        //}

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
            return Model.Instances.OfType<IIfcElement>()
                                  .Where(elem => elem.ExpressType == type);
        }

        public IEnumerable<IIfcElement> GetElementsWithSamePGNumber()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            int pg = BuildingInventory.BuildingComponents!.FirstOrDefault(item => item.GlobalId! == ((IIfcElement)SelectedItem)!.GlobalId)!.PerformanceGroup;
            var itemsWithSamePg = BuildingInventory.BuildingComponents!.Where(item => item.PerformanceGroup == pg);
            List<IIfcElement> elementsWithSamePg = new();
            foreach (var item in itemsWithSamePg)
            {
                elementsWithSamePg.Add(Model.Instances.OfType<IIfcElement>().FirstOrDefault(e => e.GlobalId == item.GlobalId)!);
            }
            return elementsWithSamePg;
        }

        public IEnumerable<IIfcElement> GetElementsOfSelectedIfcType()
        {//TODO: null checks
            SelectedItem = DrawingControl.SelectedEntity;
            IIfcRelDefinesByType definesByType = (SelectedItem as IIfcElement).IsTypedBy.OfType<IIfcRelDefinesByType>().FirstOrDefault();
            return definesByType.RelatedObjects.OfType<IIfcElement>();
                                  
        }

        public IEnumerable<IIfcElement> GetUnclassifiedElements()
        {//TODO: this still is very slow!
            string classificationTag = SelectedClassification.Name.ToString();
            //return Model.Instances.OfType<IIfcElement>()
                                  //.Where(e => InventoryFunctions.ElementClassificationFacet(e, classificationTag) == null);
            var relations = Model.Instances.OfType<IIfcRelAssociatesClassification>()
                                           .Where(r => ((r.RelatingClassification as IIfcClassificationReference).ReferencedSource as IIfcClassification).Name == classificationTag);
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
        #endregion

        /// <summary>
        /// Return a list with the InventoryItem corresponding to entities that are visible on the DrawingControl.
        /// </summary>
        /// <returns></returns>
        public List<InventoryItem?> GetVisibleItems()
        {
            var isolatedEntities = new List<InventoryItem?>();
            var unhiddenEntities = new List<InventoryItem?>();
            var visibleBuildingComponents = new List<InventoryItem?>();            

            if (DrawingControl.IsolateInstances is List<IPersistEntity> isolated && isolated.Count > 0)
            {
                var drawingIsolated = DrawingControl.IsolateInstances.Select(i => i.EntityLabel).ToHashSet();
                isolatedEntities.AddRange(
                    BuildingComponents.Where(c => drawingIsolated.Contains(c.EntityLabel)));
            }

            if (DrawingControl.HiddenInstances is List<IPersistEntity> hidden && hidden.Count > 0)
            {
                var drawingHidden = DrawingControl.HiddenInstances.Select(i => i.EntityLabel).ToHashSet();
                unhiddenEntities.AddRange(
                    BuildingComponents.Where(c => !drawingHidden.Contains(c.EntityLabel)));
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
                visibleBuildingComponents.AddRange(BuildingComponents);
            }

            return visibleBuildingComponents.Where(c => c.PerformanceGroup > 0).ToList();
        }


        public List<ModelVisual3D> Get3DTagsAligned(List<InventoryItem?> visibleBuildingComponents, double minVerticalTextSize = 0.1, double MaxVerticalTextSize = 0.75)
        {
            XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            
            var output = new List<ModelVisual3D>();

            if (visibleBuildingComponents.Count > 0)
            {
                var verticalComponents = visibleBuildingComponents.Where(InventoryItem.ItemIsVertical);
                var nonVerticalComponents = visibleBuildingComponents.Where(c => !verticalComponents.Contains(c));

                Vector3D globalX = new(1, 0, 0);
                Vector3D globalY = new(0, 1, 0);
                Vector3D globalZ = new(0, 0, 1);
                Vector3D globalZneg = new(0, 0, -1);

                if (verticalComponents.Any())
                {
                    foreach (var vc in verticalComponents)
                    {
                        output.Add(
                            TextTag3D.CreateTextLabel3D($"{vc.PerformanceGroup}",
                            TagsColor,
                            true,
                            Math.Min(MaxVerticalTextSize, Math.Max(minVerticalTextSize, 0.125 * vc.LengthZ)),
                            new Point3D(vc.Xcoord, vc.Ycoord, vc.Zcoord + 0.501 * vc.LengthZ),
                            false,
                            vc.BBoxLongSideVector != null ? new Vector3D(vc.BBoxLongSideVector[0], vc.BBoxLongSideVector[1], vc.BBoxLongSideVector[2])
                                                          : globalX,
                            globalZ,
                            -graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z));
                    }
                }
                if (nonVerticalComponents.Any())
                {
                    double slendernessThreshold = 3;
                    foreach (var nvc in nonVerticalComponents)
                    {
                        Vector3D longSideVec = nvc.BBoxLongSideVector != null ? new Vector3D(nvc.BBoxLongSideVector[0], nvc.BBoxLongSideVector[1], nvc.BBoxLongSideVector[2])
                                                                              : globalX;
                        Vector3D perpSideVec = Vector3D.CrossProduct(longSideVec, globalZneg);

                        var vecLong = nvc.LengthX / nvc.LengthY >= slendernessThreshold || nvc.LengthY / nvc.LengthX >= slendernessThreshold ? longSideVec : globalX;
                        var vecShort = nvc.LengthX / nvc.LengthY >= slendernessThreshold || nvc.LengthY / nvc.LengthX >= slendernessThreshold ? perpSideVec : globalY;

                        output.Add(
                            TextTag3D.CreateTextLabel3D($"{nvc.PerformanceGroup}",
                            TagsColor,
                            true,
                            Math.Min(MaxVerticalTextSize, Math.Max(minVerticalTextSize, 0.25 * Math.Min(nvc.LengthX, nvc.LengthY))),
                            new Point3D(nvc.Xcoord, nvc.Ycoord, nvc.Zcoord + 0.501 * nvc.LengthZ),
                            false,
                            vecLong, vecShort, -graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z));
                    }
                }

            }
            return output;
        }

        public List<ModelVisual3D> Get3DTagsHorizontal(List<InventoryItem?> visibleBuildingComponents, double minVerticalTextSize = 0.2, double MaxVerticalTextSize = 0.75)
        {
            XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));

            var output = new List<ModelVisual3D>();

            if (visibleBuildingComponents.Count > 0)
            {
                Vector3D globalX = new(1, 0, 0);
                Vector3D globalY = new(0, 1, 0);
                Vector3D globalZ = new(0, 0, 1);
                Vector3D globalZneg = new(0, 0, -1);

                double slendernessThreshold = 3;
                foreach (var visibleComp in visibleBuildingComponents)
                {
                    Vector3D longSideVec = visibleComp.BBoxLongSideVector != null
                        ? new Vector3D(visibleComp.BBoxLongSideVector[0], visibleComp.BBoxLongSideVector[1], visibleComp.BBoxLongSideVector[2])
                        : globalX;
                    Vector3D perpSideVec = Vector3D.CrossProduct(longSideVec, globalZneg);

                    var vecLong = visibleComp.LengthX / visibleComp.LengthY >= slendernessThreshold || visibleComp.LengthY / visibleComp.LengthX >= slendernessThreshold ? longSideVec : globalX;
                    var vecShort = visibleComp.LengthX / visibleComp.LengthY >= slendernessThreshold || visibleComp.LengthY / visibleComp.LengthX >= slendernessThreshold ? perpSideVec : globalY;

                    output.Add(
                        TextTag3D.CreateTextLabel3D($"{visibleComp.PerformanceGroup}",
                        TagsColor,
                        true,
                        Math.Min(MaxVerticalTextSize, Math.Max(minVerticalTextSize, 0.25 * Math.Min(visibleComp.LengthX, visibleComp.LengthY))),
                        new Point3D(visibleComp.Xcoord, visibleComp.Ycoord, visibleComp.Zcoord + 0.501 * visibleComp.LengthZ),
                        false,
                        vecLong, vecShort, -graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z));
                }

            }
            return output;
        }

        public List<ModelVisual3D> GetPerformanceGroupTags3D(bool horizontalTags = false)
        {
            var textStyle = new TextOverlayStyle
            {
                PinBrush = null,
                Foreground = Brushes.Lime,
                Background = null,
                Border = null,
                Offset = new Vector(0, 0)
            };

            List<InventoryItem?> visibleBuildingComponents = GetVisibleItems();
            
            return horizontalTags ? Get3DTagsHorizontal(visibleBuildingComponents) : Get3DTagsAligned(visibleBuildingComponents);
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
            if (SelectedTagColor is System.Windows.Media.Color color)
            {
                byte a = color.A;
                byte r = color.R;
                byte g = color.G;
                byte b = color.B;
                TagsColor = new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, r, g, b));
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
            LoadOpenSeesResults();
            BuildingInventory.CreateGroupedComponents(Inventory.InventoryGroupCriteria.ByPerformanceGroup);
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
        
        public void LoadOpenSeesResults()
        {
            OpenSeesResults = new StructuralAnalysisResults();
            List<int> nodesWithDrift = OpenSeesResults.DriftsOutput.Select(dr => dr.TopNodeId).Distinct().ToList();
            List<int> nodesWithResp = OpenSeesResults.NodesOutput.Select(d => d.NodeId).Distinct().ToList();
            foreach (int nodeId in nodesWithDrift)
            {
                if (StructuralAnalysisModel.GetNodeById(nodeId) is Node node)
                {
                    node.HasDrift = true;
                }                
            }
            foreach (int nodeId in nodesWithResp)
            {
                if (StructuralAnalysisModel.GetNodeById(nodeId) is Node node)
                {
                    node.HasResponse = true;
                }
            }
        }

        public void CreatePerformanceGroups()
        {
            PerformanceGroups.Clear();            
            var pgs = PactInputGen.InventoryToPG(GroupedBuildingComponents, POPULATIONNAME);            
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
                PGsInventoryItemsDict = BuildingInventory.BuildingComponents.GroupBy(e => e.PerformanceGroup)
                                                                        .ToDictionary(grp => grp.Key,
                                                                                      grp => grp.ToList());
            }            
        }

        public void CreateEdpArrays() //TODO: hardcoded names in here
        {
            if (OpenSeesResults is not null)
            {
                Dictionary<string, string> analysisNameAlias = new()
                {
                    {"Level1", "L1 Tr 43 yr" },
                    {"Level2", "L2 Tr 186 yr" },
                    {"Level3", "L3 Tr 475 yr" },
                    {"Level4", "L4 Tr 1201 yr" },
                    {"Level5", "L5 Tr 2475 yr" },
                    {"Level6", "L6 Tr 3931 yr" },
                    {"Level7", "L7 Tr 6271 yr" },
                    {"Level8", "L8 Tr 10634 yr" }
                };

                EdpArrays.Clear();

                foreach (var analysis in analysisNameAlias)
                {
                    var edpArrays = PactInputGen.OpenSeesResultsToEdpArrays(PerformanceGroups.Where(pg => pg.EDPGroupName != "None"), OpenSeesResults, analysis.Key, analysisNameAlias).OrderBy(e => e.EDPTypeName);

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

        private readonly string NODESFILE = @"C:\\Users\\Joaquin\\Dropbox\\BuildingProjects\\FEMAP58_Test_2\\Nodes.csv";
        private readonly string ELEMENTSFILE = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\\Elements.csv";
        private readonly string POPULATIONNAME = "Healthcare";

        public void AddStructuralAnalysisNodeTags()
        {
            if (StructuralAnalysisModel is not null)
            {
                IEnumerable<TextOverlay> nodeNumberOverlay = StructuralAnalysisModelVisual.GetStructuralAnalysisNodeTags(StructuralAnalysisModel);

                foreach (var text in nodeNumberOverlay)
                {
                    DrawingControl.AddTextOverlay(text);
                }
            }
        }

        public void AddStructuralAnalysisModel()
        {
            var x = StructuralAnalysisModelVisual.GetStructuralAnalysisVisual(NODESFILE, ELEMENTSFILE, this);
            StructuralAnalysisModel = x.StructuralAnalysisModel;
            DrawingControl.Extras.Children.Add(x.NodesVisual);
            DrawingControl.Extras.Children.Add(x.LinesVisual);
            StructuralModelShown = true;
        }
                

        public void ComputeDistanceFromNodes()
        {
            //TODO: check my calculations agains what's obtained from unions of bounding boxes.
            //TODO: gather inventories from different models in one place
            //TODO: serialization for PACT

            if (BuildingInventory is not null && OpenSeesResults is not null)
            {
                if (BuildingInventory.BuildingComponents is not null)
                {
                    BuildingInventory.BuildingComponents = new List<InventoryItem>(
                        Utils.AddClosestNodeNumber(BuildingInventory.BuildingComponents!, StructuralAnalysisModel!, OpenSeesResults));
                }
                
                if (BuildingInventory.GroupedBuildingComponents is not null)
                {
                    BuildingInventory.GroupedBuildingComponents = new List<InventoryItem>(
                        Utils.AddClosestNodeNumber(BuildingInventory.GroupedBuildingComponents!, StructuralAnalysisModel!, OpenSeesResults));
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
