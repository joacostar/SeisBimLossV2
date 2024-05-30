using InventoryCreator.PerformanceModel;
using InventoryCreator.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for IfcTypesViewControl.xaml
    /// </summary>
    public partial class IfcTypesViewControl : UserControl
    {
        public IfcTypesViewControl()
        {
            InitializeComponent();
        }



        public IEnumerable<IfcElementTypeOverview>? IfcElementTypes
        {
            get { return (IEnumerable<IfcElementTypeOverview>?)GetValue(IfcElementTypesProperty); }
            set { SetValue(IfcElementTypesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IfcElementTypesProperty =
            DependencyProperty.Register(
                "IfcElementTypes",
                typeof(IEnumerable<IfcElementTypeOverview>),
                typeof(IfcTypesViewControl),
                new PropertyMetadata(null));



        public IIfcElementType SelectedIfcElementType
        {
            get { return (IIfcElementType)GetValue(SelectedIfcElementTypeProperty); }
            set { SetValue(SelectedIfcElementTypeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedIfcElementType.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedIfcElementTypeProperty =
            DependencyProperty.Register("SelectedIfcElementType", typeof(IfcElementTypeOverview), typeof(IfcTypesViewControl), new PropertyMetadata(null));




        public ObservableCollection<IfcElementTypeOverview> SelectedIfcElementTypes
        {
            get { return (ObservableCollection<IfcElementTypeOverview>)GetValue(SelectedIfcElementTypesProperty); }
            set { SetValue(SelectedIfcElementTypesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedElementTypes.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedIfcElementTypesProperty =
            DependencyProperty.Register("SelectedIfcElementTypes", typeof(ObservableCollection<IfcElementTypeOverview>), typeof(IfcTypesViewControl), new PropertyMetadata(null));



        public ICommand SelectElementsFromSelectedElementTypes
        {
            get { return (ICommand)GetValue(SelectElementsFromSelectedElementTypesProperty); }
            set { SetValue(SelectElementsFromSelectedElementTypesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsFromSelectedElementTypes.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectElementsFromSelectedElementTypesProperty =
            DependencyProperty.Register("SelectElementsFromSelectedElementTypes", typeof(ICommand), typeof(IfcTypesViewControl), new PropertyMetadata(null));


        public void OnSelectionChanged()
        {
            SelectedIfcElementTypes.Clear();

            foreach (var etype in thisDataGrid.SelectedItems)
            {
                SelectedIfcElementTypes.Add((IfcElementTypeOverview)etype);
            }
        }
        

        public void CheckStatusToSelection()
        {
            SelectedIfcElementTypes.Clear();

            foreach(var eType in IfcElementTypes)
            {
                if (!eType.Visible)
                {
                    SelectedIfcElementTypes.Add(eType);
                }
            }
        }

        public void UncheckSelectedItems()
        {
            foreach (IfcElementTypeOverview etype in thisDataGrid.SelectedItems)
            {
                etype.Visible = false;
            }
        }

        public void CheckSelectedItems()
        {
            foreach (IfcElementTypeOverview etype in thisDataGrid.SelectedItems)
            {
                etype.Visible = true;
            }
        }


        public ICommand OnSelectionChangedCommand
            => new RelayCommandLocal(obj => OnSelectionChanged(), obj => true);

        public ICommand CheckStatusToSelectionCommand
            => new RelayCommandLocal(obj => CheckStatusToSelection(), obj => true);

        public ICommand UncheckSelectedItemsCommand
            => new RelayCommandLocal(obj => UncheckSelectedItems(), obj => true);

        public ICommand CheckSelectedItemsCommand
            => new RelayCommandLocal(obj => CheckSelectedItems(), obj => true);





    }
}
