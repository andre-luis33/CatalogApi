using CatalogApi.Common.Dtos.Request.Products;
using CatalogApi.Entities;
using CatalogApi.Repositories.Pagination;

namespace CatalogApi.Repositories;

public interface IProductRepository : IRepository<Product>
{
	IEnumerable<Product> GetProductsByCategoryId(int id);
	PagedList<Product> GetAllPaginated(int pageNumber, int pageSize, double? minPrice = null, double? maxPrice = null);
}
