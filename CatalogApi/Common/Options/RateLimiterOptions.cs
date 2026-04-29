namespace CatalogApi.Common.Options;

public class RateLimiterOptions
{
	public int PermitLimit { get; set; }
	public int Window { get; set; }
}
