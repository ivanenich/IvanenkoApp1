using System.Windows;
using Lope.Data;
using Lope.Models;

namespace Lope
{
    /// <summary>
    /// Главный класс приложения
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Текущий авторизованный пользователь
        /// </summary>
        public static User? CurrentUser { get; set; }

        /// <summary>
        /// Обработчик запуска приложения
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Инициализация базы данных
            DatabaseInitializer.Initialize();
        }
    }
}

