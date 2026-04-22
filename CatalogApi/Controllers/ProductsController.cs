using System.Threading.Tasks;
using CatalogApi.Common.Dtos.Request;
using CatalogApi.Common.Dtos.Request.Products;
using CatalogApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IUnitOfWork uow) : ControllerBase
{
	readonly IUnitOfWork _uow = uow;

	[HttpGet]
	public async Task<IActionResult> GetAll([FromQuery] GetProductsPaginatedRequestDto query)
	{
		var products = await _uow.ProductRepository.GetAllPaginatedAsync(query.PageNumber, query.PageSize, query.MinPrice, query.MaxPrice);
		return Ok(new
		{
			data = products,
			pagination = new
			{
				products.TotalCount,
				products.PageSize,
				products.CurrentPage,
				products.TotalPages,
				products.HasNext,
				products.HasPrevious
			}
		});
	}

	[HttpGet("{id}")]
	public IActionResult GetById(int id)
	{
		return Ok("");
	}

	[HttpPost]
	public IActionResult Create([FromBody] ProductRequestDto product)
	{
		// _uow.ProductRepository.Create(product);
		return Ok("");
	}

	[HttpPut("{id}")]
	public IActionResult Update(int id)
	{
		return NoContent();
	}

	[HttpDelete("{id}")]
	public IActionResult Delete(int id)
	{
		return NoContent();
	}
}
