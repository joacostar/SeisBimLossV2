using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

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
}
