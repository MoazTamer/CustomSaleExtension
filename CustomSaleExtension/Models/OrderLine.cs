using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomSaleExtension.Models
{
    public class OrderLine
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SaleOrderId { get; set; }

        [ForeignKey("SaleOrderId")]
        public virtual SaleOrder? SaleOrder { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
    }

}
