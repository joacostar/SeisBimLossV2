using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace InventoryCreator.PerformanceModel
{
    public enum ObjectColorCriteria
    {
        None,
        ByDamageState,
        ByRepairCost,
        ByRepairCostContribution,
        ByEal,
        ByEalContribution
    }

    public class ResultCategory<T> where T : IComparable<T> //TODO: add quantity of elements in category
    {
        public int CategoryNumber { get; set; }
        public Color CategoryColor { get; set; }
        public T RangeStart { get; set; }
        public T RangeEnd { get; set; }
        public string? CategoryAlias { get; set; }
        public bool RangeIsPercentage { get; set; } = false;

        public ResultCategory(int number, Color color, T rangeStart, T rangeEnd)
        {
            //if (rangeStart.CompareTo(rangeEnd) == 0 && (rangeStart is double || rangeStart is float)){
            //    throw new ArgumentException("Type must be enum or int");
            //} //TODO: this crashes the program because sometimes the ranges will just be zeroes
            CategoryNumber = number;
            CategoryColor = color;
            RangeStart = rangeStart;
            RangeEnd = rangeEnd;
        }

        public ResultCategory() { }

        public ResultCategory(int number, Color color, T discreteCategory)
        {
            if (discreteCategory is double || discreteCategory is float)
            {
                throw new ArgumentException("Type must be enum or int to create discrete category.");
            }
            CategoryNumber = number;
            CategoryColor = color;
            RangeStart = discreteCategory;
            RangeEnd = discreteCategory;
        }

        public bool IsDiscrete() => RangeStart.CompareTo(RangeEnd) == 0;
        public T? GetCategory() => IsDiscrete() ? RangeStart : default;
        
        public bool ContainsValue(T value)
        {
            return IsDiscrete() switch
            {
                true => RangeStart.CompareTo(value) == 0,
                false => RangeStart.CompareTo(value) <= 0 && RangeEnd.CompareTo(value) >= 0,
            };
        }

        public override string ToString() => CategoryAlias switch
        {
            string alias => alias,
            _ => !RangeIsPercentage ? $"{RangeStart:F3} - {RangeEnd:F3}" : $"{RangeStart:P1} - {RangeEnd:P1}",
        };

    }

    public record Interval(double IntervalStart, double IntervalEnd);

    //public static Interval ToIntervals(this double[], int intervalNum)
    //{

    //}

    public static class ResultCategoryExtension
    {
        /// <summary>
        /// Return n categories.
        /// </summary>
        /// <param name="categoryIntervals">Interval limits (n values)</param>
        /// <param name="colors">Color for each category (n values)</param>
        /// <param name="rangeIsPercentage"></param>
        /// <returns></returns>
        public static List<ResultCategory<double>> DefineCategories(this List<Interval> categoryIntervals, List<Color> colors, bool rangeIsPercentage = false)
        {
            int categoriesNum = categoryIntervals.Count;
            List<ResultCategory<double>> categories = [];

            for (int i = 0; i < categoriesNum; i++)
            {
                categories.Add(new ResultCategory<double>
                {
                    CategoryNumber = i,
                    CategoryColor = colors[i],
                    RangeStart = categoryIntervals[i].IntervalStart,
                    RangeEnd = categoryIntervals[i].IntervalEnd,
                    RangeIsPercentage = rangeIsPercentage
                });
            }

            return categories;
        }

        public static List<ResultCategory<double>> GetCategories(this double[] propRange, bool isPactLossInPercentage = false)
        {
            if (propRange.Length == 0)
            {
                return [];
            }
            double epsilon = 0.02;
            double max = (1 + epsilon) * propRange.Max();
            double min = (1 - epsilon) * propRange.Min();
            double interval = max - min;
            double noInfoUpperThreshold = min switch
            {
                double d when d >= 0.0 => -0.001,
                _ => 1.001 * min
            };
            List<Interval> intervals =
            [
                new Interval(double.NegativeInfinity, noInfoUpperThreshold),
                new Interval(min, min + 0.25 * interval),
                new Interval(min + 0.25 * interval, min + 0.50 * interval),
                new Interval(min + 0.50 * interval, min + 0.75 * interval),
                new Interval(min + 0.75 * interval, max)
            ];

            List<Color> colors =
            [
                Colors.White,
                Colors.Aqua,
                Colors.LimeGreen,
                Colors.Yellow,
                Colors.Red
            ];

            List<ResultCategory<double>> categories = intervals.DefineCategories(colors, isPactLossInPercentage);

            return categories;
        }
    }
}
