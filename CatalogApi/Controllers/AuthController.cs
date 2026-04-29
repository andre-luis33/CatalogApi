using System.Net;
using Asp.Versioning;
using CatalogApi.Common.Dtos.Request.Auth;
using CatalogApi.Exceptions;
using CatalogApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion(1)]
public class AuthController(IAuthService authService) : MainController
{
	private readonly IAuthService _authService = authService;

	[HttpPost]
	[Route("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
	{
		try
		{
			var loginDto = await _authService.LoginAsync(request.Username!, request.Password!);
			return Ok(loginDto);
		}
		catch (BadHttpRequestException exception)
		{
			return ErrorResponse(HttpStatusCode.BadRequest, exception.Message);
		}
		catch (Exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError);
		}
	}

	[HttpPost]
	[Route("register")]
	public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
	{
		try
		{
			await _authService.RegisterAsync(request.Username!, request.Email!, request.Password!);
			var loginDto = await _authService.LoginAsync(request.Username!, request.Password!);
			return Ok(new
			{
				message = "User created successfully",
				login = loginDto
			});
		}
		catch (BadHttpRequestException exception)
		{
			return ErrorResponse(HttpStatusCode.BadRequest, exception.Message);
		}
		catch (InternalServerErrorException exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError, exception.Message);
		}
		catch (Exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError);
		}
	}

	[HttpPost]
	[Route("refresh-token")]
	public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
	{
		try
		{
			var refreshTokenDto = await _authService.RefreshTokenAsync(request.AccessToken!, request.RefreshToken!);
			return Ok(refreshTokenDto);
		}
		catch (BadHttpRequestException exception)
		{
			return ErrorResponse(HttpStatusCode.BadRequest, exception.Message);
		}
		catch (Exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError);
		}
	}

	[HttpPost]
	[Route("revoke/{username}")]
	public async Task<IActionResult> RefreshToken(string username)
	{
		try
		{
			await _authService.RevokeAsync(username);
			return NoContent();
		}
		catch (BadHttpRequestException exception)
		{
			return ErrorResponse(HttpStatusCode.BadRequest, exception.Message);
		}
		catch (Exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError);
		}
	}

	[HttpPost]
	[Route("roles")]
	public async Task<IActionResult> CreateRole(string roleName)
	{
		try
		{
			await _authService.CreateRoleAsync(roleName);
			return StatusCode((int)HttpStatusCode.Created, new { message = "Role created successfully" });
		}
		catch (BadHttpRequestException exception)
		{
			return ErrorResponse(HttpStatusCode.BadRequest, exception.Message);
		}
		catch (Exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError);
		}
	}

	[HttpPost]
	[Route("roles/assign")]
	public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleToUserRequestDto request)
	{
		try
		{
			await _authService.AssignRoleToUserAsync(request.Username!, request.RoleName!);
			return StatusCode((int)HttpStatusCode.Created, new { message = "Role assigned to user successfully" });
		}
		catch (BadHttpRequestException exception)
		{
			return ErrorResponse(HttpStatusCode.BadRequest, exception.Message);
		}
		catch (Exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError);
		}
	}

	[HttpGet]
	[Route("roles")]
	[Authorize(Policy = "admin")]
	public async Task<IActionResult> GetRoles()
	{
		try
		{
			var roles = await _authService.GetRolesAsync();
			return Ok(roles);
		}
		catch (Exception)
		{
			return ErrorResponse(HttpStatusCode.InternalServerError);
		}
	}
}
