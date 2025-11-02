using CustomSaleExtension.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomSaleExtension.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<SaleOrder> SaleOrders { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }
        public DbSet<SystemSettings> SystemSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // إعدادات العلاقات
            modelBuilder.Entity<SaleOrder>()
                .HasOne(s => s.Partner)
                .WithMany(p => p.SaleOrders)
                .HasForeignKey(s => s.PartnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderLine>()
                .HasOne(ol => ol.SaleOrder)
                .WithMany(so => so.OrderLines)
                .HasForeignKey(ol => ol.SaleOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Partner>().HasData(
                new Partner { Id = 1, Name = "Test 1", Email = "client1@example.com", Phone = "0123456789" },
                new Partner { Id = 2, Name = "Test 2", Email = "client2@example.com", Phone = "0123456790" }
            );

            modelBuilder.Entity<SystemSettings>().HasData(
                new SystemSettings { Id = 1, ReturnDaysLimit = 30, LastUpdated = DateTime.Now }
            );
        }
    }
}
