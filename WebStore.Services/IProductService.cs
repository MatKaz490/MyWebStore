using System.Linq.Expressions;
using WebStore.ViewModels;
namespace WebStore.Services;
public interface IProductService
{
    Task<List<ProductVm>> GetAllAsync(CancellationToken ct=default);
    Task<ProductVm?> GetAsync(int id, CancellationToken ct=default);
    Task<ProductVm> CreateAsync(CreateProductDto dto, CancellationToken ct=default);
    Task<(List<ProductVm> Items, int Total)> QueryAsync(string? q, int skip, int take, CancellationToken ct=default);
    Task<ProductVm> AddOrUpdateProductAsync(AddOrUpdateProductVm vm, CancellationToken ct=default);
    Task<ProductVm?> GetProductAsync(Expression<Func<WebStore.Model.Entities.Product,bool>> filter, CancellationToken ct=default);
    Task<List<ProductVm>> GetProductsAsync(Expression<Func<WebStore.Model.Entities.Product,bool>>? filter=null, CancellationToken ct=default);
    Task<bool> DeleteAsync(int id, CancellationToken ct=default);
}
