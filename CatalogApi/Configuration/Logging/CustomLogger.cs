namespace CatalogApi.Configuration.Logging;

public class CustomLogger(string name, CustomLoggerProviderConfiguration loggerConfig) : ILogger
{
	private readonly string _logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "CatalogApi.log");
	private readonly CustomLoggerProviderConfiguration _loggerConfig = loggerConfig;

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull
	{
		return null;
	}

	public bool IsEnabled(LogLevel logLevel)
	{
		return logLevel == _loggerConfig.LogLevel;
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		string message = $"{logLevel.ToString()}: {eventId.Id} - {formatter(state, exception)}";
		WriteMessageOnLogFile(message);
	}

	private void WriteMessageOnLogFile(string message)
	{
		using StreamWriter streamWriter = new(_logFilePath, true);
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
