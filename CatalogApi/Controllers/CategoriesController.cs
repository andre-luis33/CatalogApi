using CatalogApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
	readonly ICategoryService _categoryService = categoryService;

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var categories = await _categoryService.GetAllAsync();
		return Ok(categories);
	}

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById(int id)
	{
		var category = await _categoryService.GetByIdAsync(id);
		return Ok(category);
	}

	[HttpPost]
	[Authorize]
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
