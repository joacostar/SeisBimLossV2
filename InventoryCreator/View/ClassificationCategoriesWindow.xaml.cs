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
using InventoryCreator.PerformanceModel.Classification;
using InventoryCreator.ViewModel;

namespace InventoryCreator.View
{
    /// <summary>
    /// Interaction logic for ClassificationCategoriesWindow.xaml
    /// </summary>
    public partial class ClassificationCategoriesWindow : Window
    {
        public ClassificationCategoriesWindow()
        {
            InitializeComponent();
        }

        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            var vm = DataContext as ClassificationCategoriesViewModel;
            if (vm != null)
            {
                vm.SelectedFragilityCategory = categoriesTreeView.SelectedItem as FragilityCategory;
                vm.DescriptionsDict.TryGetValue(vm.SelectedFragilityCategory.Url, out string? description);
                if (description is not null)
                {
                    vm.SelectedFragilityDescription = description;
                }
                else
                {
                    vm.SelectedFragilityDescription = "";
                }
            }
        }

        private void AssignSelectedClassificationCodeButton_Click(object sender, RoutedEventArgs e)
        {
            var classificacionVM = DataContext as ClassificationCategoriesViewModel;

            var inventoryVM = this.Owner.DataContext as InventoryCreatorVM;

            if (inventoryVM is not null & classificacionVM is not null)
            {
                if (classificacionVM.SelectedFragilityCategory is not null)
                {
                    string classificationCode = classificacionVM.SelectedFragilityCategory.QualifiedName;
                    inventoryVM.AssignClassificationCodeToSelection(classificationCode);
                }
            }
        }

        private void DeleteCategoryFromSelectionButton_Click(object sender, RoutedEventArgs e)
        {
            var classificacionVM = DataContext as ClassificationCategoriesViewModel;

            var inventoryVM = this.Owner.DataContext as InventoryCreatorVM;

            if (inventoryVM is not null & classificacionVM is not null)
            {
                inventoryVM.AssignClassificationCodeToSelection(null, deleteCode: true);
            }
        }
    }
}
