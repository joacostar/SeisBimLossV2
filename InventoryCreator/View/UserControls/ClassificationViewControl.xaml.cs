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
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for ClassificationViewControl.xaml
    /// </summary>
    public partial class ClassificationViewControl : UserControl
    {
        public ClassificationViewControl()
        {
            InitializeComponent();
        }

        public IEnumerable<IIfcClassification> ClassificationSchemes
        {
            get { return (IEnumerable<IIfcClassification>)GetValue(ClassificationSchemesProperty); }
            set { SetValue(ClassificationSchemesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ClassificationSchemes.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ClassificationSchemesProperty =
            DependencyProperty.Register("ClassificationSchemes", typeof(IEnumerable<IIfcClassification>), typeof(ClassificationViewControl), new PropertyMetadata(null));

        //private static void SetValue(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    if (d is ClassificationViewControl classificationViewControl)
        //    {
        //        classificationViewControl.DataContext = classificationViewControl.ClassificationSchemes;
        //    }
        //}


        //public IIfcClassification SelectedClassification { get; set; }
        public IIfcClassification SelectedClassification
        {
            get => (IIfcClassification)GetValue(SelectedClassificationProperty);
            set => SetValue(SelectedClassificationProperty, value);
        }

        // Using a DependencyProperty as the backing store for SelectedClassification.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedClassificationProperty =
            DependencyProperty.Register("SelectedClassification",
                typeof(IIfcClassification), typeof(ClassificationViewControl), new PropertyMetadata(null, SetValues));

        private static void SetValues(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ClassificationViewControl classificationViewControl)
            {
                classificationViewControl.SelectedClassification = (IIfcClassification)e.NewValue;
            }
        }



        public ICommand SelectClassificationAndRun
        {
            get { return (ICommand)GetValue(SelectClassificationAndRunProperty); }
            set { SetValue(SelectClassificationAndRunProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectClassificationAndRun.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectClassificationAndRunProperty =
            DependencyProperty.Register("SelectClassificationAndRun", typeof(ICommand), typeof(ClassificationViewControl), new PropertyMetadata(null));

            



        //public IfcModelOverview BuildingOverview
        //{
        //    get { return (IfcModelOverview)GetValue(BuildingOverviewProperty); }
        //    set { SetValue(BuildingOverviewProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for BuildingOverview.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty BuildingOverviewProperty =
        //    DependencyProperty.Register("BuildingOverview", typeof(IfcModelOverview), typeof(ClassificationViewControl), new PropertyMetadata(null, SetValues));

        //private static void SetValues(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    if (d is ClassificationViewControl classificationUserControl)
        //    {
        //        classificationUserControl.DataContext = classificationUserControl.BuildingOverview;
        //    } else
        //    {
        //        d.ClearValue(BuildingOverviewProperty);//Not sure of this
        //    }
        //}

        //private void ifcEntitiesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{

        //}
    }
}
