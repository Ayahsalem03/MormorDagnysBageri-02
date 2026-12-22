using Client.Configuration;
using Client.Entities;
using Microsoft.EntityFrameworkCore;

namespace Client.Data;

public class BakeryDbContext(DbContextOptions<BakeryDbContext> options)
    : DbContext(options)
{
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new AddressConfiguration());
        modelBuilder.ApplyConfiguration(new SupplierConfiguration());
        modelBuilder.ApplyConfiguration(new IngredientConfiguration());
    }
}