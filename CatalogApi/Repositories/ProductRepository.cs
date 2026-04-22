using CatalogApi.Context;
using CatalogApi.Entities;
using CatalogApi.Repositories.Pagination;

namespace CatalogApi.Repositories;

public class ProductRepository(AppDbContext context) : Repository<Product>(context), IProductRepository
{
	public PagedList<Product> GetAllPaginated(int pageNumber, int pageSize, double? minPrice = null, double? maxPrice = null)
	{
		var products = _context.Products
			.OrderBy(product => product.Name)
			.AsQueryable();

		if (minPrice != null)
			products = products.Where(product => product.Price >= minPrice);

		if (maxPrice != null)
			products = products.Where(product => product.Price <= maxPrice);

		return PagedList<Product>.ToPagedList(products, pageNumber, pageSize);
	}

	public IEnumerable<Product> GetProductsByCategoryId(int id)
	{
		return _context.Set<Product>().Where(product => product.CategoryId.Equals(id));
	}
}
