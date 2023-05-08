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

namespace InventoryCreator.ViewModel
{
    public class InventoryCreatorViewModel : INotifyPropertyChanged
    {

        #region PROPERTIES

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool updatingUI;
        public bool UpdatingUI
        {
            get { return updatingUI; }
            set
            {
                updatingUI = value;
                OnPropertyChanged();
            }
        }

        public bool DoAllFromGeom { get; set; }
        
        public string filePath;
        public string FilePath
        {
            get { return filePath; }
            set
            {
                filePath = value;
                OnPropertyChanged();
            }
        }

        private IfcStore model;
        public IfcStore Model
        {
            get { return model; }
            set
            {
                model = value;
                OnPropertyChanged();
                ModelOverview = model is IfcStore
                                ? new IfcModelOverview(model)
                                : null;
            }
        }

        public DrawingControl3D DrawingControl { get; set; }

        private string inventoryComputationTime;
        public string InventoryComputationTime
        {
            get { return inventoryComputationTime; }
            set
            {
                inventoryComputationTime = value;
                OnPropertyChanged();
            }
        }

        private IPersistEntity selectedItem;
        public IPersistEntity SelectedItem
        {
            get { return selectedItem; }
            set
            {
                selectedItem = value;
                OnPropertyChanged();
                //OnSelectedItemChanged();
            }
        }

        private EntitySelection selectedItems;
        public EntitySelection SelectedItems
        {
            get { return selectedItems; }
            set
            {
                selectedItems = value;
                SelectedItemsNumber = selectedItems.ToList().Count();
                OnPropertyChanged();
            }
        }

        private InventoryItem selectedInventoryItem;
        public InventoryItem SelectedInventoryItem
        {
            get { return selectedInventoryItem; }
            set
            {
                selectedInventoryItem = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<InventoryItem> selectedInventoryItems;
        public ObservableCollection<InventoryItem> SelectedInventoryItems
        {
            get { return selectedInventoryItems; }
            set
            {
                selectedInventoryItems = value;
                SelectedInventoryItemsNumber = selectedInventoryItems.ToList().Count();
                OnPropertyChanged();
            }
        }

        public List<Type> ExcludedIfcTypes
            => new List<Type>
                {
                    typeof(Xbim.Ifc2x3.ProductExtension.IfcOpeningElement),
                    typeof(Xbim.Ifc4.ProductExtension.IfcOpeningElement)
                };

        private IfcModelOverview modelOverview;
        public IfcModelOverview ModelOverview
        {
            get { return modelOverview; }
            set
            {
                modelOverview = value;
                OnPropertyChanged();
            }
        }

        private Inventory buildingInventory;
        public Inventory BuildingInventory
        {
            get { return buildingInventory; }
            set
            {
                buildingInventory = value;
                OnPropertyChanged();
            }
        }
        public void BuildingComponentsChanged()
        {
            OnPropertyChanged("BuildingInventory");
        }

        //public IEnumerable<InventoryItem> PreviousBuildingComponents { get; set; }


        private IIfcClassification selectedClassification;
        public IIfcClassification SelectedClassification
        {
            get => selectedClassification;
            set
            {
                selectedClassification = value;
                OnPropertyChanged();
            }
        }

        private IPersistEntity selectedElementClass;
        public IPersistEntity SelectedElementClass
        {
            get => selectedElementClass;
            set
            {
                selectedElementClass = value;
                OnPropertyChanged();
            }
        }

        private IIfcGroup selectedGroup;

        public IIfcGroup SelectedGroup
        {
            get => selectedGroup;
            set
            {
                selectedGroup = value;
                OnPropertyChanged();
            }
        }


        private int selectedItemsNumber;
        public int SelectedItemsNumber
        {
            get { return selectedItemsNumber; }
            set
            {
                selectedItemsNumber = value;
                OnPropertyChanged();
            }
        }

        private int selectedInventoryItemsNumber;
        public int SelectedInventoryItemsNumber
        {
            get { return selectedInventoryItemsNumber; }
            set
            {
                selectedInventoryItemsNumber = value;
                OnPropertyChanged();
            }
        }

        public StructuralAnalysisModel StructuralAnalysisModel { get; set; }

        #endregion

        #region COMMANDS

        //public ComputeInventoryCommand  SelectClassificationCommand { get; set; }
        public ICommand SelectClassificationCommand
            => new RelayCommand(async obj => await this.GetModelInventoryAsync(),
                                      obj => obj is IIfcClassification);

        //public SelectGroupCommand SelectGroupCommand { get; set; }
        public ICommand SelectGroupCommand
            => new RelayCommand(obj => this.SelectElementsFromSelectedGroup(),
                                obj => obj is IIfcGroup);

        //public HideGroupCommand HideGroupCommand { get; set; }
        public ICommand HideGroupCommand
            => new RelayCommand(obj => this.HideElementsFromSelectedGroup(),
                                obj => obj is IIfcGroup);

        public ICommand IsolateGroupCommand
            => new RelayCommand(obj => this.IsolateElementsFromSelectedGroup(),
                                obj => obj is IIfcGroup);
        public LoadModelCommand LoadModelCommand { get; set; }
        public InventoryGridSelectionToVMSelectionCommand DataGridSelectionToVMCommand { get; set; }
        public SaveInventoryToCsvCommand SaveInventoryToCsvCommand { get; set; }
        public RectangleSelectionCommand RectangleSelectionCommand { get; set; }


        #endregion

        #region CONSTRUCTOR
        public InventoryCreatorViewModel()
        {
            FilePath = "Ifc file path.";
            ModelOverview = new IfcModelOverview();
            //SelectClassificationCommand = new ComputeInventoryCommand(this);
            //SelectGroupCommand = new SelectGroupCommand(this);
            //HideGroupCommand = new HideGroupCommand(this);
            LoadModelCommand = new LoadModelCommand(this);
            DataGridSelectionToVMCommand = new InventoryGridSelectionToVMSelectionCommand(this);
            SaveInventoryToCsvCommand = new SaveInventoryToCsvCommand(this);
            SelectedInventoryItems = new ObservableCollection<InventoryItem>();
            DoAllFromGeom = true;
            UpdatingUI = false;
            //ExcludedIfcTypes = new List<Type>
            //{
            //    typeof(Xbim.Ifc2x3.ProductExtension.IfcOpeningElement),
            //    typeof(Xbim.Ifc4.ProductExtension.IfcOpeningElement)
            //};
        }

        public InventoryCreatorViewModel(IfcStore model)
        {
            if (model != null)
            {
                Model = model;
                ModelOverview = new IfcModelOverview(model);
                //SelectClassificationCommand = new ComputeInventoryCommand(this);
                //SelectGroupCommand = new SelectGroupCommand(this);
                //HideGroupCommand = new HideGroupCommand(this);
                LoadModelCommand = new LoadModelCommand(this);
                DataGridSelectionToVMCommand = new InventoryGridSelectionToVMSelectionCommand(this);
                SaveInventoryToCsvCommand = new SaveInventoryToCsvCommand(this);
                SelectedInventoryItems = new ObservableCollection<InventoryItem>();
                DoAllFromGeom = true;
                UpdatingUI = false;
                //ExcludedIfcTypes = new List<Type>
                //{
                //    typeof(Xbim.Ifc2x3.ProductExtension.IfcOpeningElement),
                //    typeof(Xbim.Ifc4.ProductExtension.IfcOpeningElement)
                //};
            }
        }

        #endregion

        #region METHODS

        public void UseGroupedInventory(bool groupByPerformanceGroup = true)
        {
            if (groupByPerformanceGroup)
            {
                BuildingInventory.GroupComponentsByPerformanceGroup();
            }
            else
            {
                BuildingInventory.GroupComponentsByStoreyAndClassification();
            }
            
        }
        public void ShowSelectedItemOnInventory()
        {
            if (SelectedItem is IIfcElement selectedElement)
            {
                if (SelectedInventoryItem != null)
                {
                    if (SelectedInventoryItem.GlobalId != selectedElement.GlobalId)
                    {
                        SelectedInventoryItem = BuildingInventory.BuildingComponents
                                                   .Where(i => i.GlobalId == selectedElement.GlobalId)
                                                   .FirstOrDefault();
                    }
                }
                else
                {
                    SelectedInventoryItem = BuildingInventory.BuildingComponents
                                                .Where(i => i.GlobalId == selectedElement.GlobalId)
                                                .FirstOrDefault();
                }
                OnPropertyChanged(nameof(SelectedInventoryItem));
            }
        }

        public void ShowSelectedItemsOnInventory()
        {
            if (BuildingInventory != null)
            {
                if (SelectedItems is EntitySelection selectedItems)
                {
                    SelectedInventoryItems.Clear();
                    foreach (var item in selectedItems)
                    {
                        SelectedInventoryItems.Add(BuildingInventory.BuildingComponents
                                                        .Where(i => i.GlobalId == (item as IIfcElement).GlobalId)
                                                        .FirstOrDefault());
                    }
                    OnPropertyChanged(nameof(SelectedInventoryItems));
                }
            }
        }
        
        public async Task GetModelOverviewAsync()
        {
            if (filePath != null)
            {
                //The instruction below is recommended by the Xbim Team for performance,
                //but in here it caused the process to take longer, and for the Clinic MEP model
                //besides taking too long, it caused an error about different threads using the same object

                //IfcStore.ModelProviderFactory.UseHeuristicModelProvider();

                var model = IfcStore.Open(filePath);
                //Creating the mesh geometry (in XbimXplorer this is done in a try-catch...)
                var context = new Xbim3DModelContext(model);
                context.CreateContext();
                //Only after creating the geometry we assign the model so the DrawingControl3D will render it
                //(changes to the model object don't reflect as property changes for the control)
                Model = model;
                ModelOverview = await ComputeModelOverviewAsync();
            }
        }

        async Task<IfcModelOverview> ComputeModelOverviewAsync()
        {
            return await Task.Run(() => new IfcModelOverview(Model));
        }

        public async Task GetModelInventoryAsync(IProgress<int> inventoryProgress = null)
        {
            BuildingInventory = null;
            Stopwatch timer = new Stopwatch();
            timer.Start();
            BuildingInventory = await ComputeModelInventoryAsync();
            timer.Stop();
            InventoryComputationTime = (timer.ElapsedMilliseconds / 1000).ToString();
        }
        async Task<Inventory> ComputeModelInventoryAsync(IProgress<int> inventoryProgress = null)
        {
            return await InventoryFunctions.GenerateInventoryFromModelAsync(
                Model, SelectedClassification.Name.ToString(), DoAllFromGeom, ExcludedIfcTypes);
        }

        public void AddBuildingStoreysAlias(IEnumerable<StoreyAlias> storeyAlias)
        {
            var storeys = Model.Instances.OfType<IIfcBuildingStorey>();
            if (BuildingInventory.BuildingStoreyAliases == null)
            {
                BuildingInventory.BuildingStoreyAliases = new ObservableCollection<StoreyAlias>(Inventory.IfcStoreysToInt(storeys));
            }
            var oldInventory = BuildingInventory.BuildingComponents;
            foreach (var item in oldInventory)
            {
                string storeyName = item.ContainedIn;
                item.Storey = BuildingInventory.BuildingStoreyAliases
                                        .Where(s => s.IfcStoreyName == storeyName)
                                        .Select(s => s.StoreyNumber)
                                        .FirstOrDefault();
            }
        }
        public void CloseModel()
        {
            Model?.Dispose();
        }

        public void ClearModel()
        {
            CloseModel();
            Model = null;
            ModelOverview = null;
            BuildingInventory = null;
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
            return SelectedClassification != null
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
        public void ShowProjectOrigin()
        {
            double arrowLength = 1.5;
            double arrowHeadLength = 4; //Don't know what these units are, but 4 looks OK
            Point3D point = new Point3D(0, 0, 0);
            Point3D pointX = new Point3D(arrowLength, 0, 0);
            Point3D pointY = new Point3D(0, arrowLength, 0);
            Point3D pointZ = new Point3D(0, 0, arrowLength);

            MeshBuilder meshBuilder = new MeshBuilder();
            meshBuilder.AddBox(point, 0.15, 0.15, 0.15);
            meshBuilder.AddArrow(point, pointX, 0.1, arrowHeadLength);
            meshBuilder.AddArrow(point, pointY, 0.1, arrowHeadLength);
            meshBuilder.AddArrow(point, pointZ, 0.1, arrowHeadLength);


            ModelVisual3D mvisual = new ModelVisual3D();
            MeshGeometry3D meshGeometry = meshBuilder.ToMesh();
            
            DiffuseMaterial material = new DiffuseMaterial();
           
            material.Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));

            var graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            Transform3D transform = new TranslateTransform3D(-graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z);

            GeometryModel3D geom = new GeometryModel3D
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
        public void AddStructuralAnalysisModel()
        {
            var modelReader = new SAMReader(NODESFILE, ELEMENTSFILE);
            var structuralAnalysisModel = modelReader.ReadModelFromCsv();
            //Offset between the IFC models and the analysis model in S-FRAME
            double offsetX = -51.9;
            double offsetY = 0;
            double offsetZ = 0;
            structuralAnalysisModel.Transform(offsetX, offsetY, offsetZ);

            StructuralAnalysisModel = structuralAnalysisModel;

            var points = structuralAnalysisModel.Nodes.ToDictionary(n => n.NodeNumber, n => new Point3D(n.X, n.Y, n.Z));

            MeshBuilder nodesMeshBuilder = new MeshBuilder();
            MeshBuilder linesMeshBuilder = new MeshBuilder();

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

            ModelVisual3D nodesMvisual = new ModelVisual3D();
            ModelVisual3D linesMvisual = new ModelVisual3D();
            MeshGeometry3D nodesMeshGeometry = nodesMeshBuilder.ToMesh();
            MeshGeometry3D linesMeshGeometry = linesMeshBuilder.ToMesh();

            DiffuseMaterial linesMat = new DiffuseMaterial();
            DiffuseMaterial nodesMat = new DiffuseMaterial();
            
            linesMat.Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 0, 255));
            nodesMat.Brush = new SolidColorBrush(System.Windows.Media.Colors.Yellow);

            var graphicalOffset = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            Transform3D transform = new TranslateTransform3D(-graphicalOffset.X, -graphicalOffset.Y, -graphicalOffset.Z);

            GeometryModel3D nodesGeom = new GeometryModel3D
            {
                Material = nodesMat,
                Transform = transform,
                Geometry = nodesMeshGeometry
            };

            GeometryModel3D linesGeom = new GeometryModel3D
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
            //TODO: do this for a grouped inventory, check my calculations agains what's obtained from unions of bounding boxes.
            //TODO: gather inventories from different models in one place
            //TODO: serialization for PACT
            foreach (InventoryItem item in BuildingInventory.BuildingComponents)
            {
                double Z = item.Zcoord;
                Dictionary<int, double> distance = new Dictionary<int, double>();
                foreach (var node in StructuralAnalysisModel.Nodes.Where(n => n.Z >= Z))
                {
                    distance.Add(
                        node.NodeNumber,
                        Math.Sqrt(
                            Math.Pow(item.Xcoord - node.X, 2) +
                            Math.Pow(item.Ycoord - node.Y, 2) +
                            Math.Pow(Z - node.Z, 2)));
                }
                var min = distance.Values.Min();
                var minNode = distance.FirstOrDefault(nodeNumb => nodeNumb.Value == min).Key;
                item.NodeNumber = minNode;
            }
        }
    }
}
