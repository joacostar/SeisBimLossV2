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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator
{
    /// <summary>
    /// Interaction logic for ClassificationViewerControl.xaml
    /// </summary>
    public partial class ClassificationViewerControl : UserControl
    {
        //public ClassificationViewerControl()
        //{
        //    InitializeComponent();
        //}

        public ClassificationViewerControl()
        {
            InitializeComponent();

            if (Model != null)
            {
                var classifications = Model.Instances.OfType<IIfcClassification>();
                classificationsListView2.Items.Clear();
                classificationsListView2.ItemsSource = classifications;

                var entities = Model.Instances.OfType<IIfcElement>()
                    .GroupBy(t => t.ExpressType)
                    .Select(grp => $"{grp.FirstOrDefault().ExpressType} ({grp.Count()})");
                ifcEntitiesListView2.Items.Clear();
                ifcEntitiesListView2.ItemsSource = entities;
            }
        }



        public IfcStore Model
        {
            get { return (IfcStore)GetValue(ModelProperty); }
            set { SetValue(ModelProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Model.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ModelProperty =
            DependencyProperty.Register("Model", typeof(IfcStore), typeof(ClassificationViewerControl), new PropertyMetadata(null, SetValues));

        private static void SetValues(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ClassificationViewerControl classificationViewerControl)
            {
                classificationViewerControl.DataContext = classificationViewerControl.Model;
            }
        }
    }
}
