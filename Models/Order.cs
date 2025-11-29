using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lope.Models
{
    /// <summary>
    /// Статус заказа
    /// </summary>
    public enum OrderStatus
    {
        Pending = 0,    // Ожидает обработки
        Confirmed = 1,  // Подтвержден
        Shipped = 2,    // Отправлен
        Delivered = 3,  // Доставлен
        Cancelled = 4   // Отменен
    }

    /// <summary>
    /// Модель заказа
    /// </summary>
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Код пункта выдачи
        /// </summary>
        public int? PickupPointCode { get; set; }

        [ForeignKey("PickupPointCode")]
        public PickupPoint? PickupPoint { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Форматированная дата заказа
        /// </summary>
        [NotMapped]
        public string FormattedDate => OrderDate.ToString("dd.MM.yyyy HH:mm");

        /// <summary>
        /// Название статуса на русском
        /// </summary>
        [NotMapped]
        public string StatusName => Status switch
        {
            OrderStatus.Pending => "Ожидает обработки",
            OrderStatus.Confirmed => "Подтвержден",
            OrderStatus.Shipped => "Отправлен",
            OrderStatus.Delivered => "Доставлен",
            OrderStatus.Cancelled => "Отменен",
            _ => "Неизвестно"
        };
    }

    /// <summary>
    /// Модель элемента заказа
    /// </summary>
    [Table("OrderItems")]
    public class OrderItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order? Order { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal AppliedDiscount { get; set; }

        /// <summary>
        /// Итоговая стоимость позиции
        /// </summary>
        [NotMapped]
        public decimal TotalPrice => Quantity * UnitPrice * (1 - AppliedDiscount / 100);
    }

    /// <summary>
    /// Модель элемента корзины (не сохраняется в БД)
    /// </summary>
    public class CartItem
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; } = 1;

        public decimal TotalPrice => Quantity * Product.DiscountedPrice;
        public string FormattedTotalPrice => $"{TotalPrice:N2} ₽";
    }
}

