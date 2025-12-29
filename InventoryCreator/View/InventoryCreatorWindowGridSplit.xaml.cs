using InventoryCreator.PerformanceModel.InventoryClasses;
using InventoryCreator.ViewModel;
using Microsoft.Win32;
using PactHelper.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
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
            var classifiedElements = InventoryCreatorVM.GetClassifiedElementsBySelectedClassification();
            InventoryCreatorVM.SelectGeometry3DFromElements(classifiedElements);
        }
                
        private void SelectByIfcGroup(object sender, RoutedEventArgs e)
        {
            var selectedElements = InventoryCreatorVM.GetElementsInElementSameGroup();
            InventoryCreatorVM.SelectGeometry3DFromElements(selectedElements);
        }



        #endregion

        private static void ShowSelectedItemsOnDataGrid<T>(DataGrid dataGrid, IEnumerable<T> itemsToSelect, bool clearSelectionFirst = false, Func<T, T?>? getProxyItem = null)
        {
            if (clearSelectionFirst)
            {
                dataGrid.SelectedItems.Clear();
            }

            if (getProxyItem is null)
            {
                foreach (T item in itemsToSelect)
                {
                    if (item is not null)
                    {
                        ShowSelectedItemOnDataGrid(dataGrid, item);
                    }
                }
            }
            else
            {
                foreach (T item in itemsToSelect)
                {
                    if (item is not null)
                    {
                        T? proxyItem = getProxyItem(item);

                        if (proxyItem is not null)
                        {
                            ShowSelectedItemOnDataGrid(dataGrid, proxyItem);
                        }
                    }
                }
            }
        }

        private static void ShowSelectedItemOnDataGrid<T>(DataGrid dataGrid, T item)
        {
            dataGrid.SelectedItems.Add(item);

            if (dataGrid.ItemContainerGenerator.ContainerFromItem(item) is not DataGridRow row)
            {
                dataGrid.ScrollIntoView(item);
                row = (dataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow)!;
            }

            dataGrid.ScrollIntoView(item);
            DataGridCell? cell = GetCell(dataGrid, row, 0);

            cell?.Focus();
        }

        private void ShowSelectedItemsOnInventoryGrid(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.UpdatingGUI = true;

            var dataGrid = inventoryTableControl.inventoryDataGrid;
            dataGrid.SelectedItems.Clear();

            InventoryCreatorVM.EntitySelectionToInventoryItems();
            ShowSelectedItemsOnDataGrid(dataGrid, InventoryCreatorVM.SelectedInventoryItems, false);
            
            InventoryCreatorVM.UpdatingGUI = false;
        }

        private void ShowSelectedItemsOnGroupedInventoryGrid(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.UpdatingGUI = true;
            var dataGrid = groupedInventoryTableControl.inventoryDataGrid;
            dataGrid.SelectedItems.Clear();

            Func<InventoryItem, InventoryItem?> getGroupedItem = item
                => InventoryCreatorVM.GroupedBuildingComponents.Where(i => i.GroupingTag == item.GroupingTag).FirstOrDefault();

            InventoryCreatorVM.EntitySelectionToInventoryItems();
            ShowSelectedItemsOnDataGrid(dataGrid, InventoryCreatorVM.SelectedInventoryItems, false, getGroupedItem);
            
            InventoryCreatorVM.UpdatingGUI = false;
        }

        private void ShowSelectedItemsOnPactResultsGrid(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.UpdatingGUI = true;

            var dataGrid = pactResultsDataGrid;
            dataGrid.SelectedItems.Clear();

            
            InventoryCreatorVM.EntitySelectionToInventoryItems();
            Func<InventoryItem, IPerformanceGroupResult, bool> matchingPgNumber = (i, p) => p.Id == InventoryCreatorVM.IntPgToPactPg.GetValueOrDefault(i.PerformanceGroup, "0");
            var items = InventoryCreatorVM.SelectedInventoryItems.SelectMany(i => InventoryCreatorVM.SelectedAnalysisPgResults.Where(p => matchingPgNumber(i,p)));
            if (items is not null && items.Any())
            {
                ShowSelectedItemsOnDataGrid(dataGrid, items, false);
            }

            InventoryCreatorVM.UpdatingGUI = false;
        }

        #region ExternalCode
        //Functions to highlight rows in a DataGrid when they are selected programmatically
        //From https://social.technet.microsoft.com/wiki/contents/articles/21202.wpf-programmatically-selecting-and-focusing-a-row-or-cell-in-a-datagrid.aspx
        public static T? FindVisualChild<T>(DependencyObject? obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T childT)
                {
                    return childT;
                }
                else
                {
                    T? childOfChild = FindVisualChild<T>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        public static DataGridCell? GetCell(DataGrid dataGrid, DataGridRow rowContainer, int column)
        {
            if (rowContainer is not null)
            {
                DataGridCellsPresenter? presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                if (presenter is null)
                {
                    /* if the row has been virtualized away, call its ApplyTemplate() method
                     * to build its visual tree in order for the DataGridCellsPresenter
                     * and the DataGridCells to be created */
                    rowContainer.ApplyTemplate();
                    presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                }
                if (presenter is not null)
                {
                    DataGridCell? cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    if (cell is null)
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
            if (vm is not null)
            {
                BuildingStoreysAliasWindow storeyAliasWindow = new(vm);
                storeyAliasWindow.Show();
            }
        }

        private void ShowProjectOrigin(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.ShowProjectOrigin();
        }
                
        private void DrawingControl_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl))
            {
                e.Handled = true;
                if (sender is UserControl userControl)
                {
                    userControl.ContextMenu.IsOpen = false;
                }
            }
        }

        private void DisplayGroupedInventoryWindow(object sender, RoutedEventArgs e)
        {            
            GroupedInventoryWindow groupedInventoryWindow = new(InventoryCreatorVM);
            groupedInventoryWindow.Show();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.DrawingControl.TurnThemRed();
        }

        
        private void ViewBounds(object sender, RoutedEventArgs e)
        {
            InventoryCreatorVM.ShowProjectBounds();
        }

        
        public void SetPlanView()
        {
            //DrawingControl.Viewport.Orthographic = true;
            //XbimPoint3D origin = DrawingControl.ModelPositions.GetPointInverse(new XbimPoint3D(0, 0, 0));
            //Vector3D lookAt = new(0, 0, -1);

            //var newPosition = new Point3D(origin.X, origin.Y, origin.Z);

            //DrawingControl.Viewport.SetView(newPosition, lookAt, new Vector3D(0, 1, 0));
            DrawingControl.SetPlanView();
        }

        private void SetPlanView(object sender, RoutedEventArgs e)
        {
            SetPlanView();
        }

        private void SetPerspectiveView()
        {
            //DrawingControl.Viewport.Orthographic = false;
            //DrawingControl.ViewHome();
            DrawingControl.SetPerspectiveView();
        }

        private void SetPerspectiveView(object sender, RoutedEventArgs e)
        {
            SetPerspectiveView();
        }
        

        private void Draw_PZ_Click(object sender, RoutedEventArgs e)
        {
            Draw3DRectangle();
        }

        private void Draw3DRectangle()
        {
            SetPlanView();
            DrawingControl.Canvas.MouseDown += DrawingControl.DrawingRectangle.ViewPort_MouseDown;
        }

        private void Draw3DRectangle(Color colour)
        {
            SetPlanView();
            DrawingControl.DrawingRectangle.InitialColour = colour;
            DrawingControl.Canvas.MouseDown += DrawingControl.DrawingRectangle.ViewPort_MouseDown;
        }

        private void ShowLegend(object sender, RoutedEventArgs e)
        {
            if (colorCategoriesLegend.Categories.Count > 0)
            {
                colorCategoriesLegend.Visibility = Visibility.Visible;
            }
        }

        private void HideLegend(object sender, RoutedEventArgs e)
        {
            if (colorCategoriesLegend.Visibility == Visibility.Visible)
            {
                colorCategoriesLegend.Visibility = Visibility.Hidden;
            }
        }

        private async Task LoadPactXmlResults(PactFileType pactFileType)
        {
            loadPactResultsProgressBar.Visibility = Visibility.Visible;
            loadPactResultsTabProgressBar.Visibility = Visibility.Visible;

            Progress<int> progress = new(e
                => Dispatcher.CurrentDispatcher.Invoke(() =>
                {
                    loadPactResultsProgressBar.Value = e;
                    loadPactResultsTabProgressBar.Value = e;
                }));

            await InventoryCreatorVM.LoadPactXmlResultsMatrixAsync(progress, pactFileType);

            if (loadPactResultsProgressBar.Value == 100)
            {
                loadPactResultsProgressBar.Visibility = Visibility.Hidden;
                loadPactResultsTabProgressBar.Visibility = Visibility.Collapsed;
            }
        }

        private async void LoadPactXmlResults(object sender, RoutedEventArgs e)
        {
            await LoadPactXmlResults(PactFileType.BimAnalysis);
        }

        private async void LoadPactXmlResultsStd(object sender, RoutedEventArgs e)
        {
            await LoadPactXmlResults(PactFileType.Standard);
        }

        /// <summary>
        /// From https://www.infragistics.com/help/wpf/creating-a-graphical-image-from-a-visual-in-wpf
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveScreenShot_Click(object sender, RoutedEventArgs e)
        {
            int dpi = 300;
            RenderTargetBitmap bitmap = new((int)(ActualWidth/96*dpi), (int)(ActualHeight/96*dpi), dpi, dpi, PixelFormats.Pbgra32);
            
            bitmap.Render(this);

            SaveFileDialog dlg = new()
            {
                DefaultExt = "png",
                Filter = "Png Files|*.png"
            };

            if (dlg.ShowDialog() is true)
            {
                using (FileStream stream = File.Create($"{dlg.FileName}"))
                {
                    //JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                    //encoder.QualityLevel = (int)this.qualitySlider.Value;
                    //encoder.Frames.Add(BitmapFrame.Create(bitmap));
                    //encoder.Save(stream);
                    // If you want to export the xamDataChart to a PNG
                    // instead of JPEG, use this code block:
                    PngBitmapEncoder encoder = new();
                    encoder.Frames.Add(BitmapFrame.Create(bitmap));
                    encoder.Save(stream);
                }

                //TODO: see how this could work
                //using (StreamWriter stream = File.CreateText($"{dlg.FileName}.xaml"))
                //{
                //    string s = XamlWriter.Save(this);
                //    stream.WriteLine(s);

                //}
            }                
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            var classificationWindow = new ClassificationCategoriesWindow();
            classificationWindow.Owner = this;
            classificationWindow.Show();
        }
    } 
}
