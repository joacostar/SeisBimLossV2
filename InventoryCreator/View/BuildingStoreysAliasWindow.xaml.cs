using System;
using System.Collections.Generic;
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
using InventoryCreator.ViewModel;

namespace InventoryCreator.View
{
    /// <summary>
    /// Interaction logic for BuildingStoreysAliasWindow.xaml
    /// </summary>
    public partial class BuildingStoreysAliasWindow : Window
    {
        public InventoryCreatorViewModel VM { get; set; }
        //public Dictionary<string, int> BuildingStoreysAliases
        //{
        //    get { return (Dictionary<string, int>)GetValue(BuildingStoreysAliasesProperty); }
        //    set { SetValue(BuildingStoreysAliasesProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for BuildingStoreysAliases.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty BuildingStoreysAliasesProperty =
        //    DependencyProperty.Register("BuildingStoreysAliases", typeof(Dictionary<string, int>), typeof(BuildingStoreysAliasWindow), new PropertyMetadata(null));


        public BuildingStoreysAliasWindow(InventoryCreatorViewModel vm)
        {
            VM = vm;
            DataContext = VM;
            //BuildingStoreysAliases = vm.BuildingInventory.BuildingStoreyAliases;
            InitializeComponent();
        }

        private void applyAliasesButton_Click(object sender, RoutedEventArgs e)
        {
            VM.AddBuildingStoreysAlias(VM.BuildingInventory.BuildingStoreyAliases);
        }
    }
}
