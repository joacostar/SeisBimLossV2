using InventoryCreator.PerformanceModel;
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

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for ElementTypesViewControl.xaml
    /// </summary>
    public partial class ElementTypesViewControl : UserControl
    {
        public ElementTypesViewControl()
        {
            InitializeComponent();
        }

        public IEnumerable<IfcElementOverview> ElementTypes
        {
            get { return (IEnumerable<IfcElementOverview>)GetValue(ElementTypesProperty); }
            set { SetValue(ElementTypesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ElementTypes.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ElementTypesProperty =
            DependencyProperty.Register("ElementTypes", typeof(IEnumerable<IfcElementOverview>), typeof(ElementTypesViewControl), new PropertyMetadata(null, SetValue));

        private static void SetValue(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ElementTypesViewControl elementTypesControl)
            {
                elementTypesControl.DataContext = elementTypesControl.ElementTypes;
            }
        }



        //public IfcModelOverview BuildingOverview
        //{
        //    get { return (IfcModelOverview)GetValue(BuildingOverviewProperty); }
        //    set { SetValue(BuildingOverviewProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for BuildingOverview.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty BuildingOverviewProperty =
        //    DependencyProperty.Register("BuildingOverview", typeof(IfcModelOverview), typeof(ElementTypesViewControl), new PropertyMetadata(null, SetValues));

        //private static void SetValues(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    if (d is ElementTypesViewControl elementTypesViewControl)
        //    {
        //        elementTypesViewControl.DataContext = elementTypesViewControl.BuildingOverview;
        //    }
        //    else
        //    {
        //        d.ClearValue(BuildingOverviewProperty);//Not sure of this
        //    }
        //}

        private void ifcEntitiesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
