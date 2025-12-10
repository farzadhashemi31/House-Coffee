using HCafe.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HCafe.Data.DbContxt;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){}

    public DbSet<Menu> Menus { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductDetail> ProductDetails { get; set; }
    public DbSet<ArtificialAdditive> ArtificialAdditives { get; set; }
    public DbSet<NaturalAdditive> NaturalAdditives { get; set; }
    public DbSet<AboutUs> AboutUs { get; set; }
    public DbSet<CoffeeRoast> CoffeeRoasts { get; set; }
}