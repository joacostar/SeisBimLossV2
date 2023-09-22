using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace InventoryCreator.PerformanceModel
{
    public class PerformanceGroupColor
    {
        public int PerformanceGroupNumber { get; set; }
        public Color PerformanceGroupVisualColor { get; set; }

        public PerformanceGroupColor(int pgNumber, Color color)
        {
            PerformanceGroupNumber = pgNumber;
            PerformanceGroupVisualColor = color;
        }
    }
}
