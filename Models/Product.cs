using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lope.Models
{
    /// <summary>
    /// Модель товара (обувь)
    /// </summary>
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Supplier { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(20)]
        public string Unit { get; set; } = "пар";

        [Required]
        public int StockQuantity { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal Discount { get; set; } = 0;

        [MaxLength(500)]
        public string ImagePath { get; set; } = string.Empty;

        /// <summary>
        /// Вычисляемая цена с учетом скидки
        /// </summary>
        [NotMapped]
        public decimal DiscountedPrice => Price * (1 - Discount / 100);

        /// <summary>
        /// Форматированная цена для отображения
        /// </summary>
        [NotMapped]
        public string FormattedPrice => $"{Price:N2} ₽";

        /// <summary>
        /// Форматированная цена со скидкой для отображения
        /// </summary>
        [NotMapped]
        public string FormattedDiscountedPrice => $"{DiscountedPrice:N2} ₽";

        /// <summary>
        /// Проверяет, есть ли товар в наличии
        /// </summary>
        [NotMapped]
        public bool IsInStock => StockQuantity > 0;

        /// <summary>
        /// Проверяет, есть ли скидка на товар
        /// </summary>
        [NotMapped]
        public bool HasDiscount => Discount > 0;
    }
}

