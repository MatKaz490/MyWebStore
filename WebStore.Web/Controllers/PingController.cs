using Microsoft.AspNetCore.Mvc;
namespace WebStore.Web.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    [HttpGet] public IActionResult Get() => Ok(new { status="ok", ts=DateTime.UtcNow });
}
