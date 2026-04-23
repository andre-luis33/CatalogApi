using System.Threading.Tasks;
using CatalogApi.Entities;
using CatalogApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(IUnitOfWork uow) : ControllerBase
{
	readonly IUnitOfWork _uow = uow;

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var categories = await _uow.CategoryRepository.GetAllAsync();
		return Ok(categories);
	}

	[HttpGet("{id}")]
	[Authorize]
	public async Task<IActionResult> GetById(int id)
	{
		var category = await _uow.CategoryRepository.GetByIdAsync(id);
		return Ok(category);
	}

	[HttpPost]
	public IActionResult Create()
	{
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
