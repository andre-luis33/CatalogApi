using CatalogApi.Common.Dtos.Request.Category;
using CatalogApi.Common.Dtos.Response.Category;
using CatalogApi.Entities;

namespace CatalogApi.Services;

public interface ICategoryService
{
	Task<IEnumerable<Category>> GetAllAsync();
	Task<Category?> GetByIdAsync(int id);
	Task<CreateCategoryResponseDto> CreateAsync(CreateCategoryRequestDto category);
}
