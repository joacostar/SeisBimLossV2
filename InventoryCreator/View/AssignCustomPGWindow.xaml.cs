using InventoryCreator.ViewModel;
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

namespace InventoryCreator.View
{
    /// <summary>
    /// Interaction logic for AssignCustomPGWindow.xaml
    /// </summary>
    public partial class AssignCustomPGWindow : Window
    {      

        public AssignCustomPGWindow(InventoryCreatorVM vm)
        {            
            InitializeComponent();
            var viewModel = DataContext as AssignCustomPGNumberVM;
            viewModel.VM = vm;
        }
    }
}
