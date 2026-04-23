using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CatalogApi.Common.Dtos.Services.Auth;
using CatalogApi.Entities;
using CatalogApi.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace CatalogApi.Services;

public class AuthService(ITokenService tokenService,
	UserManager<ApplicationUser> userManager,
	RoleManager<IdentityRole> roleManager) : IAuthService
{
	private readonly ITokenService _tokenService = tokenService;
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly RoleManager<IdentityRole> _roleManager = roleManager;

	public async Task<LoginAsyncDto> LoginAsync(string username, string password)
	{
		var user = await _userManager.FindByNameAsync(username);
		if (user == null || !await _userManager.CheckPasswordAsync(user, password))
			throw new BadHttpRequestException("Invalid username or password");

		var userRoles = await _userManager.GetRolesAsync(user);

		var authClaims = new List<Claim>
		{
			new Claim(ClaimTypes.Name, user.UserName!),
			new Claim(ClaimTypes.Email, user.Email!),
			new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
		};

		foreach (var userRole in userRoles)
			authClaims.Add(new Claim(ClaimTypes.Role, userRole));

		var accessToken = _tokenService.GenerateAccessToken(authClaims);
		var refreshTokenDto = _tokenService.GenerateRefreshToken();

		user.RefreshToken = refreshTokenDto.RefreshToken;
		user.RefreshTokenExpiresAt = refreshTokenDto.ExpiresAt;
		await _userManager.UpdateAsync(user);

		return new LoginAsyncDto()
		{
			AccessToken = accessToken,
			RefreshToken = refreshTokenDto.RefreshToken,
			ExpiresAt = user.RefreshTokenExpiresAt.Value,
		};
	}

	public async Task RegisterAsync(string username, string email, string password)
	{
		var userExistsByUsername = await _userManager.FindByNameAsync(username);
		if (userExistsByUsername != null)
			throw new BadHttpRequestException("Username already exists");

		var userExistsByEmail = await _userManager.FindByEmailAsync(username);
		if (userExistsByEmail != null)
			throw new BadHttpRequestException("Email already exists");

		ApplicationUser user = new()
		{
			UserName = username,
			Email = email,
			SecurityStamp = Guid.NewGuid().ToString(),
			CreatedAt =  DateTime.UtcNow,
		};

		var result = await _userManager.CreateAsync(user, password);
		if (!result.Succeeded)
			throw new InternalServerErrorException("Failed to create user");
	}

	public async Task<RefreshTokenAsyncDto> RefreshTokenAsync(string accessToken, string refreshToken)
	{
		var principal = _tokenService.GetPrincipalFromExpiredToken(accessToken);
		if (principal?.Identity == null)
			throw new BadHttpRequestException("Invalid access token/refresh token");

		var username = principal.Identity.Name;
		var user = await _userManager.FindByNameAsync(username!);
		if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiresAt <= DateTime.UtcNow)
			throw new BadHttpRequestException("Invalid access token/refresh token");

		var newAccessToken = _tokenService.GenerateAccessToken(principal.Claims.ToList());
		var newRefreshTokenDto = _tokenService.GenerateRefreshToken();

		user.RefreshToken = newRefreshTokenDto.RefreshToken;
		user.RefreshTokenExpiresAt = newRefreshTokenDto.ExpiresAt;
		await _userManager.UpdateAsync(user);

		return new RefreshTokenAsyncDto()
		{
			AccessToken = newAccessToken,
			RefreshToken = newRefreshTokenDto.RefreshToken,
			ExpiresAt = newRefreshTokenDto.ExpiresAt,
		};
	}

	public async Task RevokeAsync(string username)
	{
		var user = await _userManager.FindByNameAsync(username);
		if (user == null)
			throw new BadHttpRequestException("User not found");

		user.RefreshToken = null;
		user.RefreshTokenExpiresAt = null;

		await _userManager.UpdateAsync(user);
	}

	public async Task CreateRoleAsync(string roleName)
	{
		var roleExists = await _roleManager.RoleExistsAsync(roleName);
		if (roleExists)
			throw new BadHttpRequestException("Role already exists");

		var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
		if (!roleResult.Succeeded)
			throw new InternalServerErrorException("Failed to create role");
	}

	public async Task AssignRoleToUserAsync(string username, string roleName)
	{
		var user = await _userManager.FindByNameAsync(username);
		if (user == null)
			throw new BadHttpRequestException("User not found");

		var role = await _roleManager.FindByNameAsync(roleName);
		if (role == null)
			throw new BadHttpRequestException("Role not found");

		var addRoleResult = await _userManager.AddToRoleAsync(user, roleName);
		if (!addRoleResult.Succeeded)
			throw new InternalServerErrorException("Failed to add role");
	}

	public async Task<List<IdentityRole>> GetRolesAsync()
	{
		return await _roleManager.Roles.ToListAsync();
	}
}
