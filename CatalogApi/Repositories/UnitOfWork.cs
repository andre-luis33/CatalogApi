using System.Threading.Tasks;
using CatalogApi.Context;

namespace CatalogApi.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
	private IProductRepository? _productRepo;
	private ICategoryRepository? _categoryRepo;
	public AppDbContext _context = context;

	public IProductRepository ProductRepository
	{
		get
		{
			return _productRepo ??= new ProductRepository(_context);
		}
	}

	public ICategoryRepository CategoryRepository
	{
		get
		{
			return _categoryRepo ??= new CategoryRepository(_context);
		}
	}

	public async Task CommitAsync()
	{
		await _context.SaveChangesAsync();
	}

	public void Dispose()
	{
		_context.Dispose();
	}
}
