using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomSaleExtension.Models
{
    public class SaleOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int PartnerId { get; set; }

        [ForeignKey("PartnerId")]
        public virtual Partner? Partner { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountTotal { get; set; }

        [MaxLength(500)]
        public string? DeliveryNote { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime? ReturnDate { get; set; }

        public bool IsReturned { get; set; } = false;

        public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    }
}
