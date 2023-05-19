using InventoryCreator.PerformanceModel;
using InventoryCreator.ViewModel.Commands;
using HelixToolkit.Wpf;
using MyIfcMethodsLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Xbim.Common;
using Xbim.Common.Geometry;
using Xbim.Common.Metadata;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;
using Xbim.ModelGeometry.Scene;
using Xbim.Presentation;
using InventoryCreator.PerformanceModel.Functions;
using System.Windows.Input;
using Xbim.Common.Collections;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;
using Xbim.Presentation.Overlay;
using InventoryCreator.PerformanceModel.StructuralAnalysis;
using PactHelper.Classes;
using Xbim.Ifc2x3;

namespace InventoryCreator.ViewModel
{
    public class InventoryCreatorViewModel : INotifyPropertyChanged
    {

        #region PROPERTIES

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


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


        public ObservableCollection<string> ItemsGroupingCriteria
            => new ObservableCollection<string>(Enum.GetNames(typeof(Inventory.InventoryGroupCriteria)));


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
                CreateGroupedInventory();
            }
        }

        public bool DoAllFromGeom { get; set; } = true;
        

        private string _filePath;
        public string FilePath
        {
            get { return _filePath; }
            set
            {
                _filePath = value;
                OnPropertyChanged();
            }
        }


        private IfcStore _model;
        public IfcStore Model
        {
            get { return _model; }
            set
            {
                _model = value;
                OnPropertyChanged();
                ModelOverview = _model is IfcStore
                                ? new IfcModelOverview(_model)
                                : null;
            }
        }


        public DrawingControl3D DrawingControl { get; set; }


        private string _inventoryComputationTime;
        public string InventoryComputationTime
        {
            get { return _inventoryComputationTime; }
            set
            {
                _inventoryComputationTime = value;
                OnPropertyChanged();
            }
        }


        private IPersistEntity _selectedItem;
        public IPersistEntity SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                //OnSelectedItemChanged();
            }
        }


        private EntitySelection _selectedItems;
        public EntitySelection SelectedItems
        {
            get { return _selectedItems; }
            set
            {
                _selectedItems = value;
                SelectedItemsNumber = _selectedItems.ToList().Count();
                OnPropertyChanged();
            }
        }


        private InventoryItem _selectedInventoryItem;
        public InventoryItem SelectedInventoryItem
        {
            get { return _selectedInventoryItem; }
            set
            {
                _selectedInventoryItem = value;
                OnPropertyChanged();
            }
        }


        private ObservableCollection<InventoryItem> _selectedInventoryItems;
        public ObservableCollection<InventoryItem> SelectedInventoryItems
        {
            get { return _selectedInventoryItems; }
            set
            {
                _selectedInventoryItems = value;
                SelectedInventoryItemsNumber = _selectedInventoryItems.ToList().Count();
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


        private Inventory _buildingInventory;
        public Inventory BuildingInventory
        {
            get { return _buildingInventory; }
            set
            {
                _buildingInventory = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<InventoryItem> _buildingComponents;
        public ObservableCollection<InventoryItem> BuildingComponents
        {
            get { return _buildingComponents; }
            set { _buildingComponents = value; }
        }

        private ObservableCollection<InventoryItem> _groupedBuildingComponents;
        public ObservableCollection<InventoryItem> GroupedBuildingComponents
        {
            get { return _groupedBuildingComponents; }
            set { _groupedBuildingComponents = value; }
        }


        //public void BuildingComponentsChanged()
        //{
        //    OnPropertyChanged("BuildingInventory");
        //}

        //public IEnumerable<InventoryItem> PreviousBuildingComponents { get; set; }


        private IIfcClassification _selectedClassification;
        public IIfcClassification SelectedClassification
        {
            get => _selectedClassification;
            set
            {
                _selectedClassification = value;
                OnPropertyChanged();
            }
        }


        private IPersistEntity _selectedElementClass;
        public IPersistEntity SelectedElementClass
        {
            get => _selectedElementClass;
            set
            {
                _selectedElementClass = value;
                OnPropertyChanged();
            }
        }


        private IIfcGroup _selectedGroup;
        public IIfcGroup SelectedGroup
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


        private StructuralAnalysisModel _structuralAnalysisModel;
        public StructuralAnalysisModel StructuralAnalysisModel
        {
            get { return _structuralAnalysisModel; }
            set
            {
                _structuralAnalysisModel = value;
                OnPropertyChanged();
            }
        }

        // This is temporary
        private OpenSeesResults _openSeesResults;
        public OpenSeesResults OpenSeesResults
        {
            get { return _openSeesResults; }
            set { _openSeesResults = value; OnPropertyChanged(); }
        }

        // This is temporary
        private ObservableCollection<PerformanceGroup> _performanceGroups;

        public ObservableCollection<PerformanceGroup> PerformanceGroups
        {
            get { return _performanceGroups; }
            set { _performanceGroups = value; }
        }





        #endregion

        #region COMMANDS

        //public ComputeInventoryCommand  SelectClassificationCommand { get; set; }
        public ICommand SelectClassificationCommand
            => new RelayCommand(async obj => await GetModelInventoryAsync(),
                                      obj => obj is IIfcClassification);

        //public SelectGroupCommand SelectGroupCommand { get; set; }
        public ICommand SelectGroupCommand
            => new RelayCommand(obj => SelectElementsFromSelectedGroup(),
                                obj => obj is IIfcGroup);

        //public HideGroupCommand HideGroupCommand { get; set; }
        public ICommand HideGroupCommand
            => new RelayCommand(obj => HideElementsFromSelectedGroup(),
                                obj => obj is IIfcGroup);

        public ICommand IsolateGroupCommand
            => new RelayCommand(obj => IsolateElementsFromSelectedGroup(),
                                obj => obj is IIfcGroup);

        public ICommand GroupInventoryByStoreyAndClassificationCommand
            => new RelayCommand(obj => CreateGroupedInventory(false),
                                buildingComponents => buildingComponents is not null);

        public ICommand ComputeGroupedInventoryCommand
            => new RelayCommand(obj => CreateGroupedInventory(),
                                obj => BuildingComponents is not null);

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

        public ICommand AddStructuralAnalysisModelCommand
            => new RelayCommand(obj => AddStructuralAnalysisModel(),
                                obj => obj is IfcStore);

        public ICommand DisplayStructuralAnalysisNodeTagsCommand
            => new RelayCommand(obj => AddStructuralAnalysisNodeTags(),
                                obj => obj is StructuralAnalysisModel);

        public ICommand ComputeDistanceFromAnalysisNodesCommand
            => new RelayCommand(obj => ComputeDistanceFromNodes(),
                                obj => obj is IEnumerable<InventoryItem>);

        public ICommand AssignCommonPGNumberCommand
            => new RelayCommand(obj => AssignCommonPGNumber(),
                                obj => obj is IEnumerable<InventoryItem>);

        //public LoadModelCommand LoadModelCommand => new(this);
        public ICommand LoadModelCommand
            => new RelayCommand(obj => LoadModel(), obj => true);

        public InventoryGridSelectionToVMSelectionCommand DataGridSelectionToVMCommand => new(this);
        public SaveInventoryToCsvCommand SaveInventoryToCsvCommand => new(this);
        //public RectangleSelectionCommand RectangleSelectionCommand { get; set; }
        public ICommand LoadOpenSeesResultsCommand
            => new RelayCommand(obj => LoadOpenSeesResults(), obj => true);

        public ICommand CreatePerformanceGroupsCommand
            => new RelayCommand(obj => CreatePerformanceGroups(), obj => GroupedBuildingComponents.Count > 0);


        #endregion

        #region CONSTRUCTOR
        public InventoryCreatorViewModel()
        {
            FilePath = "Ifc file path.";
            ModelOverview = new IfcModelOverview();
            BuildingComponents = new ObservableCollection<InventoryItem>();
            GroupedBuildingComponents = new ObservableCollection<InventoryItem>();
            SelectedInventoryItems = new ObservableCollection<InventoryItem>();
            PerformanceGroups = new ObservableCollection<PerformanceGroup>();
            UpdatingGUI = false;
        }



        #endregion

        #region METHODS

        public void UpdateComponents()
        {
            BuildingComponents.Clear();
            GroupedBuildingComponents.Clear();
            foreach (var item in BuildingInventory.BuildingComponents!)
            {
                BuildingComponents.Add(item);
            }
            if (BuildingInventory.GroupedBuildingComponents is not null)
            {
                foreach (var item in BuildingInventory.GroupedBuildingComponents!)
                {
                    GroupedBuildingComponents.Add(item);
                }
            }
        }

        public void AssignCommonPGNumber()
        {
            ShowSelectedItemsOnInventory();
            var items = SelectedInventoryItems.ToList();
            var newItems = Inventory.ApplyUniformPG(SelectedInventoryItems);
            foreach (var item in items)
            {
                BuildingInventory.BuildingComponents!.Remove(item);
            }
            foreach (var item in newItems)
            {
                BuildingInventory.BuildingComponents!.Add(item);
            }
            OnPropertyChanged("BuildingInventory");
            UpdateComponents();
        }

        public void CreateGroupedInventory(bool groupByPerformanceGroup = true)
        {
            Inventory.InventoryGroupCriteria criterion =
                groupByPerformanceGroup
                ? Inventory.InventoryGroupCriteria.ByPerformanceGroup
                : Inventory.InventoryGroupCriteria.ByStoreyAndClassification;
            
            BuildingInventory.CreateGroupedComponents(criterion);
            UpdateComponents();
            OnPropertyChanged("BuildingInventory");
        }

        public void CreateGroupedInventory()
        {
            Inventory.InventoryGroupCriteria criterion = SelectedInventoryGroupingCriterion switch
            {
                nameof(Inventory.InventoryGroupCriteria.ByPerformanceGroup) => Inventory.InventoryGroupCriteria.ByPerformanceGroup,
                nameof(Inventory.InventoryGroupCriteria.ByStoreyAndClassification) => Inventory.InventoryGroupCriteria.ByStoreyAndClassification,
                _ => Inventory.InventoryGroupCriteria.None
            };                

            BuildingInventory.CreateGroupedComponents(criterion);
            UpdateComponents();
            OnPropertyChanged("BuildingInventory");
        }

        public void ShowSelectedItemOnInventory()
        {
            if (SelectedItem is IIfcElement selectedElement)
            {
                if (SelectedInventoryItem != null)
                {
                    if (SelectedInventoryItem.GlobalId != selectedElement.GlobalId)
                    {
                        SelectedInventoryItem = BuildingInventory.BuildingComponents!
                                                   .Where(i => i.GlobalId == selectedElement.GlobalId)
                                                   .FirstOrDefault()!;
                    }
                }
                else
                {
                    SelectedInventoryItem = BuildingInventory.BuildingComponents!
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
        
        public async Task GetModelOverviewAsync()
        {
            if (_filePath != null)
            {
                //The instruction below is recommended by the Xbim Team for performance,
                //but in here it caused the process to take longer, and for the Clinic MEP _model
                //besides taking too long, it caused an error about different threads using the same object

                //IfcStore.ModelProviderFactory.UseHeuristicModelProvider();

                var model = IfcStore.Open(_filePath);
                //Creating the mesh geometry (in XbimXplorer this is done in a try-catch...)
                var context = new Xbim3DModelContext(model);
                context.CreateContext();
                //Only after creating the geometry we assign the _model so the DrawingControl3D will render it
                //(changes to the _model object don't reflect as property changes for the control)
                Model = model;
                ModelOverview = await ComputeModelOverviewAsync();
            }
        }
        async Task<IfcModelOverview> ComputeModelOverviewAsync()
        {
            return await Task.Run(() => new IfcModelOverview(Model));
        }

        public async Task GetModelInventoryAsync(IProgress<int>? inventoryProgress = null)
        {
            //BuildingInventory = null;
            Stopwatch timer = new();
            timer.Start();
            BuildingInventory = await ComputeModelInventoryAsync();
            timer.Stop();
            UpdateComponents();
            InventoryComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();
        }
        async Task<Inventory> ComputeModelInventoryAsync(IProgress<int>? inventoryProgress = null)
        {
            return await InventoryFunctions.GenerateInventoryFromModelAsync(
                Model, SelectedClassification.Name.ToString(), DoAllFromGeom, ExcludedIfcTypes);
        }

        public void AddBuildingStoreysAlias(IEnumerable<StoreyAlias> storeyAlias)
        {
            var storeys = Model.Instances.OfType<IIfcBuildingStorey>();

            if (storeyAlias is not null)
            {
                BuildingInventory.BuildingStoreyAliases = new List<StoreyAlias>(storeyAlias);
            }
            else
            {
                BuildingInventory.BuildingStoreyAliases = new List<StoreyAlias>(Inventory.IfcStoreysToInt(storeys));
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
            UpdateComponents();
            OnPropertyChanged("BuildingInventory");
        }

        public async void LoadModel()
        {
            ClearModel();
            // Configure open file dialog box
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = "Model", // Default file name
                DefaultExt = ".ifc", // Default file extension
                Filter = "Ifc files (.ifc)|*.ifc" // Filter files by extension
            };

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                FilePath = dialog.FileName;
                await GetModelOverviewAsync();
            }
        }
        
        public void CloseModel()
        {
            Model?.Dispose();
        }

        public void ClearModel()
        {
            CloseModel();
            //Model = null;
            ModelOverview = null;
            BuildingInventory = null;
            BuildingComponents.Clear();
            GroupedBuildingComponents.Clear();
            SelectedClassification = null;
            InventoryComputationTime = string.Empty;
        }

        #region Selection Methods

        #region Basic Selection Methods
        //The following two methods use logic copied from XbimXplorer
        public void HideEntities(IEnumerable<IPersistEntity> entities)
        {
            if (entities != null)
            {
                if (DrawingControl.HiddenInstances != null)
                {
                    IEnumerable<IPersistEntity> singleEntities = DrawingControl.HiddenInstances
                                                                .Concat(entities)
                                                                .GroupBy(e => (e as IIfcElement).GlobalId)
                                                                .Select(g => g.FirstOrDefault())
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

        public void IsolateEntities(IEnumerable<IPersistEntity> entities)
        {
            if (entities != null)
            {
                if (DrawingControl.IsolateInstances != null)
                {
                    IEnumerable<IPersistEntity> singleEntities = DrawingControl.IsolateInstances
                                                                .Concat(entities)
                                                                .GroupBy(e => (e as IIfcElement).GlobalId)
                                                                .Select(g => g.FirstOrDefault())
                                                                .ToList()
                                                                .AsParallel();
                    //DrawingControl.IsolateInstances = new List<IPersistEntity>(singleEntities);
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

        public void SelectGeometry3DFromElements(IEnumerable<IPersistEntity> entities)
        {
            if (entities != null)
            {
                var selected = new EntitySelection();
                selected.SetRange(entities);
                DrawingControl.SelectedEntity = entities.FirstOrDefault(); //Trick to make possible to unselect all the components after clicking in a blank area
                DrawingControl.Selection = selected;
            }
        }

        #endregion

        public IEnumerable<IIfcElement> GetClassifiedElementsBySelectedClassification()
        {
            var element = SelectedItem as IIfcElement;
            return SelectedClassification is not null
                    ? GetClassifiedElements(Model, element, SelectedClassification.Name.ToString())
                    : null;
        }

        public static IEnumerable<IIfcElement> GetClassifiedElements(IfcStore model, IIfcElement element, string classificationTag)
        {
            string elementCode = InventoryFunctions.ElementClassificationFacet(element, classificationTag);

            return elementCode != null
                    ? model.Instances.OfType<IIfcRelAssociatesClassification>()
                                     .Where(r => InventoryFunctions.AssociatesThisClassificationCode(r, classificationTag, elementCode))
                                     .SelectMany(r => r.RelatedObjects)
                                     .Select(r => r as IIfcElement)
                    : null;
        }
                
        public IEnumerable<IIfcElement> SelectClassifiedElements()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            return GetClassifiedElementsBySelectedClassification();
        }

        public IEnumerable<IIfcElement> GetElementsInElementSameGroup()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            IIfcRelAssignsToGroup assignsTosystem = (SelectedItem as IIfcElement).HasAssignments.OfType<IIfcRelAssignsToGroup>().FirstOrDefault();
            return assignsTosystem != null ? assignsTosystem.RelatedObjects.OfType<IIfcElement>() : null;
        }

        public IEnumerable<IIfcElement> GetElementsFromSelectedGroup()
        {
            return SelectedGroup?.IsGroupedBy.FirstOrDefault().RelatedObjects.OfType<IIfcElement>();
        }

        public void SelectElementsFromSelectedGroup()
        {
            if (SelectedGroup != null)
            {
                var elementsFromGroup = GetElementsFromSelectedGroup();
                SelectGeometry3DFromElements(elementsFromGroup);
            }
        }

        public void HideElementsFromSelectedGroup()
        {
            if (SelectedGroup != null)
            {
                HideEntities(GetElementsFromSelectedGroup());
            }
        }

        public void IsolateElementsFromSelectedGroup()
        {
            if (SelectedGroup != null)
            {
                var elementsFromGroup = GetElementsFromSelectedGroup();
                IsolateEntities(elementsFromGroup);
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
            var relatedElements = relations.SelectMany(r => r.RelatedObjects);
            return Model.Instances.OfType<IIfcElement>().Where(e => !relatedElements.Contains(e));
        }

        public IEnumerable<IIfcElement> SelectAllElementsInOtherStoreys()
        {
            SelectedItem = DrawingControl.SelectedEntity;
            return HelperContainers.GetAllElementsInOtherStoreys(Model, SelectedItem as IIfcElement);
        }
        #endregion

        #endregion

        //Experimenting
        public void LoadOpenSeesResults()
        {
            OpenSeesResults = new OpenSeesResults();
        }

        public void CreatePerformanceGroups()
        {
            PerformanceGroups.Clear();            
            var pgs = PactInputGen.InventoryToPG(GroupedBuildingComponents);            
            foreach ( var pg in pgs )
            {
                PerformanceGroups.Add(pg);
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

        private readonly string NODESFILE = @"C:\\Users\\Joaquin\\Dropbox\\BuildingProjects\\FEMAP58_Test_2\\Nodes.csv";
        private readonly string ELEMENTSFILE = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\\Elements.csv";

        public void AddStructuralAnalysisNodeTags()
        {
            if (StructuralAnalysisModel is not null)
            {
                var textStyle = new TextOverlayStyle();
                var nodeNumberOverlay = StructuralAnalysisModel.Nodes.Select(n =>
                    new TextOverlay($"{n.NodeNumber}", new XbimPoint3D(n.X, n.Y, n.Z), textStyle));

                foreach (var text in nodeNumberOverlay)
                {
                    DrawingControl.AddTextOverlay(text);
                }
            }
        }

        public void AddStructuralAnalysisModel()
        {
            var modelReader = new ModelCsvReader(NODESFILE, ELEMENTSFILE);
            var structuralAnalysisModel = modelReader.ReadModelFromCsv();
            //Offset between the IFC models and the analysis _model in S-FRAME
            double offsetX = -51.9;
            double offsetY = 0;
            double offsetZ = -0.6;
            structuralAnalysisModel.Translate(offsetX, offsetY, offsetZ);

            StructuralAnalysisModel = structuralAnalysisModel;

            var points = structuralAnalysisModel.Nodes.ToDictionary(n => n.NodeNumber, n => new Point3D(n.X, n.Y, n.Z));

            MeshBuilder nodesMeshBuilder = new();
            MeshBuilder linesMeshBuilder = new();

            double nodeSide = 0.3;
            double lineDiam = 0.2;
            int lineThetaDiv = 18;
            foreach (var point in points.Keys)
            {
                nodesMeshBuilder.AddBox(points[point], nodeSide, nodeSide, nodeSide);
            }

            foreach (var line in structuralAnalysisModel.LineElements)
            {
                int endI = line.EndI;
                int endJ = line.EndJ;
                if ((points.TryGetValue(endI, out var endIpoint)) && (points.TryGetValue(endJ, out var endJpoint)))
                {
                    linesMeshBuilder.AddCylinder(endIpoint, endJpoint, lineDiam, lineThetaDiv);
                }
                
            }

            ModelVisual3D nodesMvisual = new();
            ModelVisual3D linesMvisual = new();
            MeshGeometry3D nodesMeshGeometry = nodesMeshBuilder.ToMesh();
            MeshGeometry3D linesMeshGeometry = linesMeshBuilder.ToMesh();

            DiffuseMaterial linesMat = new()
            {
                Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 0, 255))
            };

            DiffuseMaterial nodesMat = new()
            {
                Brush = new SolidColorBrush(System.Windows.Media.Colors.Yellow)
            };

            XbimPoint3D graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            Transform3D transform = new TranslateTransform3D(-graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z);

            GeometryModel3D nodesGeom = new()
            {
                Material = nodesMat,
                Transform = transform,
                Geometry = nodesMeshGeometry
            };

            GeometryModel3D linesGeom = new()
            {
                Material = linesMat,
                Transform = transform,
                Geometry = linesMeshGeometry
            };

            nodesMvisual.Content = nodesGeom;
            linesMvisual.Content = linesGeom;
            DrawingControl.OpaquesVisual3D.Children.Add(nodesMvisual);
            DrawingControl.OpaquesVisual3D.Children.Add(linesMvisual);
            
        }

        public void ComputeDistanceFromNodes()
        {
            //TODO: check my calculations agains what's obtained from unions of bounding boxes.
            //TODO: gather inventories from different models in one place
            //TODO: serialization for PACT

            BuildingInventory.BuildingComponents = new List<InventoryItem>(
                AddClosesNodeNumber(BuildingInventory.BuildingComponents!, StructuralAnalysisModel!));

            BuildingInventory.GroupedBuildingComponents = new List<InventoryItem>(
                AddClosesNodeNumber(BuildingInventory.GroupedBuildingComponents!, StructuralAnalysisModel!));
            UpdateComponents();
        }

        private static Func<Node, bool> FilterNodesHigherThanItem(double zcoord) => node => node.Z >= zcoord;

        public static IEnumerable<InventoryItem> AddClosesNodeNumber(IEnumerable<InventoryItem> items, StructuralAnalysisModel structModel)
        {
            IEnumerable<InventoryItem> newItems = items.ToArray();
            foreach (InventoryItem item in newItems)
            {
                item.NodeNumber = GetItemClosestNodeNumber(item, structModel, FilterNodesHigherThanItem(item.Zcoord));
            }
            return newItems;
        }

        private static int GetItemClosestNodeNumber(InventoryItem item, StructuralAnalysisModel structModel, Func<Node, bool> nodeFilter)
        {
            Dictionary<int, double> distance = ItemDistanceToNodesDict(item, structModel, nodeFilter);
            if (distance is not null && distance.Values.Count > 0)
            {
                double minDistance = distance.Values.Min();
                return distance.FirstOrDefault(nodeNumb => nodeNumb.Value == minDistance).Key;
            }
            else
            {
                return int.MinValue;
            }
        }

        private static Dictionary<int, double> ItemDistanceToNodesDict(InventoryItem item, StructuralAnalysisModel structModel, Func<Node, bool> nodeFilter)
            => structModel.Nodes.Where(nodeFilter)
                                .ToDictionary(n => n.NodeNumber, n => ItemNodeDistance(item, n));

        private static double ItemNodeDistance(InventoryItem item, Node node)
            => Math.Sqrt(Math.Pow(item.Xcoord - node.X, 2) +
                         Math.Pow(item.Ycoord - node.Y, 2) +
                         Math.Pow(item.Zcoord - node.Z, 2));
    }
}
