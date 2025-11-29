using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Lope.Converters
{
    /// <summary>
    /// Конвертер пути изображения в BitmapImage
    /// </summary>
    public class ImagePathConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string imagePath && !string.IsNullOrEmpty(imagePath))
            {
                try
                {
                    string fullPath = imagePath;
                    
                    // Если путь относительный, добавляем базовый путь
                    if (!Path.IsPathRooted(imagePath))
                    {
                        fullPath = Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory, 
                            imagePath.TrimStart('/').Replace('/', '\\'));
                    }

                    if (File.Exists(fullPath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                        bitmap.DecodePixelWidth = 300; // Оптимизация памяти
                        bitmap.EndInit();
                        bitmap.Freeze(); // Для потокобезопасности
                        return bitmap;
                    }
                }
                catch
                {
                    // Если ошибка - возвращаем null (покажется заглушка)
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер для видимости заглушки изображения
    /// </summary>
    public class ImagePlaceholderVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string imagePath && !string.IsNullOrEmpty(imagePath))
            {
                string fullPath = imagePath;
                if (!Path.IsPathRooted(imagePath))
                {
                    fullPath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        imagePath.TrimStart('/').Replace('/', '\\'));
                }

                if (File.Exists(fullPath))
                {
                    return System.Windows.Visibility.Collapsed;
                }
            }
            return System.Windows.Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

