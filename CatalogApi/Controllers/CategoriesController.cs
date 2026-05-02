using System.Net;
using CatalogApi.Common.Dtos.Request.Category;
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
	public async Task<IActionResult> Create([FromBody] CreateCategoryRequestDto request)
	{
		var category = await _categoryService.CreateAsync(request);
		return StatusCode((int)HttpStatusCode.Created, category);
	}

	[HttpPut("{id}")]
	public IActionResult Update(int id)
	{
		return NoContent();
	}

	[HttpDelete("{id}")]
	[Authorize]
	public IActionResult Delete(int id)
	{
		return NoContent();
	}
}
