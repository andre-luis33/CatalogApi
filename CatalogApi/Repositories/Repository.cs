using System.Linq.Expressions;
using CatalogApi.Context;
using CatalogApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogApi.Repositories;

public class Repository<T>(AppDbContext context) : IRepository<T> where T : TEntity
{
	protected readonly AppDbContext _context = context;


	public IEnumerable<T> GetAll() => _context.Set<T>().AsNoTracking().ToList();
	public T? GetById(int id) => _context.Set<T>().FirstOrDefault(T => T.Id.Equals(id));
	public T? Get(Expression<Func<T, bool>> predicate) => _context.Set<T>().FirstOrDefault(predicate);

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
