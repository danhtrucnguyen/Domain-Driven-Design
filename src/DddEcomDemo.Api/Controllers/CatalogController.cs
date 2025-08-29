using DddEcomDemo.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace DddEcomDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CatalogController : ControllerBase
{
    private readonly IProductRepository _repo;
    public CatalogController(IProductRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult GetAll()
        => Ok(_repo.All().Select(p => new
        {
            p.Id,
            p.Sku,
            p.Name,
            Price = p.Price.ToString()
        }));
}
