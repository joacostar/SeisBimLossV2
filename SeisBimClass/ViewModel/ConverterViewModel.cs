using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using OntologyMethods.Helpers;
using SeisBimClass.Model;
using SeisBimClass.Model.Utils;
using SeisBimClass.ViewModel.Commands;
using Serilog;
using VDS.RDF.Ontology;
using VDS.RDF.Parsing;
using Xbim.Ifc;
using Xbim.Ifc4.ExternalReferenceResource;
using Xbim.Ifc4.Interfaces;
using static OntologyMethods.Helpers.IfcOwlConverter;
using static OntologyMethods.Helpers.UserOptions;

namespace SeisBimClass.ViewModel
{
    public class ConverterViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #region Properties
        public ObservableCollection<string> BuildingModels { get; set; } = [];

        public ObservableCollection<string> EnrichedBuildingModels { get; set; } = [];

        public ObservableCollection<Uri> DicmMaterials { get; set; } = [];

        public ObservableCollection<ReferencedMaterial> ModelsUnreferencedMaterials { get; set; } = [];

        private bool _convertEnrichedModels = true;
        public bool ConvertEnrichedModels
        {
            get { return _convertEnrichedModels; }
            set
            {
                _convertEnrichedModels = value;
                OnPropertyChanged();
            }
        }

        private bool _modelsAreifcOWL = false;
        public bool ModelsAreIfcOwl
        {
            get { return _modelsAreifcOWL; }
            set
            {
                _modelsAreifcOWL = value;
                OnPropertyChanged();
            }
        }

        private string _selectedModel = "";
        public string SelectedModel
        {
            get { return _selectedModel; }
            set
            {
                _selectedModel = value;
                OnPropertyChanged();
                CurrentModel = value;
            }
        }


        private string? _baseUri;
        public string? BaseUri
        {
            get { return _baseUri; }
            set { _baseUri = value; }
        }

        private string _currentModel = "";
        public string CurrentModel
        {
            get { return _currentModel; }
            set
            {
                _currentModel = value;
                OnPropertyChanged();
            }
        }


        private double _elevationZero = 0.0;
        public double ElevationZero
        {
            get { return _elevationZero; }
            set
            {
                _elevationZero = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Constructor
        public ConverterViewModel()
        {
            
        }
        #endregion

        #region Methods
        public void ClearModels()
        {
            BuildingModels.Clear();
            SelectedModel = "";
        }

        public void ClearMaterials()
        {
            ModelsUnreferencedMaterials.Clear();
            DicmMaterials.Clear();
        }

        public void ClearAll()
        {
            ClearModels();
            ClearMaterials();
        }
        public void GetModelsFromBcpProject()
        {
            //string filePath = @"C:\Users\Joaquin\Dropbox\BuildingProjects\2024 - Construcción Cesfam Coyhaique Con Sar Adosado\2_Modelos\all_models_2025-1-24_23.4.48\project.bcp";

            // Configure open file dialog box
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.FileName = "Document"; // Default file name
            dialog.DefaultExt = ".bcp"; // Default file extension
            dialog.Filter = "BimCollab projects (.bcp)|*.bcp"; // Filter files by extension

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                ModelsAreIfcOwl = false;
                // Open document
                string filePath = dialog.FileName;

                var models = BcpProject.GetModelsFromBcpProjectXml(filePath);
                BuildingModels.Clear();
                foreach (var model in models)
                {
                    string modelName = Path.GetFileName(model);
                    BuildingModels.Add(model);
                }
            }            
        }

        public void GetModels()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = "IFC Model", // Default file name
                DefaultExt = ".ifc", // Default file extension
                Filter = "IFC files (.ifc)|*.ifc", // Filter files by extension
                Multiselect = true
            };

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                ModelsAreIfcOwl = false;
                // Open document
                string[] filePaths = dialog.FileNames;

                BuildingModels.Clear();
                foreach (var model in filePaths)
                {
                    BuildingModels.Add(model);
                }
            }
        }

        public void GetIfcOwlModels()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = "ifcOWL Model", // Default file name
                DefaultExt = ".ttl", // Default file extension
                Filter = "ifcOWL files (.ttl)|*.ttl", // Filter files by extension
                Multiselect = true
            };

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                // Open document
                string[] filePaths = dialog.FileNames;

                BuildingModels.Clear();
                foreach (var model in filePaths)
                {
                    BuildingModels.Add(model);
                }
                ModelsAreIfcOwl = true;
            }
        }

        public void EnrichModels()
        {
            if (BuildingModels.Any())
            {
                EnrichedBuildingModels.Clear();

                List<Uri> dicmMaterials = GetDicmMaterials();

                foreach (Uri dicmMaterial in dicmMaterials)
                {
                    DicmMaterials.Add(dicmMaterial);
                }

                foreach (string modelPath in BuildingModels)
                {
                    var (EnrichedModelPath, UnreferencedMaterialLabels) = IfcModelUtils.EnrichIfcModel(modelPath, ElevationZero);

                    CurrentModel = EnrichedModelPath;
                    EnrichedBuildingModels.Add(EnrichedModelPath);

                    //Treatment of materials with undefined reference
                    List<int> unreferencedMaterials = UnreferencedMaterialLabels;

                    if (unreferencedMaterials.Any())
                    {
                        using (var model = IfcStore.Open(CurrentModel))
                        {
                            foreach (int unreferencedMaterial in unreferencedMaterials)
                            {
                                var mat = model.Instances.OfType<IIfcMaterial>()
                                                         .Where(m => m.EntityLabel == unreferencedMaterial)
                                                         .First();
                                if (mat is not null)
                                {
                                    ModelsUnreferencedMaterials.Add(new ReferencedMaterial
                                    {
                                        ModelName = Path.GetFileName(CurrentModel),
                                        ModelPath = CurrentModel,
                                        MaterialEntity = mat.ToString()!,
                                        MaterialEntityLabel = mat.EntityLabel,
                                        MaterialReference = new Uri(mat.HasExternalReferences.First().RelatingReference.Location!)
                                    });
                                }
                            }
                        }
                    }
                }
            }
        }

        public void PeekMaterials()
        {
            if (SelectedModel is not null & SelectedModel != "")
            {
                List<Uri> dicmMaterials = GetDicmMaterials();

                foreach (Uri dicmMaterial in dicmMaterials)
                {
                    DicmMaterials.Add(dicmMaterial);
                }

                using (var model = IfcStore.Open(SelectedModel))
                {
                    foreach (var mat in model.Instances.OfType<IIfcMaterial>())
                    {
                        ModelsUnreferencedMaterials.Add(new ReferencedMaterial
                        {
                            ModelName = Path.GetFileName(SelectedModel),
                            ModelPath = SelectedModel,
                            MaterialEntity = mat.ToString()!,
                            MaterialEntityLabel = mat.EntityLabel,
                            MaterialReference = mat.HasExternalReferences.Any() ? new Uri(mat.HasExternalReferences.First().RelatingReference.Location!) : new Uri("https://w3id.org/digitalconstruction/0.5/Materials/Subset#Undefined")
                        });
                    }
                }
            }
        }

        public void ReassignUserMaterialReferences()
        {
            if (ModelsUnreferencedMaterials.Count > 0)
            {
                foreach (var modelMats in ModelsUnreferencedMaterials.GroupBy(m => m.ModelPath))
                {
                    string modelPath = modelMats.Key;
                    Dictionary<int, Uri> entityLabels = modelMats.ToDictionary(m => m.MaterialEntityLabel,
                                                                               m => m.MaterialReference);

                    using (var model = IfcStore.Open(modelPath))
                    {
                        using (var txn = model.BeginTransaction("Assign user material references"))
                        {
                            foreach (int label in entityLabels.Keys)
                            {
                                var mat = model.Instances.OfType<IIfcMaterial>()
                                                         .Where(m => m.EntityLabel == label)
                                                         .First();
                                if (mat is not null)
                                {
                                    var currentUri = mat.HasExternalReferences.First().RelatingReference.Location;
                                    var userUri = entityLabels[label];
                                    if (userUri.ToString() != currentUri.ToString())
                                    {
                                        mat.HasExternalReferences.First().RelatingReference.Location
                                            = new IfcURIReference(userUri.ToString());
                                    }
                                }
                            }
                            txn.Commit();
                        }
                        model.SaveAs(modelPath);
                    }
                }
            }
        }

        public void ConvertModels()
        {
            List<string> buildings = new(ConvertEnrichedModels ? EnrichedBuildingModels : BuildingModels);

            if (buildings.Any())
            {
                Serilog.Core.Logger? appLog =
                new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.File(Path.Join(Path.GetDirectoryName(BuildingModels.First()), "appLog.txt"), rollingInterval: RollingInterval.Minute)
                    .CreateLogger();

                OntologyGraph ifc = new();
                FileLoader.Load(ifc, OntologyPath.Ifc4OntologyPath);

                OntologyGraph ifcLit = new();
                FileLoader.Load(ifcLit, OntologyPath.IfcLitOntologyPath);

                OntologyGraph ontoSd = new();
                FileLoader.Load(ontoSd, OntologyPath.SdOntologyPath);

                Dictionary<UserOption, Enum> userOptions = new()
                {
                    {UserOption.SeismicDesignCategory, SeismicDesignCategory.D },
                    {UserOption.PipingBracing, PipingBracing.VerticalAndLateral },
                    {UserOption.WallSupportType, WallSupportType.FixedFixed }
                };

                foreach (string modelPath in buildings)
                {
                    CurrentModel = modelPath;

                    ConvertReduceAddUserOptions(CurrentModel, ifcLit: ifcLit, ifc: ifc, ontoSd: ontoSd, baseUri: BaseUri, appLog: appLog, overwriteExisting: true, userOptions: userOptions);
                }
            }
        }

        public void ClassifyModels()
        {
            if (BuildingModels.Count > 0 & ModelsAreIfcOwl)
            {
                foreach (string model in BuildingModels)
                {
                    var classification = Classifier.Classify(model, returnMostSpecializedClass: true);

                    StringBuilder sb = new();
                    foreach (var (individual, (guid, codes)) in classification)
                    {
                        sb.AppendLine($"{individual}, {guid.ToString().Split("^^")[0]}, {codes.ListToString()}");
                    }
                    string? dir = Path.GetDirectoryName(model);
                    string modelName = Path.GetFileNameWithoutExtension(model);
                    string filePath = Path.Combine(dir, $"{modelName}_Classification.txt");
                    File.WriteAllText(filePath, sb.ToString());
                }
            }
        }

        public void AddClassifications()
        {
            if (BuildingModels.Any() & !ModelsAreIfcOwl)
            {
                var dialog = new Microsoft.Win32.OpenFileDialog
                {
                    FileName = "Classification file", // Default file name
                    DefaultExt = ".txt", // Default file extension
                    Filter = "classification files (.txt)|*.txt", // Filter files by extension
                    Multiselect = true
                };

                // Show open file dialog box
                bool? result = dialog.ShowDialog();

                // Process open file dialog box results
                if (result == true)
                {
                    // Open document
                    string[] filePaths = dialog.FileNames;

                    foreach (string model in BuildingModels)
                    {
                        foreach (string classificationFile in filePaths)
                        {
                            string modelName = Path.GetFileNameWithoutExtension(model);
                            if (classificationFile.Contains(modelName))
                            {
                                ClassificationReferencer.AddReferencesToIfcModel(model, classificationFile);
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region Commands
        public ICommand GetModelsFromBcpProjectCommand
            => new RelayCommandLocal(obj => GetModelsFromBcpProject(),
                                     obj => true);
        public ICommand GetModelsCommand
            => new RelayCommandLocal(obj => GetModels(),
                                     obj => true);
        public ICommand GetIfcOwlModelsCommand
            => new RelayCommandLocal(obj => GetIfcOwlModels(),
                                     obj => true);
        public ICommand EnrichModelsCommand
            => new RelayCommandLocal(obj => EnrichModels(),
                                     obj => BuildingModels.Any());
        public ICommand ConvertModelsCommand
            => new RelayCommandLocal(obj => ConvertModels(),
                                     obj => BuildingModels.Any());
        public ICommand ReassignUserReferencesCommand
            => new RelayCommandLocal(obj => ReassignUserMaterialReferences(),
                                     obj => BuildingModels.Any());
        public ICommand ClassifyModelsCommand
            => new RelayCommandLocal(obj => ClassifyModels(),
                                     obj => ModelsAreIfcOwl);
        public ICommand AddClassificationsModelsCommand
            => new RelayCommandLocal(obj => AddClassifications(),
                                     obj => !ModelsAreIfcOwl);
        public ICommand ClearAllCommand
            => new RelayCommandLocal(obj => ClearAll(),
                                     obj => true);
        public ICommand ClearMaterialsCommand
            => new RelayCommandLocal(obj => ClearMaterials(),
                                     obj => true);
        public ICommand PeekMaterialsCommand
            => new RelayCommandLocal(obj =>  PeekMaterials(),
                                     obj => SelectedModel != "");

        #endregion
    }
}
