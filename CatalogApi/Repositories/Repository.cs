using System.Linq.Expressions;
using CatalogApi.Context;
using CatalogApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogApi.Repositories;

public class Repository<T>(AppDbContext context) : IRepository<T> where T : TEntity
{
	protected readonly AppDbContext _context = context;

	public async Task<IEnumerable<T>> GetAllAsync() => await _context.Set<T>().AsNoTracking().ToListAsync();
	public async Task<T?> GetByIdAsync(int id) => await _context.Set<T>().FirstOrDefaultAsync(T => T.Id.Equals(id));
	public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate) => await _context.Set<T>().FirstOrDefaultAsync(predicate);

	public T Create(T entity)
	{
		_context.Set<T>().Add(entity);
		return entity;
	}

	public T Update(T entity)
	{
		_context.Set<T>().Update(entity);
		return entity;
	}

	public void Delete(T entity)
	{
		_context.Set<T>().Remove(entity);
	}
}
