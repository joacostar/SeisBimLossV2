using InventoryCreator.PerformanceModel;
using InventoryCreator.PerformanceModel.InventoryClasses;
using InventoryCreator.PerformanceModel.StructuralAnalysis;
using InventoryCreator.View;
using InventoryCreator.ViewModel.Commands;
using InventoryCreator.ViewModel.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InventoryCreator.ViewModel
{
    public class MasterInventoryViewModel : INotifyPropertyChanged
    {
        #region Properties

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public StructuralAnalysisModel? StructuralAnalysisModel { get; set; }
        public MasterInventory MasterInventory { get; set; }
        public ObservableCollection<Inventory> Inventories { get; set; }
        public ObservableCollection<InventoryItem> InventoryItems { get; set; }

        public InventoryCreatorWindowGridSplit? InventoryCreatorWindow { get; set; }

        private InventoryCreatorVM _inventoryCreatorViewModel;

        public InventoryCreatorVM InventoryCreatorViewModel
        {
            get { return _inventoryCreatorViewModel; }
            set
            {
                _inventoryCreatorViewModel = value;
                OnPropertyChanged();
            }
        }


        //private Inventory _currentInventoryInInventoryCreator;

        //public Inventory CurrentInventoryInInventoryCreator
        //{
        //    get { return _currentInventoryInInventoryCreator; }
        //    set
        //    {
        //        _currentInventoryInInventoryCreator = value;
        //        OnPropertyChanged();
        //    }
        //}


        private Inventory? _selectedInventory;
        public Inventory? SelectedInventory
        {
            get { return _selectedInventory; }
            set
            {
                _selectedInventory = value;
                OnPropertyChanged();
                GetInventoryItems();
            }
        }

        #endregion

        #region Commands

        public ICommand CreateNewProjectCommand
            => new RelayCommandLocal(obj => CreateNewProject(), obj => true);

        public ICommand CreateNewInventoryFromIfcCommand
            => new RelayCommandLocal(obj => CreateNewInventoryFromIfc(), obj => true);

        public ICommand GetNewInventoryFromIfcCommand
            => new RelayCommandLocal(obj => GetInventoryFromIfc(), obj => obj is Inventory); //change to obj => obj is Inventory
        #endregion

        #region Methods
        public MasterInventoryViewModel()
        {
            MasterInventory = new();
            Inventories = new ObservableCollection<Inventory>();
            InventoryItems = new ObservableCollection<InventoryItem>();
        }

        public void CreateNewProject()
        {
            //MasterInventory = new MasterInventory();
            //DatabaseHelper.Insert(MasterInventory);
        }

        public void CreateNewInventoryFromIfc()
        {
            InventoryCreatorWindow = new InventoryCreatorWindowGridSplit();
            InventoryCreatorWindow.Show();
            InventoryCreatorViewModel = InventoryCreatorWindow.InventoryCreatorVM;
        }

        public void GetInventoryFromIfc()
        {
            if (InventoryCreatorWindow is not null)
            {
                //Binding inventoryCrossWindowBinding = new Binding()
                //CurrentInventoryInInventoryCreator = InventoryCreatorWindow.InventoryCreatorVM.BuildingInventory;
                AddIfcInventory(InventoryCreatorWindow.InventoryCreatorVM.BuildingInventory);
                //AddIfcInventory(CurrentInventoryInInventoryCreator);
            }
        }
        public void AddIfcInventory(Inventory inventory)
        {
            MasterInventory.AddInventory(inventory);
            Inventories.Add(inventory);
            SelectedInventory = Inventories.Last();
            GetInventoryItems();
            //DatabaseHelper.Insert(inventory);
            //DatabaseHelper.Update(MasterInventory);
        }
        private void GetInventoryItems()
        {
            InventoryItems.Clear();
            foreach (InventoryItem item in SelectedInventory!.BuildingComponents!)
            {
                InventoryItems.Add(item);
            }
        }
        #endregion
    }
}
