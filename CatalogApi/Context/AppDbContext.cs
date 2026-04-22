using CatalogApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogApi.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{

	public DbSet<Category> Categories { get; set; }
	public DbSet<Product> Products { get; set; }

}
