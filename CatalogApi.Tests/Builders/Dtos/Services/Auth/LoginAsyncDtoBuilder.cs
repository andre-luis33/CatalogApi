using CatalogApi.Common.Dtos.Services.Auth;

namespace CatalogApi.Tests.Builders.Dtos.Services.Auth;

public class LoginAsyncDtoBuilder : BaseBuilder<LoginAsyncDto>
{
	public LoginAsyncDtoBuilder()
	{
		Instance.AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9";
		Instance.RefreshToken = Guid.NewGuid().ToString();
		Instance.ExpiresAt = DateTime.Now.AddMinutes(30);
	}
}
