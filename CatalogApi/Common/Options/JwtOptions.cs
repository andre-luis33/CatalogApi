namespace CatalogApi.Common.Options;

public class JwtOptions
{
	public string ValidAudience { get; set;  } = string.Empty;
	public string ValidIssuer { get; set;  } = string.Empty;
	public string SecretKey { get; set;  } = string.Empty;
	public int TokenExpirationInMinutes { get; set;  } = 0;
	public int RefreshTokenExpirationInMinutes { get; set;  } = 0;
}
