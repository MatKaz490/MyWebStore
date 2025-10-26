using Microsoft.EntityFrameworkCore;
using WebStore.DAL.Data;
using WebStore.Services;
using WebStore.Model.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(o => o.AddPolicy("dev",
    p => p.WithOrigins("https://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var cs = builder.Configuration.GetConnectionString("Default") ?? "Data Source=webstore-dev.db";
builder.Services.AddDbContext<WebStoreDbContext>(o => o.UseSqlite(cs));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseCors("dev");
app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// SEED bez twardych ID
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WebStoreDbContext>();
    db.Database.Migrate();

    Category? catL = await db.Categories.FirstOrDefaultAsync(x=>x.Name=="Laptops");
    Category? catM = await db.Categories.FirstOrDefaultAsync(x=>x.Name=="Monitors");
    Supplier? supC = await db.Suppliers.FirstOrDefaultAsync(x=>x.Name=="Contoso");
    Supplier? supF = await db.Suppliers.FirstOrDefaultAsync(x=>x.Name=="Fabrikam");

    if (catL is null || catM is null) {
        catL ??= new Category{ Name="Laptops" };
        catM ??= new Category{ Name="Monitors" };
        db.Categories.AddRange(catL, catM);
        await db.SaveChangesAsync();
    }
    if (supC is null || supF is null) {
        supC ??= new Supplier{ Name="Contoso" };
        supF ??= new Supplier{ Name="Fabrikam" };
        db.Suppliers.AddRange(supC, supF);
        await db.SaveChangesAsync();
    }
    if (!db.Customers.Any())
        db.Customers.Add(new Customer{ FirstName="John", LastName="Doe", Email="john@doe" });

    if (!db.Products.Any()){
        db.Products.AddRange(
            new Product{Sku="SKU-1", Name="Alpha", Price=199.99m, Active=true, CategoryId=catL!.Id, SupplierId=supC!.Id},
            new Product{Sku="SKU-2", Name="Beta",  Price=299.99m, Active=true, CategoryId=catM!.Id, SupplierId=supF!.Id}
        );
        await db.SaveChangesAsync();
        foreach (var p in db.Products.AsNoTracking().ToList())
            if (!db.ProductStocks.Any(s=>s.ProductId==p.Id))
                db.ProductStocks.Add(new ProductStock{ ProductId=p.Id, Quantity=10});
        await db.SaveChangesAsync();
    }
}

app.MapFallbackToFile("/index.html");
app.Run();
