using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Data;

public class ShoppingListContext(DbContextOptions<ShoppingListContext> options) : DbContext(options)
{
    public DbSet<ShopList> ShopList => Set<ShopList>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<ShopList>().HasIndex(x => x.Description).IsUnique();
        builder.Entity<ShopList>().Property(x => x.Budget).HasPrecision(18, 2);
    }
}
