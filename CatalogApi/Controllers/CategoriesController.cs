using CatalogApi.Entities;
using CatalogApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(IUnitOfWork uow) : ControllerBase
{
	readonly IUnitOfWork _uow = uow;

	[HttpGet]
	public IActionResult GetAll()
	{
		var categories = _uow.CategoryRepository.GetAll();
		return Ok(categories);
	}

	[HttpGet("{id}")]
	public IActionResult GetById(int id)
	{
		var category = _uow.CategoryRepository.GetById(id);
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
