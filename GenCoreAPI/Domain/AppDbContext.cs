using GenCoreAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace GenCoreAPI.Domain
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<PropertyImage> Media { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }
        public DbSet<TenantDocument> TenantDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PropertyImage>()
                .HasIndex(m => new { m.PropertyId, m.FileName })
                .IsUnique();

            modelBuilder.Entity<Property>(entity =>
            {
                entity.Property(p => p.RentAmount)
                      .HasPrecision(12, 2);

                entity.Property(p => p.DepositAmount)
                      .HasPrecision(12, 2);
            });
        }
    }
}
