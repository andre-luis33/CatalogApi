using CatalogApi.Context;
using CatalogApi.Entities;

namespace CatalogApi.Repositories;

public class CategoryRepository(AppDbContext context) : Repository<Category>(context), ICategoryRepository
{
}
