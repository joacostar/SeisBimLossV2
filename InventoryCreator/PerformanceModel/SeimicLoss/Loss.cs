using System;

namespace InventoryCreator.PerformanceModel.SeismicLoss
{
    public interface ILossQuantity
    {
        double Value { get; set; }
    }

    public record struct LossMetric : IComparable, ILossQuantity
    {
        public double Value { get; set; }
        public LossMetric(double Value)
        {
            this.Value = Value;
        }
        public static bool operator >(LossMetric r1, LossMetric r2) => r1.Value > r2.Value;
        public static bool operator <(LossMetric r1, LossMetric r2) => r1.Value < r2.Value;
        public static bool operator >=(LossMetric r1, LossMetric r2) => r1.Value >= r2.Value;
        public static bool operator <=(LossMetric r1, LossMetric r2) => r1.Value <= r2.Value;
        public static LossMetric operator *(LossMetric r1, LossMetric r2) => new(r1.Value * r2.Value);
        public static LossMetric operator /(LossMetric r1, LossMetric r2) => new(r1.Value / r2.Value);
        public static LossMetric operator *(LossMetric r1, int n) => new(r1.Value * n);
        public static LossMetric operator /(LossMetric r1, int n) => new(r1.Value / n);
        public static LossMetric operator *(double d, LossMetric r1) => new(r1.Value * d);
        public static LossMetric operator /(double d, LossMetric r1) => new(r1.Value / d);
        public bool IsNonZero() => Value != 0.0;

        public int CompareTo(object? other) //https://learn.microsoft.com/en-us/dotnet/api/system.icomparable?view=net-8.0
        {
            if (other is null)
            {
                return 1; //Why?
            }
            else
            {
                if (other is LossMetric otherLoss)
                {
                    return this.Value.CompareTo(otherLoss.Value);
                }
                else
                {
                    throw new ArgumentException("Object is not a LossMetric");
                }
            }
        }
        public override string ToString() => Value.ToString();
    }

    public record struct RelativeFrequency : ILossQuantity
    {
        public double Value { get; set; }
        public RelativeFrequency(double Value)
        {
            this.Value = (Value < 0) ? 0.0 : Value;
        }
        public static bool operator >(RelativeFrequency r1, RelativeFrequency r2) => r1.Value > r2.Value;
        public static bool operator <(RelativeFrequency r1, RelativeFrequency r2) => r1.Value < r2.Value;
        public static bool operator >=(RelativeFrequency r1, RelativeFrequency r2) => r1.Value >= r2.Value;
        public static bool operator <=(RelativeFrequency r1, RelativeFrequency r2) => r1.Value <= r2.Value;
        public static RelativeFrequency operator +(RelativeFrequency r1, RelativeFrequency r2) => new(r1.Value + r2.Value);
        public static RelativeFrequency operator -(RelativeFrequency r1, RelativeFrequency r2) => new(r1.Value - r2.Value);
    }

    public record struct CumulativeFrequency : ILossQuantity
    {
        public double Value { get; set; }
        public CumulativeFrequency(double Value)
        {
            this.Value = (Value < 0) ? 0.0 : Value;
        }
        public static bool operator >(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value > r2.Value;
        public static bool operator <(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value < r2.Value;
        public static bool operator >=(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value >= r2.Value;
        public static bool operator <=(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value <= r2.Value;
        public static CumulativeFrequency operator +(CumulativeFrequency r1, CumulativeFrequency r2) => new(r1.Value + r2.Value);
        public static CumulativeFrequency operator -(CumulativeFrequency r1, CumulativeFrequency r2) => new(r1.Value - r2.Value);
    }

    public record struct AnnualFrequency : ILossQuantity
    {
        public double Value { get; set; }
        public AnnualFrequency(double Value)
        {
            this.Value = Value;
        }
        public static bool operator >(AnnualFrequency r1, AnnualFrequency r2) => r1.Value > r2.Value;
        public static bool operator <(AnnualFrequency r1, AnnualFrequency r2) => r1.Value < r2.Value;
        public static bool operator >=(AnnualFrequency r1, AnnualFrequency r2) => r1.Value >= r2.Value;
        public static bool operator <=(AnnualFrequency r1, AnnualFrequency r2) => r1.Value <= r2.Value;
        public static AnnualFrequency operator +(AnnualFrequency r1, AnnualFrequency r2) => new(r1.Value + r2.Value);
        public static AnnualFrequency operator -(AnnualFrequency r1, AnnualFrequency r2) => new(r1.Value - r2.Value);
        public static AnnualFrequency operator *(CumulativeFrequency r1, AnnualFrequency f2) => new(r1.Value * f2.Value);
        public static AnnualFrequency operator *(AnnualFrequency r1, double d) => new(r1.Value * d);
        public AnnualFrequency GetMin(AnnualFrequency other)
            => new(Math.Min(this.Value, other.Value));
        public AnnualFrequency GetMax(AnnualFrequency other)
            => new(Math.Max(this.Value, other.Value));
    }
}
