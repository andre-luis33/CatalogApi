using CatalogApi.Common.Options;
using MicrosoftOptions = Microsoft.Extensions.Options.Options;

namespace CatalogApi.Tests.Builders.Options;

public class JwtOptionsBuilder : BaseBuilder<JwtOptions>
{
	public JwtOptionsBuilder()
	{
		Instance.ValidAudience = "http://localhost";
		Instance.ValidIssuer = "http://localhost";
		Instance.SecretKey = "this-is-a-256-bit-secret-key-for-testing!!";
		Instance.TokenExpirationInMinutes = 10;
		Instance.RefreshTokenExpirationInMinutes = 20;
	}
}
