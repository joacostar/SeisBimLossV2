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

        public static Dictionary<int, Color> GetRandomColoursFromPGNumbers(List<int> pgNumbers, int whiteColourNumb = 0)
        {
            var rnd = new Random();
            byte r;
            byte g;
            byte b;
            Dictionary<int, Color> colors = new();

            foreach (int numb in pgNumbers.Distinct())
            {
                if (numb == whiteColourNumb)
                {
                    colors.Add(numb, Colors.White);
                }
                else
                {
                    r = (byte)rnd.Next(0, 255);
                    g = (byte)rnd.Next(0, 255);
                    b = (byte)rnd.Next(0, 255);
                    colors.Add(numb, Color.FromRgb(r, g, b));
                }
            }
            return colors;
        }
    }
}
