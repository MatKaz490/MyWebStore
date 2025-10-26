using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.Data;
using WebStore.Services;
using WebStore.Services.Mapping;
using WebStore.ViewModels;
using Xunit;

public class ProductServiceUnitTests
{
    private static (ProductService svc, WebStoreDbContext db) Make()
    {
        var opt = new DbContextOptionsBuilder<WebStoreDbContext>().UseInMemoryDatabase("test-db").Options;
        var db = new WebStoreDbContext(opt);
        var cfg = new MapperConfiguration(c => c.AddProfile(new MainProfile()));
        var mapper = cfg.CreateMapper();
        var svc = new ProductService(db, mapper);
        return (svc, db);
    }

    [Fact]
    public async Task AddOrUpdate_Creates_Product()
    {
        var (svc, _) = Make();
        var vm = await svc.AddOrUpdateProductAsync(new AddOrUpdateProductVm{ Sku="T-1", Name="Test", Price=10m, Active=true});
        vm.Should().NotBeNull();
        vm.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetProduct_By_Filter_Works()
    {
        var (svc, _) = Make();
        await svc.AddOrUpdateProductAsync(new AddOrUpdateProductVm{ Sku="X", Name="Monitor Dell 32", Price=2000m, Active=true});
        var vm = await svc.GetProductAsync(p => p.Name == "Monitor Dell 32");
        vm.Should().NotBeNull();
        vm!.Name.Should().Be("Monitor Dell 32");
    }

    [Fact]
    public async Task GetProducts_Filter_Range_Works()
    {
        var (svc, _) = Make();
        await svc.AddOrUpdateProductAsync(new AddOrUpdateProductVm{ Sku="A", Name="A", Price=1m, Active=true});
        await svc.AddOrUpdateProductAsync(new AddOrUpdateProductVm{ Sku="B", Name="B", Price=2m, Active=true});
        var list = await svc.GetProductsAsync(p => p.Id >= 1 && p.Id <= 2);
        list.Should().NotBeEmpty();
    }
}
