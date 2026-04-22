using System.Linq.Expressions;

namespace CatalogApi.Repositories;

public interface IRepository<T>
{
	IEnumerable<T> GetAll();
	T? Get(Expression<Func<T, bool>> predicate);
	T? GetById(int id);
	T Create(T entity);
	T Update(T entity);
	void Delete(T entity);
}
