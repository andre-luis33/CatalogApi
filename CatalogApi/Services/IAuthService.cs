using CatalogApi.Common.Dtos.Services.Auth;
using Microsoft.AspNetCore.Identity;

namespace CatalogApi.Services;

public interface IAuthService
{
	Task<LoginAsyncDto> LoginAsync(string username, string password);
	Task RegisterAsync(string username, string email, string password);
	Task <RefreshTokenAsyncDto> RefreshTokenAsync(string accessToken, string refreshToken);
	Task RevokeAsync(string username);
	Task CreateRoleAsync(string roleName);
	Task AssignRoleToUserAsync(string username, string roleName);
	Task<List<IdentityRole>> GetRolesAsync();
}
