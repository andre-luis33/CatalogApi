using System.Collections.Concurrent;

namespace CatalogApi.Configuration.Logging;

public class CustomLoggerProvider(CustomLoggerProviderConfiguration loggerConfig) : ILoggerProvider
{
	readonly CustomLoggerProviderConfiguration loggerConfig = loggerConfig;
	readonly ConcurrentDictionary<string, CustomLogger> loggers = new();

	public ILogger CreateLogger(string categoryName)
	{
		return loggers.GetOrAdd(categoryName, name => new CustomLogger(name, loggerConfig));
	}

	public void Dispose()
	{
		throw new NotImplementedException();
	}
}
