using CatalogApi.Entities;
using CatalogApi.Services;
using CatalogApi.Tests.Mocks.Identity;
using CatalogApi.Tests.Mocks.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;

namespace CatalogApi.Tests.Tests.Unit.Services;

public class AuthServiceTest
{
	[Fact(DisplayName = "Login should return a valid dto")]
	public async Task Login_ShouldReturnValidDto()
	{
		// Arrange
		var authService = new AuthService(
			TokenServiceMock.Create(),
			IdentityMockHelper.CreateUserManager().Object,
			IdentityMockHelper.CreateRoleManager().Object
		);

		// Act
		var loginAsyncDto = await authService.LoginAsync("user", "abc123");

		// Assert
		loginAsyncDto.AccessToken.Should().NotBeNullOrWhiteSpace();
		loginAsyncDto.RefreshToken.Should().NotBeNullOrWhiteSpace();
		loginAsyncDto.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
	}

	[Fact(DisplayName = "Login should return user not found")]
	public async Task Login_ShouldReturnUserNotFound()
	{
		// Arrange
		var userManagerMock = IdentityMockHelper.CreateUserManager();

		userManagerMock
			.Setup(x => x.FindByNameAsync(It.IsAny<string>()))
			.ReturnsAsync((ApplicationUser?)null);

		var authService = new AuthService(
			TokenServiceMock.Create(),
			userManagerMock.Object,
			IdentityMockHelper.CreateRoleManager().Object
		);

		// Act
		var act = () => authService.LoginAsync("user", "abc123");

		// Assert
		await act.Should().ThrowAsync<BadHttpRequestException>()
			.WithMessage("Invalid username or password");
	}
}
