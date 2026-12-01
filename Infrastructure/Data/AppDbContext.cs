namespace EcommerceApi.Infrastructure.Data;

using EcommerceApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id); //Com "HasKey" indica que é ID unico, proibido repetir
            entity.HasIndex(c => c.Email).IsUnique(); //Mesmo principio acima, só que para email usando "HasIndex"
            entity.Property(c => c.Name).HasMaxLength(150).IsRequired();
            entity.Property(c => c.Document).HasMaxLength(20).IsRequired();
        });
    }
}