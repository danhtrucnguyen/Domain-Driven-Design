using Microsoft.AspNetCore.Mvc;

namespace DddEcomDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        message = "DDD e-commerce demo (Web API, .NET 8)",
        tryEndpoints = new[]
        {
            "GET  /api/catalog",
            "POST /api/orders",
            "GET  /api/orders/{id}"
        }
    });
}
