namespace CatalogApi.Configuration.Logging;

public class CustomLogger(string name, CustomLoggerProviderConfiguration loggerConfig) : ILogger
{
	readonly string loggerName = name;
	readonly string logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "CatalogApi_log.txt");
	readonly CustomLoggerProviderConfiguration loggerConfig = loggerConfig;

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull
	{
		return null;
	}

	public bool IsEnabled(LogLevel logLevel)
	{
		return logLevel == loggerConfig.LogLevel;
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		string message = $"{logLevel.ToString()}: {eventId.Id} - {formatter(state, exception)}";

		WriteMessageOnLogFile(message);
	}

	public void WriteMessageOnLogFile(string message)
	{
		using StreamWriter streamWriter = new(logFilePath, true);
		try
		{
			streamWriter.WriteLine(message);
			streamWriter.Close();
		}
		catch (Exception)
		{
			throw;
		}
	}
}
