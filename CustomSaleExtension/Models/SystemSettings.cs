using System.ComponentModel.DataAnnotations;

namespace CustomSaleExtension.Models
{
    public class SystemSettings
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ReturnDaysLimit { get; set; } = 30;

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

}
