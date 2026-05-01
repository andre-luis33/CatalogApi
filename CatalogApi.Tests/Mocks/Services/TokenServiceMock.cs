using CatalogApi.Services;
using CatalogApi.Tests.Builders.Options;

namespace CatalogApi.Tests.Mocks.Services;

public static class TokenServiceMock
{
	public static TokenService Create()
	{
		var jwtOptions = new JwtOptionsBuilder().OptionsInstance;
		return new TokenService(jwtOptions);
	}
}
