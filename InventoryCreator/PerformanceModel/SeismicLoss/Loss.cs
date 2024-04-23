using System;
using static Microsoft.Isam.Esent.Interop.EnumeratedColumn;

namespace InventoryCreator.PerformanceModel.SeismicLoss
{
    public interface ILossQuantity
    {
        double Value { get; init; }
    }

    public readonly record struct LossMetric : IComparable, ILossQuantity
    {
        public double Value { get; init; }
        public LossMetric(double Value)
        {
            this.Value = Value;
        }
        public readonly bool IsNonZero() => Value != 0.0;
        public readonly int CompareTo(object? other) //https://learn.microsoft.com/en-us/dotnet/api/system.icomparable?view=net-8.0
            => other switch
            {
                null => 1, //Why?
                LossMetric otherLoss => Value.CompareTo(otherLoss.Value),
                _ => throw new ArgumentException("Object is not a LossMetric")
            };
        public override readonly string ToString() => Value.ToString();
        public static bool operator >(LossMetric r1, LossMetric r2) => r1.Value > r2.Value;
        public static bool operator <(LossMetric r1, LossMetric r2) => r1.Value < r2.Value;
        public static bool operator >=(LossMetric r1, LossMetric r2) => r1.Value >= r2.Value;
        public static bool operator <=(LossMetric r1, LossMetric r2) => r1.Value <= r2.Value;
        public static LossMetric operator +(LossMetric r1, LossMetric r2) => new(r1.Value + r2.Value);
        public static LossMetric operator -(LossMetric r1, LossMetric r2) => new(r1.Value - r2.Value);
        public static LossMetric operator *(LossMetric r1, LossMetric r2) => new(r1.Value * r2.Value);
        public static LossMetric operator /(LossMetric r1, LossMetric r2) => new(r1.Value / r2.Value);
        public static LossMetric operator *(LossMetric r1, int n) => new(r1.Value * n);
        public static LossMetric operator /(LossMetric r1, int n) => new(r1.Value / n);
        public static LossMetric operator *(double d, LossMetric r1) => new(r1.Value * d);
        public static LossMetric operator /(double d, LossMetric r1) => new(r1.Value / d);
    }

    public readonly record struct RelativeFrequency : ILossQuantity
    {
        public double Value { get; init; }
        public RelativeFrequency(double value)
        {
            if (!IsValid(value))
            {
                throw new ArgumentException($"{value} is not a valid relative frequency");
            }
            Value = value;
        }
        
        public static bool operator >(RelativeFrequency r1, RelativeFrequency r2) => r1.Value > r2.Value;
        public static bool operator <(RelativeFrequency r1, RelativeFrequency r2) => r1.Value < r2.Value;
        public static bool operator >=(RelativeFrequency r1, RelativeFrequency r2) => r1.Value >= r2.Value;
        public static bool operator <=(RelativeFrequency r1, RelativeFrequency r2) => r1.Value <= r2.Value;
        public static RelativeFrequency operator +(RelativeFrequency r1, RelativeFrequency r2) => new(r1.Value + r2.Value);
        public static RelativeFrequency operator -(RelativeFrequency r1, RelativeFrequency r2) => new(r1.Value - r2.Value);
        public static bool IsValid(double value)
            => value >= 0.0;
    }

    public readonly record struct CumulativeFrequency : ILossQuantity
    {
        public double Value { get; init; }
        public CumulativeFrequency(double value)
        {
            if (!IsValid(value))
            {
                throw new ArgumentException($"{value} is not a valid cumulative frequency");
            }
            Value = value;
        }
        public static bool IsValid(double value)
            => value >= 0.0;
        public static bool operator >(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value > r2.Value;
        public static bool operator <(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value < r2.Value;
        public static bool operator >=(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value >= r2.Value;
        public static bool operator <=(CumulativeFrequency r1, CumulativeFrequency r2) => r1.Value <= r2.Value;
        public static CumulativeFrequency operator +(CumulativeFrequency r1, CumulativeFrequency r2) => new(r1.Value + r2.Value);
        public static CumulativeFrequency operator -(CumulativeFrequency r1, CumulativeFrequency r2) => new(r1.Value - r2.Value);
    }

    public readonly record struct AnnualFrequency : ILossQuantity
    {
        public double Value { get; init; }
        public AnnualFrequency(double value)
        {
            if (!IsValid(value))
            {
                throw new ArgumentException($"{value} is not a valid cumulative frequency");
            }
            Value = value;
        }
        public static bool IsValid(double value)
            => value >= 0.0;
        public static bool operator >(AnnualFrequency r1, AnnualFrequency r2) => r1.Value > r2.Value;
        public static bool operator <(AnnualFrequency r1, AnnualFrequency r2) => r1.Value < r2.Value;
        public static bool operator >=(AnnualFrequency r1, AnnualFrequency r2) => r1.Value >= r2.Value;
        public static bool operator <=(AnnualFrequency r1, AnnualFrequency r2) => r1.Value <= r2.Value;
        public static AnnualFrequency operator +(AnnualFrequency r1, AnnualFrequency r2) => new(r1.Value + r2.Value);
        public static AnnualFrequency operator -(AnnualFrequency r1, AnnualFrequency r2) => new(r1.Value - r2.Value);
        public static AnnualFrequency operator *(CumulativeFrequency r1, AnnualFrequency f2) => new(r1.Value * f2.Value);
        public static AnnualFrequency operator *(AnnualFrequency r1, double d) => new(r1.Value * d);
        public static AnnualFrequency GetMin(AnnualFrequency r1, AnnualFrequency r2)
            => new(Math.Min(r1.Value, r2.Value));
        public static AnnualFrequency GetMax(AnnualFrequency r1, AnnualFrequency r2)
            => new(Math.Max(r1.Value, r2.Value));
    }

    public readonly record struct AnnualFrequencyInterval : ILossQuantity
    {
        public double Value { get; init; }
        public AnnualFrequencyInterval(double value)
        {
            Value = Math.Abs(value);
        }

        public AnnualFrequencyInterval(AnnualFrequency l, AnnualFrequency r)
        {
            Value = Math.Abs(l.Value - r.Value);
        }

        public override string ToString() => $"{Value:F5}";
        public static AnnualFrequency operator *(CumulativeFrequency c, AnnualFrequencyInterval i) => new(c.Value * i.Value);
    }
}
