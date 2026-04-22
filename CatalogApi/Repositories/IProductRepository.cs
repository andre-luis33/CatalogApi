using CatalogApi.Common.Dtos.Request.Products;
using CatalogApi.Entities;
using CatalogApi.Repositories.Pagination;

namespace CatalogApi.Repositories;

public interface IProductRepository : IRepository<Product>
{
	Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int id);
	Task<PagedList<Product>> GetAllPaginatedAsync(int pageNumber, int pageSize, double? minPrice = null, double? maxPrice = null);
}
