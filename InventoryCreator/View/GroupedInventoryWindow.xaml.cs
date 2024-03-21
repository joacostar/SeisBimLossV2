using InventoryCreator.ViewModel;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using InventoryCreator.PerformanceModel.InventoryClasses;

namespace InventoryCreator.View
{
    /// <summary>
    /// Interaction logic for GroupedInventoryWindow.xaml
    /// </summary>
    public partial class GroupedInventoryWindow : Window
    {
        public Inventory? BuildingInventory { get; set; }
        public GroupedInventoryWindow(object dataContext)
        {
            InitializeComponent();
            DataContext = dataContext;
            BuildingInventory = (DataContext as InventoryCreatorVM)?.BuildingInventory;
        }

        public void SaveToCsv(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Csv file (*.csv)|*.csv",
                DefaultExt = "csv"
            };

            bool? result = dialog.ShowDialog();
            
            if (result == true)
            {
                Inventory.SaveInventoryToCsv(BuildingInventory!.GroupedBuildingComponents!, dialog.FileName);
            }
        }


    }
}
