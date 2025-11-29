using Lope.Models;
using BCrypt.Net;

namespace Lope.Data
{
    /// <summary>
    /// Инициализатор базы данных с тестовыми данными
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>
        /// Инициализирует базу данных и заполняет тестовыми данными
        /// </summary>
        public static void Initialize()
        {
            using var context = new ShoeStoreContext();
            
            // Создаем базу данных, если её нет
            context.Database.EnsureCreated();

            // Если данные уже есть, пропускаем инициализацию
            if (context.Users.Any())
            {
                return;
            }

            // Добавляем пользователей
            var users = new List<User>
            {
                new User
                {
                    Login = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = UserRole.Admin,
                    FullName = "Администратор Системы"
                },
                new User
                {
                    Login = "manager",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("manager123"),
                    Role = UserRole.Manager,
                    FullName = "Иванов Иван Иванович"
                },
                new User
                {
                    Login = "client",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("client123"),
                    Role = UserRole.Client,
                    FullName = "Петрова Мария Сергеевна"
                },
                new User
                {
                    Login = "guest",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("guest"),
                    Role = UserRole.Guest,
                    FullName = "Гость"
                }
            };

            context.Users.AddRange(users);

            // Добавляем товары
            var products = new List<Product>
            {
                new Product
                {
                    Name = "Кроссовки Nike Air Max",
                    Category = "Кроссовки",
                    Description = "Легкие и удобные кроссовки для повседневной носки с технологией Air Max",
                    Manufacturer = "Nike",
                    Supplier = "ООО \"СпортИмпорт\"",
                    Price = 12500.00m,
                    Unit = "пар",
                    StockQuantity = 25,
                    Discount = 10,
                    ImagePath = "/Resources/Images/nike_airmax.png"
                },
                new Product
                {
                    Name = "Туфли мужские классические",
                    Category = "Туфли",
                    Description = "Элегантные мужские туфли из натуральной кожи для деловых встреч",
                    Manufacturer = "Ecco",
                    Supplier = "ООО \"ОбувьОпт\"",
                    Price = 8900.00m,
                    Unit = "пар",
                    StockQuantity = 15,
                    Discount = 0,
                    ImagePath = "/Resources/Images/classic_shoes.png"
                },
                new Product
                {
                    Name = "Сапоги женские зимние",
                    Category = "Сапоги",
                    Description = "Теплые зимние сапоги с натуральным мехом внутри",
                    Manufacturer = "Rieker",
                    Supplier = "ООО \"ЗимаОбувь\"",
                    Price = 15700.00m,
                    Unit = "пар",
                    StockQuantity = 10,
                    Discount = 15,
                    ImagePath = "/Resources/Images/winter_boots.png"
                },
                new Product
                {
                    Name = "Кеды Converse All Star",
                    Category = "Кеды",
                    Description = "Классические кеды Converse - культовая модель для молодежи",
                    Manufacturer = "Converse",
                    Supplier = "ООО \"СпортИмпорт\"",
                    Price = 6500.00m,
                    Unit = "пар",
                    StockQuantity = 40,
                    Discount = 5,
                    ImagePath = "/Resources/Images/converse.png"
                },
                new Product
                {
                    Name = "Босоножки летние",
                    Category = "Босоножки",
                    Description = "Легкие летние босоножки на небольшом каблуке",
                    Manufacturer = "Tamaris",
                    Supplier = "ООО \"ЛетоОбувь\"",
                    Price = 4200.00m,
                    Unit = "пар",
                    StockQuantity = 30,
                    Discount = 20,
                    ImagePath = "/Resources/Images/sandals.png"
                },
                new Product
                {
                    Name = "Ботинки демисезонные",
                    Category = "Ботинки",
                    Description = "Универсальные ботинки для весны и осени из искусственной кожи",
                    Manufacturer = "Geox",
                    Supplier = "ООО \"ОбувьОпт\"",
                    Price = 9800.00m,
                    Unit = "пар",
                    StockQuantity = 18,
                    Discount = 0,
                    ImagePath = "/Resources/Images/boots.png"
                },
                new Product
                {
                    Name = "Кроссовки Adidas Ultraboost",
                    Category = "Кроссовки",
                    Description = "Беговые кроссовки с технологией Boost для максимального комфорта",
                    Manufacturer = "Adidas",
                    Supplier = "ООО \"СпортИмпорт\"",
                    Price = 14900.00m,
                    Unit = "пар",
                    StockQuantity = 20,
                    Discount = 0,
                    ImagePath = "/Resources/Images/adidas_ultraboost.png"
                },
                new Product
                {
                    Name = "Мокасины мужские",
                    Category = "Мокасины",
                    Description = "Удобные мокасины из натуральной замши для повседневной носки",
                    Manufacturer = "Clarks",
                    Supplier = "ООО \"ОбувьОпт\"",
                    Price = 7300.00m,
                    Unit = "пар",
                    StockQuantity = 12,
                    Discount = 10,
                    ImagePath = "/Resources/Images/moccasins.png"
                },
                new Product
                {
                    Name = "Сланцы пляжные",
                    Category = "Сланцы",
                    Description = "Легкие пляжные сланцы с противоскользящей подошвой",
                    Manufacturer = "Crocs",
                    Supplier = "ООО \"ЛетоОбувь\"",
                    Price = 2100.00m,
                    Unit = "пар",
                    StockQuantity = 50,
                    Discount = 0,
                    ImagePath = "/Resources/Images/flip_flops.png"
                },
                new Product
                {
                    Name = "Туфли женские на каблуке",
                    Category = "Туфли",
                    Description = "Элегантные женские туфли на высоком каблуке для особых случаев",
                    Manufacturer = "Guess",
                    Supplier = "ООО \"ОбувьОпт\"",
                    Price = 11200.00m,
                    Unit = "пар",
                    StockQuantity = 8,
                    Discount = 25,
                    ImagePath = "/Resources/Images/heels.png"
                }
            };

            context.Products.AddRange(products);

            // Добавляем пункты выдачи
            var pickupPoints = new List<PickupPoint>
            {
                new PickupPoint { Code = 420151, City = "г. Лесной", Street = "ул. Вишневая", HouseNumber = 32 },
                new PickupPoint { Code = 125061, City = "г. Лесной", Street = "ул. Подгорная", HouseNumber = 8 },
                new PickupPoint { Code = 630370, City = "г. Лесной", Street = "ул. Шоссейная", HouseNumber = 24 },
                new PickupPoint { Code = 400562, City = "г. Лесной", Street = "ул. Зеленая", HouseNumber = 32 },
                new PickupPoint { Code = 614510, City = "г. Лесной", Street = "ул. Маяковского", HouseNumber = 47 },
                new PickupPoint { Code = 410542, City = "г. Лесной", Street = "ул. Светлая", HouseNumber = 46 },
                new PickupPoint { Code = 620839, City = "г. Лесной", Street = "ул. Цветочная", HouseNumber = 8 },
                new PickupPoint { Code = 443890, City = "г. Лесной", Street = "ул. Коммунистическая", HouseNumber = 1 },
                new PickupPoint { Code = 603379, City = "г. Лесной", Street = "ул. Спортивная", HouseNumber = 46 },
                new PickupPoint { Code = 603721, City = "г. Лесной", Street = "ул. Гоголя", HouseNumber = 41 },
                new PickupPoint { Code = 410172, City = "г. Лесной", Street = "ул. Северная", HouseNumber = 13 },
                new PickupPoint { Code = 614611, City = "г. Лесной", Street = "ул. Молодежная", HouseNumber = 50 },
                new PickupPoint { Code = 454311, City = "г. Лесной", Street = "ул. Новая", HouseNumber = 19 },
                new PickupPoint { Code = 660007, City = "г. Лесной", Street = "ул. Октябрьская", HouseNumber = 19 },
                new PickupPoint { Code = 603036, City = "г. Лесной", Street = "ул. Садовая", HouseNumber = 4 },
                new PickupPoint { Code = 394060, City = "г. Лесной", Street = "ул. Фрунзе", HouseNumber = 43 },
                new PickupPoint { Code = 410661, City = "г. Лесной", Street = "ул. Школьная", HouseNumber = 50 },
                new PickupPoint { Code = 625590, City = "г. Лесной", Street = "ул. Коммунистическая", HouseNumber = 20 },
                new PickupPoint { Code = 625683, City = "г. Лесной", Street = "ул. 8 Марта", HouseNumber = 0 },
                new PickupPoint { Code = 450983, City = "г. Лесной", Street = "ул. Комсомольская", HouseNumber = 26 },
                new PickupPoint { Code = 394782, City = "г. Лесной", Street = "ул. Чехова", HouseNumber = 3 },
                new PickupPoint { Code = 603002, City = "г. Лесной", Street = "ул. Дзержинского", HouseNumber = 28 },
                new PickupPoint { Code = 450558, City = "г. Лесной", Street = "ул. Набережная", HouseNumber = 30 },
                new PickupPoint { Code = 344288, City = "г. Лесной", Street = "ул. Чехова", HouseNumber = 1 },
                new PickupPoint { Code = 614164, City = "г. Лесной", Street = "ул. Степная", HouseNumber = 30 },
                new PickupPoint { Code = 394242, City = "г. Лесной", Street = "ул. Коммунистическая", HouseNumber = 43 },
                new PickupPoint { Code = 660540, City = "г. Лесной", Street = "ул. Солнечная", HouseNumber = 25 },
                new PickupPoint { Code = 125837, City = "г. Лесной", Street = "ул. Шоссейная", HouseNumber = 40 },
                new PickupPoint { Code = 125703, City = "г. Лесной", Street = "ул. Партизанская", HouseNumber = 49 },
                new PickupPoint { Code = 625283, City = "г. Лесной", Street = "ул. Победы", HouseNumber = 46 },
                new PickupPoint { Code = 614753, City = "г. Лесной", Street = "ул. Полевая", HouseNumber = 35 },
                new PickupPoint { Code = 426030, City = "г. Лесной", Street = "ул. Маяковского", HouseNumber = 44 },
                new PickupPoint { Code = 450375, City = "г. Лесной", Street = "ул. Клубная", HouseNumber = 44 },
                new PickupPoint { Code = 625560, City = "г. Лесной", Street = "ул. Некрасова", HouseNumber = 12 },
                new PickupPoint { Code = 630201, City = "г. Лесной", Street = "ул. Комсомольская", HouseNumber = 17 },
                new PickupPoint { Code = 190949, City = "г. Лесной", Street = "ул. Мичурина", HouseNumber = 26 }
            };

            context.PickupPoints.AddRange(pickupPoints);
            context.SaveChanges();
        }

        /// <summary>
        /// Проверяет учетные данные пользователя
        /// </summary>
        public static User? ValidateUser(string login, string password)
        {
            using var context = new ShoeStoreContext();
            var user = context.Users.FirstOrDefault(u => u.Login == login);
            
            if (user == null)
            {
                return null;
            }

            if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return user;
            }

            return null;
        }

        /// <summary>
        /// Создает гостевого пользователя (без сохранения в БД)
        /// </summary>
        public static User CreateGuestUser()
        {
            return new User
            {
                Id = 0,
                Login = "guest",
                FullName = "Гость",
                Role = UserRole.Guest
            };
        }
    }
}

