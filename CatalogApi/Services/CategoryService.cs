using CatalogApi.Common.Dtos.Request.Category;
using CatalogApi.Common.Dtos.Response.Category;
using CatalogApi.Common.Mappings;
using CatalogApi.Entities;
using CatalogApi.Repositories;

namespace CatalogApi.Services;

public class CategoryService(IUnitOfWork uow, ICacheService cacheService) : ICategoryService
{
	private readonly IUnitOfWork _uow = uow;
	private readonly ICacheService _cacheService = cacheService;

	private readonly string _getAllCacheKey = "categories.all";
	private readonly string _getByIdCacheKey = "categories.id-{0}";

	public async Task<IEnumerable<Category>> GetAllAsync()
	{
		var cache = await _cacheService.GetAsync<IEnumerable<Category>>(_getAllCacheKey);
		if (cache != null)
			return cache;

		var categories = await _uow.CategoryRepository.GetAllAsync();
		await _cacheService.SetAsync<IEnumerable<Category>>(_getAllCacheKey, categories, 10);

		return categories;
	}

	public async Task<Category?> GetByIdAsync(int id)
	{
		var cacheKey = string.Format(_getByIdCacheKey, id);
		var cache = await _cacheService.GetAsync<Category>(cacheKey);
		if (cache != null)
			return cache;

		var category = await _uow.CategoryRepository.GetByIdAsync(id);
		await _cacheService.SetAsync(cacheKey, category, 10);

		return category;
	}

	public async Task<CreateCategoryResponseDto> CreateAsync(CreateCategoryRequestDto category)
	{
		var newCategory = _uow.CategoryRepository.Create(category.ToEntity());

		await _uow.CommitAsync();
		await _cacheService.RemoveAsync(_getAllCacheKey);

		return newCategory.ToResponse();
	}
}
