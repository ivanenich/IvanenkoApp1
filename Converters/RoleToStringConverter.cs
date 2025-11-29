using System.Globalization;
using System.Windows.Data;
using Lope.Models;

namespace Lope.Converters
{
    /// <summary>
    /// Конвертер роли в строку на русском языке
    /// </summary>
    public class RoleToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is UserRole role)
            {
                return role switch
                {
                    UserRole.Guest => "Гость",
                    UserRole.Client => "Клиент",
                    UserRole.Manager => "Менеджер",
                    UserRole.Admin => "Администратор",
                    _ => "Неизвестно"
                };
            }
            return "Неизвестно";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

