using CatalogApi.Configuration.Filters;
using CatalogApi.Context;
using CatalogApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CatalogApi.Configuration.Extensions;

public static class ServiceCollectionExtensions
{

	public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection");
		services.AddDbContext<AppDbContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
	}

	public static void AddRepositories(this IServiceCollection services)
	{
		services.AddScoped<ICategoryRepository, CategoryRepository>();
		services.AddScoped<IProductRepository, ProductRepository>();
		services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
		services.AddScoped<IUnitOfWork, UnitOfWork>();
	}

	public static void AddCustomFilters(this IServiceCollection services)
	{
		services.AddScoped<IncomingRequestsLoggingFilter>();
	}
}
