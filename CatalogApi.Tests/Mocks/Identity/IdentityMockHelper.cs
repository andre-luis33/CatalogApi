using CatalogApi.Entities;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace CatalogApi.Tests.Mocks.Identity;

public static class IdentityMockHelper
{
	private static readonly ApplicationUser TestUser = new()
	{
		Id = "test-id",
		UserName = "user",
		Email = "user@test.com",
		EmailConfirmed = true,
		SecurityStamp = Guid.NewGuid().ToString(),
	};

	public static Mock<UserManager<ApplicationUser>> CreateUserManager()
	{
		var store = new Mock<IUserStore<ApplicationUser>>();

		var userManager = new Mock<UserManager<ApplicationUser>>(
			store.Object,
			null, null, null, null, null, null, null, null
		);

		userManager
			.Setup(x => x.FindByNameAsync(It.IsAny<string>()))
			.ReturnsAsync((string userName) => userName == "user" ? TestUser : null);

		userManager
			.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
			.ReturnsAsync((string email) => email == "test@test.com" ? TestUser : null);

		userManager
			.Setup(x => x.CheckPasswordAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
			.ReturnsAsync(true);

		userManager
			.Setup(x => x.GetRolesAsync(It.IsAny<ApplicationUser>()))
			.ReturnsAsync(new List<string> { "User" });

		userManager
			.Setup(x => x.UpdateAsync(It.IsAny<ApplicationUser>()))
			.ReturnsAsync(IdentityResult.Success);

		return userManager;
	}

	public static Mock<RoleManager<IdentityRole>> CreateRoleManager()
	{
		var roleStore = new Mock<IRoleStore<IdentityRole>>();

		var roleManagerMock = new Mock<RoleManager<IdentityRole>>(
			roleStore.Object,
			null, // IRoleValidator<IdentityRole>
			null, // IEnumerable<IRoleValidator<IdentityRole>>
			null, // ILookupNormalizer
			null  // IdentityErrorDescriber
		);

		roleManagerMock
			.Setup(r => r.RoleExistsAsync(It.IsAny<string>()))
			.ReturnsAsync(true);

		return roleManagerMock;
	}
}
