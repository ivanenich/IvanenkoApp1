using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Lope.Converters
{
    /// <summary>
    /// Конвертер для фона статуса наличия товара
    /// </summary>
    public class StockBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isInStock)
            {
                return isInStock 
                    ? new SolidColorBrush(Color.FromRgb(232, 245, 233)) // #E8F5E9 - светло-зеленый
                    : new SolidColorBrush(Color.FromRgb(255, 235, 238)); // #FFEBEE - светло-красный
            }
            return new SolidColorBrush(Color.FromRgb(232, 245, 233));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер для цвета текста статуса наличия товара
    /// </summary>
    public class StockForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isInStock)
            {
                return isInStock 
                    ? new SolidColorBrush(Color.FromRgb(39, 174, 96))  // #27AE60 - зеленый
                    : new SolidColorBrush(Color.FromRgb(231, 76, 60)); // #E74C3C - красный
            }
            return new SolidColorBrush(Color.FromRgb(39, 174, 96));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

