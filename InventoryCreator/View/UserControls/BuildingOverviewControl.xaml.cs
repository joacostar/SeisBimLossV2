using InventoryCreator.PerformanceModel;
using InventoryCreator.View.UserControls;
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
using Xbim.Common;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for BuildingOverview.xaml
    /// </summary>
    /// TODO: This control could expose a 'SelectedClassification' property to bind to the VM
    public partial class BuildingOverviewControl : UserControl
    {
        public BuildingOverviewControl()
        {
            InitializeComponent();
        }

        public IfcModelOverview BuildingModelOverview
        {
            get => (IfcModelOverview)GetValue(BuildingModelOverviewProperty);
            set => SetValue(BuildingModelOverviewProperty, value);
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty BuildingModelOverviewProperty =
            DependencyProperty.Register("BuildingModelOverview", typeof(IfcModelOverview), typeof(BuildingOverviewControl), new PropertyMetadata(null, SetValue));

        private static void SetValue(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BuildingOverviewControl buildingOverviewControl)
            {
                //buildingOverviewControl.DataContext = buildingOverviewControl.BuildingModelOverview;
            }
            else
            {
                d.ClearValue(BuildingModelOverviewProperty);//Not sure of this
            }
        }

        public IfcGroupOverview SelectedGroup
        {
            get { return (IfcGroupOverview)GetValue(SelectedGroupProperty); }
            set { SetValue(SelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedGroupProperty =
            DependencyProperty.Register("SelectedGroup", typeof(IfcGroupOverview), typeof(BuildingOverviewControl), new PropertyMetadata(null));


        public ObservableCollection<IfcElementTypeOverview> SelectedIfcElementTypes
        {
            get { return (ObservableCollection<IfcElementTypeOverview>)GetValue(SelectedIfcElementTypesProperty); }
            set { SetValue(SelectedIfcElementTypesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedElementTypes.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedIfcElementTypesProperty =
            DependencyProperty.Register("SelectedIfcElementTypes", typeof(ObservableCollection<IfcElementTypeOverview>), typeof(BuildingOverviewControl), new PropertyMetadata(null));




        public IIfcMaterial SelectedMaterial
        {
            get { return (IIfcMaterial)GetValue(SelectedMaterialProperty); }
            set { SetValue(SelectedMaterialProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedMaterial.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedMaterialProperty =
            DependencyProperty.Register("SelectedMaterial", typeof(IIfcMaterial), typeof(BuildingOverviewControl), new PropertyMetadata(null));


        //public IIfcClassification SelectedClassification { get; set; }

        //public IIfcClassification SelectedClassification
        //{
        //    get => (IIfcClassification)GetValue(SelectedClassificationProperty);
        //    set => SetValue(SelectedClassificationProperty, value);
        //}

        //// Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty SelectedClassificationProperty =
        //    DependencyProperty.Register("SelectedClassification", typeof(IIfcClassification), typeof(BuildingOverviewControl), new PropertyMetadata(null));



        //public ICommand SelectClassificationAndRun
        //{
        //    get { return (ICommand)GetValue(SelectClassificationAndRunProperty); }
        //    set { SetValue(SelectClassificationAndRunProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for SelectClassificationAndRun.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty SelectClassificationAndRunProperty =
        //    DependencyProperty.Register("SelectClassificationAndRun", typeof(ICommand), typeof(BuildingOverviewControl), new PropertyMetadata(null));


        public ICommand SelectElementsFromSelectedGroup
        {
            get { return (ICommand)GetValue(SelectElementsFromSelectedGroupProperty); }
            set { SetValue(SelectElementsFromSelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsFromSelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectElementsFromSelectedGroupProperty =
            DependencyProperty.Register("SelectElementsFromSelectedGroup", typeof(ICommand), typeof(BuildingOverviewControl), new PropertyMetadata(null));

        public ICommand AddSelectElementsFromSelectedGroup
        {
            get { return (ICommand)GetValue(AddSelectElementsFromSelectedGroupProperty); }
            set { SetValue(AddSelectElementsFromSelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsFromSelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AddSelectElementsFromSelectedGroupProperty =
            DependencyProperty.Register("AddSelectElementsFromSelectedGroup", typeof(ICommand), typeof(BuildingOverviewControl), new PropertyMetadata(null));

        public ICommand HideElementsFromSelectedGroup
        {
            get { return (ICommand)GetValue(HideElementsFromSelectedGroupProperty); }
            set { SetValue(HideElementsFromSelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsFromSelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty HideElementsFromSelectedGroupProperty =
            DependencyProperty.Register("HideElementsFromSelectedGroup", typeof(ICommand), typeof(BuildingOverviewControl), new PropertyMetadata(null));

        public ICommand IsolateSelectedGroup
        {
            get { return (ICommand)GetValue(IsolateSelectedGroupProperty); }
            set { SetValue(IsolateSelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsolateSelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsolateSelectedGroupProperty =
            DependencyProperty.Register("IsolateSelectedGroup", typeof(ICommand), typeof(BuildingOverviewControl), new PropertyMetadata(null));


        public ICommand SelectElementsFromSelectedElementTypes
        {
            get { return (ICommand)GetValue(SelectElementsFromSelectedElementTypesProperty); }
            set { SetValue(SelectElementsFromSelectedElementTypesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsFromSelectedElementTypes.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectElementsFromSelectedElementTypesProperty =
            DependencyProperty.Register("SelectElementsFromSelectedElementTypes", typeof(ICommand), typeof(BuildingOverviewControl), new PropertyMetadata(null));



        public ICommand SelectElementsMadeOfSelectedMaterial
        {
            get { return (ICommand)GetValue(SelectElementsMadeOfSelectedMaterialProperty); }
            set { SetValue(SelectElementsMadeOfSelectedMaterialProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsMadeOfSelectedMaterial.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectElementsMadeOfSelectedMaterialProperty =
            DependencyProperty.Register("SelectElementsMadeOfSelectedMaterial", typeof(ICommand), typeof(BuildingOverviewControl), new PropertyMetadata(null));


    }
}
