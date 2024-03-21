using InventoryCreator.PerformanceModel.InventoryClasses;
using InventoryCreator.ViewModel;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Xbim.Common;
using Xbim.Ifc4.Interfaces;
using Xbim.Presentation;
//using Xbim.Ifc.ViewModels;

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for InventoryTableControl.xaml
    /// </summary>
    public partial class InventoryTableControl : UserControl
    {
        public DataGrid ChildGrid
        {
            get { return inventoryDataGrid; }
        }


        //public Inventory BuildingInventory
        //{
        //    get { return (Inventory)GetValue(BuildingInventoryProperty); }
        //    set { SetValue(BuildingInventoryProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for BuildingInventory.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty BuildingInventoryProperty =
        //    DependencyProperty.Register("BuildingInventory", typeof(Inventory), typeof(InventoryTableControl), new PropertyMetadata(null));


        public IEnumerable<InventoryItem> BuildingComponents
        {
            get { return (IEnumerable<InventoryItem>)GetValue(BuildingComponentsProperty); }
            set { SetValue(BuildingComponentsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty BuildingComponentsProperty =
            DependencyProperty.Register("BuildingComponents", typeof(IEnumerable<InventoryItem>), typeof(InventoryTableControl), new PropertyMetadata(null));




        public IPersistEntity SelectedEntity
        {
            get { return (IPersistEntity)GetValue(SelectedEntityProperty); }
            set { SetValue(SelectedEntityProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedEntity.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedEntityProperty =
            DependencyProperty.Register("SelectedEntity", typeof(IPersistEntity), typeof(InventoryTableControl), new PropertyMetadata(null));



        public InventoryItem SelectedInventoryItem
        {
            get { return (InventoryItem)GetValue(SelectedInventoryItemProperty); }
            set { SetValue(SelectedInventoryItemProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedInventoryItemProperty =
            DependencyProperty.Register("SelectedInventoryItem", typeof(InventoryItem), typeof(InventoryTableControl), new PropertyMetadata(OnSelectedInventoryItemChanged));

        private static void OnSelectedInventoryItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var table = d as InventoryTableControl;

            if (table!.DataContext is InventoryCreatorVM vm && e.NewValue is InventoryItem newItem && newItem.GlobalId is not null)
            {
                vm.SelectedItem = vm.Model.Instances.OfType<IIfcElement>()
                                                    .Where(i => i.GlobalId == newItem.GlobalId)
                                                    .FirstOrDefault()!;
                //table.inventoryDataGrid.ScrollIntoView(table.SelectedInventoryItem);
            }
        }



        public ObservableCollection<InventoryItem> SelectedInventoryItems
        {
            get { return (ObservableCollection<InventoryItem>)GetValue(SelectedInventoryItemsProperty); }
            set { SetValue(SelectedInventoryItemsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedInventoryItemsProperty =
            DependencyProperty.Register("SelectedInventoryItems",
                                        typeof(ObservableCollection<InventoryItem>),
                                        typeof(InventoryTableControl), 
                                        new PropertyMetadata(OnSelectedInventoryItemsChanged));

        private static void OnSelectedInventoryItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var table = d as InventoryTableControl;

            if (table!.DataContext is InventoryCreatorVM vm && e.NewValue is InventoryItem newItem)
            {
                vm.SelectedItems.Add(vm.Model.Instances
                                                .OfType<IIfcElement>()
                                                .Where(i => i.GlobalId == newItem.GlobalId)
                                                .FirstOrDefault());
                vm.SelectedItems = vm.SelectedItems;
                //table.inventoryDataGrid.ScrollIntoView(table.SelectedInventoryItem);
            }
        }

        public InventoryTableControl()
        {
            InitializeComponent();
        }

        private void DataGridSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           if (sender is DataGrid table && e.AddedItems.Count > 0)
           {
                var tableSelection = table.SelectedItems;
                if (table.DataContext is InventoryCreatorVM vm && vm.BuildingComponents.Any() && tableSelection != null && !vm.UpdatingGUI)
                {
                    var selection = new EntitySelection();
                    if (SelectedInventoryItems != null)
                    {
                        vm.SelectedInventoryItems.Clear();
                    }
                        
                    foreach (InventoryItem item in tableSelection)
                    {
                        selection.Add(vm.Model.Instances
                                                    .OfType<IIfcElement>()
                                                    .Where(i => i.GlobalId == item.GlobalId)
                                                    .FirstOrDefault());
                        vm.SelectedInventoryItems.Add(item);
                    }

                    if (selection != null)
                    {
                        vm.SelectedItems = selection;
                        //vm.SelectedInventoryItems.Clear();
                        //vm.SelectedInventoryItems = new ObservableCollection<InventoryItem>(tableSelection);
                    }
                }
           }
        }

        //private void DataGridSelectionChanged(object sender, MouseButtonEventArgs e)
        //{
        //    if (sender is DataGrid table)
        //    {
        //        var tableSelection = table.SelectedItems;
        //        if (table.DataContext is InventoryCreatorViewModel vm && tableSelection != null)
        //        {
        //            var selection = new EntitySelection();
        //            vm.SelectedInventoryItems.Clear();
        //            foreach (InventoryItem item in tableSelection)
        //            {
        //                selection.Add(vm.Model.Instances
        //                                            .OfType<IIfcElement>()
        //                                            .Where(i => i.GlobalId == item.GlobalId)
        //                                            .FirstOrDefault());
        //                vm.SelectedInventoryItems.Add(item);
        //            }

        //            if (selection != null)
        //            {
        //                vm.SelectedItems = selection;
        //                //vm.SelectedInventoryItems.Clear();
        //                //vm.SelectedInventoryItems = new ObservableCollection<InventoryItem>(tableSelection);
        //            }
        //        }
        //    }
        //}
    }
}
