using CatalogApi.Services;
using CatalogApi.Tests.Builders.Options;
using FluentAssertions;

namespace CatalogApi.Tests.Tests.Unit.Services;

public class TokenServiceTest
{
	[Fact(DisplayName = "Generate refresh token should return a valid token")]
	public void GenerateRefreshToken_ShouldReturnValidToken()
	{
		// Arrange
		var tokenService = new TokenService(
			new JwtOptionsBuilder().OptionsInstance
		);

		// Act
		var refreshTokenDto = tokenService.GenerateRefreshToken();

		// Assert
		refreshTokenDto.Should().NotBeNull();
		refreshTokenDto.RefreshToken.Should().NotBeNullOrWhiteSpace();
		refreshTokenDto.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
	}
}
