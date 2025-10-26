using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.Data;
using WebStore.Model.Entities;
using WebStore.ViewModels;

namespace WebStore.Services;
public class ProductService : IProductService
{
    private readonly WebStoreDbContext _db;
    private readonly IMapper _mapper;
    public ProductService(WebStoreDbContext db, IMapper mapper){ _db=db; _mapper=mapper; }

    public async Task<List<ProductVm>> GetAllAsync(CancellationToken ct=default) =>
        await _db.Products.AsNoTracking()
            .Select(p => _mapper.Map<ProductVm>(p)).ToListAsync(ct);

    public async Task<ProductVm?> GetAsync(int id, CancellationToken ct=default)
    {
        var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id, ct);
        return p is null ? null : _mapper.Map<ProductVm>(p);
    }

    public async Task<ProductVm> CreateAsync(CreateProductDto dto, CancellationToken ct=default)
    {
        var p = new Product{ Sku=dto.Sku, Name=dto.Name, Price=dto.Price, Active=dto.Active };
        _db.Add(p);
        await _db.SaveChangesAsync(ct);
        return _mapper.Map<ProductVm>(p);
    }

    public async Task<(List<ProductVm> Items, int Total)> QueryAsync(string? q, int skip, int take, CancellationToken ct=default)
    {
        var qry = _db.Products.AsNoTracking();
        if(!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            qry = qry.Where(p => EF.Functions.Like(p.Name, $"%{q}%") || EF.Functions.Like(p.Sku, $"%{q}%"));
        }
        var total = await qry.CountAsync(ct);
        var items = await qry.OrderBy(p=>p.Id).Skip(skip).Take(take)
            .Select(p => _mapper.Map<ProductVm>(p)).ToListAsync(ct);
        return (items,total);
    }

    public async Task<ProductVm> AddOrUpdateProductAsync(AddOrUpdateProductVm vm, CancellationToken ct=default)
    {
        if (vm is null) throw new ArgumentNullException(nameof(vm));
        var entity = _mapper.Map<Product>(vm);
        if (vm.Id.HasValue && vm.Id.Value > 0) _db.Products.Update(entity); else _db.Products.Add(entity);
        await _db.SaveChangesAsync(ct);
        return _mapper.Map<ProductVm>(entity);
    }

    public async Task<ProductVm?> GetProductAsync(Expression<Func<Product,bool>> filter, CancellationToken ct=default)
    {
        if (filter is null) throw new ArgumentNullException(nameof(filter));
        var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(filter, ct);
        return p is null ? null : _mapper.Map<ProductVm>(p);
    }

    public async Task<List<ProductVm>> GetProductsAsync(Expression<Func<Product,bool>>? filter=null, CancellationToken ct=default)
    {
        var q = _db.Products.AsNoTracking().AsQueryable();
        if (filter is not null) q = q.Where(filter);
        return await q.Select(p => _mapper.Map<ProductVm>(p)).ToListAsync(ct);
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct=default)
    {
        var e = await _db.Products.FirstOrDefaultAsync(p=>p.Id==id, ct);
        if(e is null) return false;
        _db.Products.Remove(e);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
