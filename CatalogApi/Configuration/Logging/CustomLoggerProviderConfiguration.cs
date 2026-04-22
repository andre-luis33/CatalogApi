namespace CatalogApi.Configuration.Logging;

public class CustomLoggerProviderConfiguration
{
	public LogLevel LogLevel { get; set; } = LogLevel.Information;
	public Guid EventId { get; set; }
}
