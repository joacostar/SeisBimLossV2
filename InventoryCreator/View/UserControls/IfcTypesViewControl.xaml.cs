using InventoryCreator.PerformanceModel;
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
using Xbim.Ifc2x3.Interfaces;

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



        public List<IfcElementTypeOverview>? IfcElementTypes
        {
            get { return (List<IfcElementTypeOverview>?)GetValue(IfcElementTypesProperty); }
            set { SetValue(IfcElementTypesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IfcElementTypesProperty =
            DependencyProperty.Register(
                "IfcElementTypes",
                typeof(List<IfcElementTypeOverview>),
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



    }
}
