using CatalogApi.Entities;
using CatalogApi.Repositories;

namespace CatalogApi.Services;

public class CategoryService(IUnitOfWork uow) : ICategoryService
{
	private readonly IUnitOfWork _uow = uow;

	public async Task<IEnumerable<Category>> GetAllAsync()
	{
		return await _uow.CategoryRepository.GetAllAsync();
	}

	public async Task<Category?> GetByIdAsync(int id)
	{
		return await _uow.CategoryRepository.GetByIdAsync(id);
	}
}
