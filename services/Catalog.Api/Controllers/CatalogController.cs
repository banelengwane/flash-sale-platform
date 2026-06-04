
using Catalog.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogController : ControllerBase
    {
      public readonly IProductRepository _repository;

      public CatalogController(IProductRepository repository)
      {
        _repository = repository;
      }

      [HttpGet("{id}")]
      public async Task<ActionResult<Models.Product>> GetProductById(int id)
    {
      var product = await _repository.GetByIdAsync(id);
      if(product == null) return NotFound();
      return Ok(product);
    }
  }
}