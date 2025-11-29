using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Lope.Models;

namespace Lope.Converters
{
    /// <summary>
    /// Конвертер для фона карточки товара в зависимости от условий
    /// Скидка > 15%: #2E8B57 (зеленый)
    /// Нет в наличии: голубой фон
    /// </summary>
    public class ProductCardBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Product product)
            {
                // Нет в наличии - голубой фон
                if (product.StockQuantity <= 0)
                {
                    return new SolidColorBrush(Color.FromRgb(173, 216, 230)); // LightBlue
                }
                
                // Скидка > 15% - зеленый фон
                if (product.Discount > 15)
                {
                    return new SolidColorBrush(Color.FromRgb(46, 139, 87)); // #2E8B57
                }
            }
            
            // По умолчанию - белый фон
            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер для цвета текста на карточке (белый для темного фона)
    /// </summary>
    public class ProductCardTextColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Product product)
            {
                // Для скидки > 15% - белый текст
                if (product.Discount > 15 && product.StockQuantity > 0)
                {
                    return new SolidColorBrush(Colors.White);
                }
            }
            
            return new SolidColorBrush(Color.FromRgb(44, 62, 80)); // TextPrimary
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер для цвета вторичного текста на карточке
    /// </summary>
    public class ProductCardSecondaryTextColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Product product)
            {
                if (product.Discount > 15 && product.StockQuantity > 0)
                {
                    return new SolidColorBrush(Color.FromArgb(200, 255, 255, 255));
                }
            }
            
            return new SolidColorBrush(Color.FromRgb(127, 140, 141)); // TextSecondary
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер для перечеркнутой цены (красный цвет если есть скидка)
    /// </summary>
    public class OriginalPriceColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool hasDiscount && hasDiscount)
            {
                return new SolidColorBrush(Colors.Red);
            }
            return new SolidColorBrush(Color.FromRgb(127, 140, 141));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Мультиконвертер для передачи объекта Product в конвертеры
    /// </summary>
    public class ProductToSelfConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

