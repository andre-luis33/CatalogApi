using CatalogApi.Entities;

namespace CatalogApi.Services;

public interface ICategoryService
{
	Task<IEnumerable<Category>> GetAllAsync();
	Task<Category?> GetByIdAsync(int id);
}
