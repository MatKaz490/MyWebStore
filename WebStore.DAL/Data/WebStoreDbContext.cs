using Microsoft.EntityFrameworkCore;
using WebStore.Model.Entities;

namespace WebStore.DAL.Data;
public class WebStoreDbContext : DbContext
{
    public WebStoreDbContext(DbContextOptions<WebStoreDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductStock> ProductStocks => Set<ProductStock>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<StationaryStore> StationaryStores => Set<StationaryStore>();
    public DbSet<StationaryStoreEmployee> StationaryStoreEmployees => Set<StationaryStoreEmployee>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Product
        mb.Entity<Product>(e =>
        {
            e.Property(p => p.Sku).HasMaxLength(50).IsRequired();
            e.Property(p => p.Name).HasMaxLength(200).IsRequired();
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            e.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(p => p.Supplier).WithMany(s => s.Products).HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(p => p.Stock).WithOne(s => s.Product).HasForeignKey<ProductStock>(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
        });
        mb.Entity<Product>().HasIndex(p => p.Sku).IsUnique();

        // Stock
        mb.Entity<ProductStock>(e => { e.Property(x => x.Quantity).HasDefaultValue(0); });

        // Category, Supplier
        mb.Entity<Category>(e => e.Property(x => x.Name).HasMaxLength(100).IsRequired());
        mb.Entity<Supplier>(e => e.Property(x => x.Name).HasMaxLength(150).IsRequired());

        // Customer, Address
        mb.Entity<Customer>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200);
            e.HasMany(x => x.Addresses).WithOne(a => a.Customer).HasForeignKey(a => a.CustomerId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Orders).WithOne(o => o.Customer).HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Cascade);
        });
        mb.Entity<Address>(e =>
        {
            e.Property(x => x.Street).HasMaxLength(200).IsRequired();
            e.Property(x => x.City).HasMaxLength(120).IsRequired();
            e.Property(x => x.PostalCode).HasMaxLength(20).IsRequired();
            e.Property(x => x.Country).HasMaxLength(80).IsRequired();
        });

        // Orders
        mb.Entity<Order>(e => { e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP"); });
        mb.Entity<OrderItem>(e =>
        {
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<Invoice>(e =>
        {
            e.Property(x => x.Number).HasMaxLength(50).IsRequired();
            e.Property(x => x.TotalGross).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Order).WithOne(o => o.Invoice).HasForeignKey<Invoice>(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

        // Stationary store
        mb.Entity<StationaryStore>(e => e.Property(x => x.Name).HasMaxLength(150).IsRequired());
        mb.Entity<StationaryStoreEmployee>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        });
    }
}
