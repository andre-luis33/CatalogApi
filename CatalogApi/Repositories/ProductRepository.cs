using CatalogApi.Context;
using CatalogApi.Entities;
using CatalogApi.Repositories.Pagination;
using Microsoft.EntityFrameworkCore;

namespace CatalogApi.Repositories;

public class ProductRepository(AppDbContext context) : Repository<Product>(context), IProductRepository
{
	public async Task<PagedList<Product>> GetAllPaginatedAsync(int pageNumber, int pageSize, double? minPrice = null, double? maxPrice = null)
	{
		var products = _context.Products
			.OrderBy(product => product.Name)
			.AsQueryable();

		if (minPrice != null)
			products = products.Where(product => product.Price >= minPrice);

		if (maxPrice != null)
			products = products.Where(product => product.Price <= maxPrice);

		return await PagedList<Product>.ToPagedListAsync(products, pageNumber, pageSize);
	}

	public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int id)
	{
		return await _context.Set<Product>().Where(product => product.CategoryId.Equals(id)).ToListAsync();
	}
}
