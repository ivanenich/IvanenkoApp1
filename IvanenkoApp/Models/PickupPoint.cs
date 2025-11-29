using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lope.Models
{
    /// <summary>
    /// Модель пункта выдачи заказов
    /// </summary>
    [Table("PickupPoints")]
    public class PickupPoint
    {
        [Key]
        public int Code { get; set; }

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Street { get; set; } = string.Empty;

        [Required]
        public int HouseNumber { get; set; }

        /// <summary>
        /// Полный адрес для отображения
        /// </summary>
        [NotMapped]
        public string FullAddress => $"{City}, {Street}, {HouseNumber}";

        /// <summary>
        /// Краткий адрес
        /// </summary>
        [NotMapped]
        public string ShortAddress => $"{Street}, {HouseNumber}";

        public override string ToString() => FullAddress;
    }
}

