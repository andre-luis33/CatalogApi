using Microsoft.Extensions.Options;
using CreateOptions = Microsoft.Extensions.Options.Options;

namespace CatalogApi.Tests.Builders;

public class BaseBuilder<T> where T : class, new()
{
	public T Instance { get; protected set; } = new T();
	public IOptions<T> OptionsInstance => CreateOptions.Create(Instance);
}
