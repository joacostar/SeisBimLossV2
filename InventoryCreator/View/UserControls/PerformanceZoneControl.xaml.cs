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

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for PerformanceZoneControl.xaml
    /// </summary>
    public partial class PerformanceZoneControl : UserControl
    {
        public PerformanceZoneControl()
        {
            InitializeComponent();
        }



        public IEnumerable<PerformanceZone> PerformanceZones
        {
            get { return (IEnumerable<PerformanceZone>)GetValue(PerformanceZonesProperty); }
            set { SetValue(PerformanceZonesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PerformanceZones.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PerformanceZonesProperty =
            DependencyProperty.Register("PerformanceZones", typeof(IEnumerable<PerformanceZone>), typeof(PerformanceZoneControl), new PropertyMetadata(null));




        public PerformanceZone SelectedPerformanceZone
        {
            get { return (PerformanceZone)GetValue(SelectedPerformanceZoneProperty); }
            set { SetValue(SelectedPerformanceZoneProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedPerformanceZone.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedPerformanceZoneProperty =
            DependencyProperty.Register("SelectedPerformanceZone", typeof(PerformanceZone), typeof(PerformanceZoneControl), new PropertyMetadata(null));




    }
}
