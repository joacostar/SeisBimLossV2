using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using HelixToolkit.Wpf;
using InventoryCreator.PerformanceModel;
using InventoryCreator.ViewModel;
using Xbim.Common.Geometry;
using Xbim.Presentation;


namespace InventoryCreator.View
{
    /// <summary>
    /// Interaction logic for InventoryCreatorWindow.xaml
    /// </summary>
    public partial class InventoryCreatorWindowGridSplit : Window
    {
        public InventoryCreatorVM InventoryCreatorVM { get; set; }

        public InventoryCreatorWindowGridSplit()
        {
            InitializeComponent();
            InventoryCreatorVM = (InventoryCreatorVM)DataContext!;
            InventoryCreatorVM.DrawingControl = DrawingControl;
            //DrawingControl.ProgressPercentageReport = new Progress<int>(progress => InventoryCreatorVM.OpeningIfcProgressPercent = progress);
            //DrawingControl.DefaultLayerStyler.ProgressChanged += OnProgressChanged;
            //InventoryCreatorVM.ProgressPercentageReport = new Progress<int>(progress =>
            //{
            //    Application.Current.Dispatcher.Invoke(() =>
            //    {
            //        InventoryCreatorVM.OpeningIfcProgressPercent = progress;
            //    });

            //});
        }

            #region SELECTION



            private void HideSelected(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.HideEntities(DrawingControl.Selection);
        }

        private void IsolateSelected(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.IsolateEntities(DrawingControl.Selection);
        }

        private void ReloadModel(object sender, RoutedEventArgs e)
        {
            DrawingControl.IsolateInstances = null;
            DrawingControl.HiddenInstances = null;            
            DrawingControl.ReloadModel(DrawingControl3D.ModelRefreshOptions.ViewPreserveCameraPosition);            
        }

        private void SelectUnclassifiedElements(object sender, RoutedEventArgs e)
        {
            var unclassified = InventoryCreatorVM.GetUnclassifiedElements();
            InventoryCreatorVM.SelectGeometry3DFromElements(unclassified);
        }
        private void SelectByClassificationCode(object sender, RoutedEventArgs e)
        {
            var classifiedElements = InventoryCreatorVM.SelectClassifiedElements();
            InventoryCreatorVM.SelectGeometry3DFromElements(classifiedElements);
        }

        private void IsolateByClassificationCode(object sender, RoutedEventArgs e)
        {
            var classifiedElements = InventoryCreatorVM.SelectClassifiedElements();
            InventoryCreatorVM.IsolateEntities(classifiedElements);
        }

        //private void SelectByIfcEntity(object sender, RoutedEventArgs e)
        //{
        //    var elementsToSelect = InventoryCreatorVM.GetElementsOfSelectedIfcClass();
        //    InventoryCreatorVM.SelectGeometry3DFromElements(elementsToSelect);
        //}

        private void IsolateByIfcEntity(object sender, RoutedEventArgs e)
        {
            var elementsToSelect = InventoryCreatorVM.GetElementsOfSelectedIfcClass();
            InventoryCreatorVM.IsolateEntities(elementsToSelect);
        }

        //private void SelectByIfcType(object sender, RoutedEventArgs e)
        //{
        //    var elementsToSelect = InventoryCreatorVM.GetElementsOfSelectedIfcType();
        //    InventoryCreatorVM.SelectGeometry3DFromElements(elementsToSelect);
        //}

        private void IsolateByIfcType(object sender, RoutedEventArgs e)
        {
            var elementsToSelect = InventoryCreatorVM.GetElementsOfSelectedIfcType();
            InventoryCreatorVM.IsolateEntities(elementsToSelect);
        }

        private void SelectByIfcGroup(object sender, RoutedEventArgs e)
        {
            var selectedElements = InventoryCreatorVM.GetElementsInElementSameGroup();
            InventoryCreatorVM.SelectGeometry3DFromElements(selectedElements);
        }

        private void IsolateByIfcGroup(object sender, RoutedEventArgs e)
        {
            var classifiedElements = InventoryCreatorVM.GetElementsInElementSameGroup();
            InventoryCreatorVM.IsolateEntities(classifiedElements);
        }

        private void HideElementsInOtherStoreys(object sender, RoutedEventArgs e)
        {
            var elemensInOtherStoreys = InventoryCreatorVM.SelectAllElementsInOtherStoreys();
            InventoryCreatorVM.HideEntities(elemensInOtherStoreys);
        }



        #endregion


        private void ShowSelectedItemsOnInventoryGrid(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.UpdatingGUI = true;
            var dataGrid = inventoryTableControl.inventoryDataGrid;
            dataGrid.SelectedItems.Clear();

            InventoryCreatorVM.ShowSelectedItemsOnInventory();

            foreach (InventoryItem item in InventoryCreatorVM.SelectedInventoryItems)
            {
                if (item is not null)
                {
                    dataGrid.SelectedItems.Add(item);
                    DataGridRow row = (dataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow)!;

                    if (row == null)
                    {
                        dataGrid.ScrollIntoView(item);
                        row = (dataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow)!;
                    }

                    dataGrid.ScrollIntoView(item);
                    DataGridCell cell = GetCell(dataGrid, row, 0);

                    cell?.Focus();
                }
            }
            InventoryCreatorVM.UpdatingGUI = false;
        }

        #region ExternalCode
        //Functions to highlight rows in a DataGrid when they are selected programmatically
        //From https://social.technet.microsoft.com/wiki/contents/articles/21202.wpf-programmatically-selecting-and-focusing-a-row-or-cell-in-a-datagrid.aspx
        public static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T)
                    return (T)child;
                else
                {
                    T childOfChild = FindVisualChild<T>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        public static DataGridCell GetCell(DataGrid dataGrid, DataGridRow rowContainer, int column)
        {
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                if (presenter == null)
                {
                    /* if the row has been virtualized away, call its ApplyTemplate() method
                     * to build its visual tree in order for the DataGridCellsPresenter
                     * and the DataGridCells to be created */
                    rowContainer.ApplyTemplate();
                    presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                }
                if (presenter != null)
                {
                    DataGridCell cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    if (cell == null)
                    {
                        /* bring the column into view
                         * in case it has been virtualized away */
                        dataGrid.ScrollIntoView(rowContainer, dataGrid.Columns[column]);
                        cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    }
                    return cell;
                }
            }
            return null;
        }
        #endregion

        private void SetStoreyNameAliases(object sender, RoutedEventArgs e)
        {
            var vm = Window.GetWindow(sender as DependencyObject).DataContext as InventoryCreatorVM;
            BuildingStoreysAliasWindow storeyAliasWindow = new BuildingStoreysAliasWindow(vm);
            storeyAliasWindow.Show();
        }

        private void ShowProjectOrigin(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.ShowProjectOrigin();
        }

        //private void AddStructuralAnalysisModel(object sender, RoutedEventArgs e)
        //{
        //    InventoryCreatorVM.AddStructuralAnalysisModel();
        //}

        private void DrawingControl_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl))
            {
                e.Handled = true;
                (sender as UserControl).ContextMenu.IsOpen = false;
            }

        }

        private void DisplayGroupedInventoryWindow(object sender, RoutedEventArgs e)
        {
            //InventoryCreatorVM.CreateGroupedInventory();
            GroupedInventoryWindow groupedInventoryWindow = new GroupedInventoryWindow(InventoryCreatorVM);
            groupedInventoryWindow.Show();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.DrawingControl.TurnThemRed();
        }

        //private void ApplyUniformPGToSelection(object sender, RoutedEventArgs e)
        //{
        //    InventoryCreatorVM.ShowSelectedItemsOnInventory();
        //    Inventory.ApplyUniformPG(InventoryCreatorVM.SelectedInventoryItems);
        //}

        //private void ComputeNodeDistance(object sender, RoutedEventArgs e)
        //{
        //    InventoryCreatorVM.ComputeDistanceFromNodes();
        //}

        private void OnProgressChanged(object s, ProgressChangedEventArgs args)
        {
            if (args.ProgressPercentage < 0 || args.ProgressPercentage > 100)
                return;

            Application.Current.Dispatcher.BeginInvoke(
                DispatcherPriority.Send,
                new Action(() =>
                {
                    progressBar.Value = args.ProgressPercentage;
                    statusMessageTextBlock.Text = (string)args.UserState;
                }));

        }

        private void ViewBounds(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.ShowProjectBounds();
        }

        private void RestoreView(object sender, RoutedEventArgs e)
        {
            DrawingControl.RestoreView();
        }

        private void SetPlanView(object sender, RoutedEventArgs e)
        {
            DrawingControl.Viewport.Orthographic = true;
            XbimPoint3D origin = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            Vector3D lookAt = new(0, 0, -1);
            //var newPosition = DrawingControl.Viewport.Camera.Position;
            var newPosition = new Point3D(origin.X, origin.Y, origin.Z);
            //DrawingControl.Viewport.CameraController.ChangeDirection(lookAt, new Vector3D(0,1,0));
            DrawingControl.Viewport.SetView(newPosition, lookAt, new Vector3D(0, 1, 0));
        }

        private void SetPerspectiveView(object sender, RoutedEventArgs e)
        {
            DrawingControl.Viewport.Orthographic = false;
            DrawingControl.ViewHome();
        }
    }
}
