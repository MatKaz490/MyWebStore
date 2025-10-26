using Microsoft.AspNetCore.Mvc;
using WebStore.Services;
using WebStore.ViewModels;

namespace WebStore.Web.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _svc;
    public ProductsController(IProductService svc){ _svc=svc; }

    [HttpGet] public async Task<ActionResult<List<ProductVm>>> GetAll() => await _svc.GetAllAsync();

    [HttpGet("query")]
    public async Task<ActionResult<object>> Query([FromQuery] string? q, [FromQuery] int skip=0, [FromQuery] int take=20)
    {
        take = Math.Clamp(take, 1, 200);
        var (items,total) = await _svc.QueryAsync(q, skip, take);
        return Ok(new { total, items, skip, take, q });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductVm>> Get(int id)
        => (await _svc.GetAsync(id)) is { } vm ? vm : NotFound();

    [HttpPost]
    public async Task<ActionResult<ProductVm>> Create([FromBody] CreateProductDto dto)
    {
        var vm = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = vm.Id }, vm);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductVm>> Update(int id, [FromBody] AddOrUpdateProductVm vm)
    {
        vm.Id = id;
        var exists = await _svc.GetAsync(id);
        if (exists is null) return NotFound();
        var res = await _svc.AddOrUpdateProductAsync(vm);
        return Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _svc.DeleteAsync(id) ? NoContent() : NotFound();
}
