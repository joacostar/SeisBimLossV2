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
using Xbim.Common.Metadata;
using Xbim.Ifc2x3.ProductExtension;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for ElementTypeGroup.xaml
    /// </summary>
    public partial class ElementTypeGroupDisplay : UserControl
    {
        public ElementTypeGroupDisplay()
        {
            InitializeComponent();
        }

        public IfcElementOverview ElementClass
        {
            get { return (IfcElementOverview)GetValue(ElementClassProperty); }
            set { SetValue(ElementClassProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ElementClassProperty =
            DependencyProperty.Register("ElementClass", typeof(IfcElementOverview), typeof(ElementTypeGroupDisplay), new PropertyMetadata(null));

        //private static void SetValue(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    if (d is ElementTypeGroupDisplay elementTypeGroup)
        //    {
        //        elementTypeGroup.DataContext = elementTypeGroup.ElementClass;
        //    }
        //}
    }

    //public struct ElementTypeGroupStruct
    //{
    //    public ExpressType ElementType;
    //    public int ElementTypeQuantity;
    //    public ElementTypeGroupStruct(ExpressType expressType, int quantity)
    //    {
    //        ElementType = expressType;
    //        ElementTypeQuantity = quantity;
    //    }
    //}
}
