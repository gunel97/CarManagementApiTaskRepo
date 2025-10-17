using CarManagementTaskApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagementTaskApi.Data
{
    public class ApplicationDbContext:DbContext
    {   
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options) { }
       
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Car> Cars { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brand>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.HasMany(e => e.Cars).WithOne(b => b.Brand)
                .HasForeignKey(b => b.BrandId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Car>(entity =>
            {
                entity.Property(e => e.Model).HasMaxLength(100);
                entity.Property(e => e.Color).HasMaxLength(50);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            });
        }
    }
}
