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
using SeisBimClass.ViewModel;

namespace SeisBimClass.View
{
    /// <summary>
    /// Interaction logic for MaterialReferencer.xaml
    /// </summary>
    public partial class MaterialReferencer : Window
    {
        public MaterialReferencer()
        {
            InitializeComponent();
            MaterialReferencerViewModel = (MaterialReferencerViewModel)DataContext!;
        }
    }
}
