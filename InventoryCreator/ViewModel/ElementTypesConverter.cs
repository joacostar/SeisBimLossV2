using HelixToolkit.Wpf;
using InventoryCreator.PerformanceModel;
using InventoryCreator.PerformanceModel.InventoryClasses;
using InventoryCreator.PerformanceModel.SeismicLoss;
using InventoryCreator.View.UserControls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using Xbim.Common.Metadata;
using Xbim.Presentation;

namespace InventoryCreator.ViewModel
{
    public class ElementTypesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is IfcElementOverview et) ? $"{et.ElementClass}" : "Express Type";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class TypesQuantityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is IfcElementOverview et) ? $" ({et.ElementClassCount})" : " (0)";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class NumberOfSelectedItemsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is EntitySelection selection)
                    ? $"{selection.ToList().Count()}"
                    : "0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class NumberOfSelectedInventoryItemsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is ObservableCollection<InventoryItem> selection)
                    ? $"{selection.ToList().Count()}"
                    : "0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class PhysicalUnitStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                "METRE" => "m",
                "SQUAREMETRE" => System.Uri.UnescapeDataString("m\x00B2"),
                "EACH" => "",
                _ => ""
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class TextDoubleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (Double.TryParse(value as string, out double result))
            {
                return result;
            }
            else
            {
                return DependencyProperty.UnsetValue;
            }
        }
    }

    public class LossQuantityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is ILossQuantity lossQuantity) ? lossQuantity.Value : null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (Double.TryParse(value as string, out double result)) //TODO: this is not correct, it should return a correct type
            {
                return result;
            }
            else
            {
                return DependencyProperty.UnsetValue;
            }
        }
    }

    public class ColorCategoriesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var categories = value as IList<ResultCategory<double>>;
            if (categories is null)
            {
                throw new NotImplementedException();
            }
            else
            {
                return categories.Select(c => c.ToString())
                                 .ToList();
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ColorCategoriesToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var categories = value as IList<ResultCategory<double>>;
            if (categories is null)
            {
                throw new NotImplementedException();
            }
            else
            {
                return BrushHelper.CreateSteppedGradientBrush(categories.Select(c => c.CategoryColor).ToList(), false);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
