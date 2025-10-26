using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.Data;
using WebStore.Model.Entities;
using WebStore.ViewModels;

namespace WebStore.Web.Controllers;

[ApiController, Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly WebStoreDbContext _db;
    public CategoriesController(WebStoreDbContext db)=>_db=db;

    [HttpGet] public async Task<ActionResult> Get() => Ok(await _db.Categories.AsNoTracking().ToListAsync());
    [HttpPost] public async Task<ActionResult> Post(CreateCategoryDto dto)
    { var c=new Category{ Name=dto.Name }; _db.Add(c); await _db.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new{ id=c.Id}, c); }
}

[ApiController, Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly WebStoreDbContext _db;
    public SuppliersController(WebStoreDbContext db)=>_db=db;

    [HttpGet] public async Task<ActionResult> Get() => Ok(await _db.Suppliers.AsNoTracking().ToListAsync());
    [HttpPost] public async Task<ActionResult> Post(CreateSupplierDto dto)
    { var s=new Supplier{ Name=dto.Name }; _db.Add(s); await _db.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new{ id=s.Id}, s); }
}

[ApiController, Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly WebStoreDbContext _db;
    public OrdersController(WebStoreDbContext db)=>_db=db;

    [HttpGet("{id:int}")]
    public async Task<ActionResult> Get(int id)
    {
        var o = await _db.Orders.AsNoTracking()
            .Include(x=>x.Items).ThenInclude(i=>i.Product)
            .FirstOrDefaultAsync(x=>x.Id==id);
        return o is null ? NotFound() : Ok(o);
    }

    [HttpPost]
    public async Task<ActionResult> Post(CreateOrderDto dto)
    {
        var o = new Order{ CustomerId=dto.CustomerId };
        foreach(var it in dto.Items)
            o.Items.Add(new OrderItem{ ProductId=it.ProductId, Quantity=it.Quantity, UnitPrice=it.UnitPrice });
        _db.Add(o); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id=o.Id }, o);
    }
}
