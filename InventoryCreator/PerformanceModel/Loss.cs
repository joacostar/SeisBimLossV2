using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel
{
    public record struct LossMetric(double Value)
    {
        public static bool operator >(LossMetric r1, LossMetric r2) => r1.Value > r2.Value;
        public static bool operator <(LossMetric r1, LossMetric r2) => r1.Value < r2.Value;
        public static bool operator >=(LossMetric r1, LossMetric r2) => r1.Value >= r2.Value;
        public static bool operator <=(LossMetric r1, LossMetric r2) => r1.Value <= r2.Value;
        public static LossMetric operator *(LossMetric r1, LossMetric r2) => new(r1.Value * r2.Value);
        public static LossMetric operator /(LossMetric r1, LossMetric r2) => new(r1.Value / r2.Value);
        public bool IsNonZero() => Value != 0.0;
    }

    public record struct RelativeFrequency(double Value)
    {
        public static bool operator >(RelativeFrequency r1, RelativeFrequency r2) => r1.Value > r2.Value;
        public static bool operator <(RelativeFrequency r1, RelativeFrequency r2) => r1.Value < r2.Value;
        public static bool operator >=(RelativeFrequency r1, RelativeFrequency r2) => r1.Value >= r2.Value;
        public static bool operator <=(RelativeFrequency r1, RelativeFrequency r2) => r1.Value <= r2.Value;
        public static RelativeFrequency operator +(RelativeFrequency r1, RelativeFrequency r2) => new(r1.Value + r2.Value);
        public static RelativeFrequency operator -(RelativeFrequency r1, RelativeFrequency r2) => new(r1.Value - r2.Value);
    }
}
