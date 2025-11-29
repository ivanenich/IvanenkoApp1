using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lope.Models
{
    /// <summary>
    /// Перечисление ролей пользователей в системе
    /// </summary>
    public enum UserRole
    {
        Guest = 0,      // Гость - только просмотр товаров
        Client = 1,     // Клиент - просмотр и заказ товаров
        Manager = 2,    // Менеджер - управление товарами и заказами
        Admin = 3       // Администратор - полный доступ
    }

    /// <summary>
    /// Модель пользователя системы
    /// </summary>
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; } = UserRole.Client;

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Проверяет, является ли пользователь гостем
        /// </summary>
        [NotMapped]
        public bool IsGuest => Role == UserRole.Guest;

        /// <summary>
        /// Проверяет, имеет ли пользователь права администратора
        /// </summary>
        [NotMapped]
        public bool IsAdmin => Role == UserRole.Admin;

        /// <summary>
        /// Проверяет, имеет ли пользователь права менеджера или выше
        /// </summary>
        [NotMapped]
        public bool CanManageProducts => Role >= UserRole.Manager;
    }
}

