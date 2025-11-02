using System.ComponentModel.DataAnnotations;

namespace CustomSaleExtension.Models
{
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(50)]
        public string? Phone { get; set; }

        public virtual ICollection<SaleOrder> SaleOrders { get; set; } = new List<SaleOrder>();
    }

}
