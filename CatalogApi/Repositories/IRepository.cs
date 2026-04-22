using System.Linq.Expressions;

namespace CatalogApi.Repositories;

public interface IRepository<T>
{
	Task<IEnumerable<T>> GetAllAsync();
	Task<T?> GetByIdAsync(int id);
	Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
	T Create(T entity);
	T Update(T entity);
	void Delete(T entity);
}
