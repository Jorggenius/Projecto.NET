using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var e = modelBuilder.Entity<Product>();

            // ====== OPCIÓN A: tabla con nombre "raro" 'dbo.Products.' (queda [dbo].[dbo.Products.]) ======
            e.ToTable("dbo.Products.", tb => tb.ExcludeFromMigrations());

            // ====== OPCIÓN B: tabla normal 'Products' en esquema dbo ======
            // e.ToTable("Products", "dbo");

            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(120);
            e.Property(p => p.Description).HasMaxLength(300);
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            e.Property(p => p.Stock);
            e.Property(p => p.Active);
        }
    }
}
