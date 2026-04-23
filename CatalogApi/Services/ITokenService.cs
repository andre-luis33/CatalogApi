using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CatalogApi.Common.Dtos.Services.Auth;
using CatalogApi.Common.Dtos.Services.Token;

namespace CatalogApi.Services;

public interface ITokenService
{
	string GenerateAccessToken(IEnumerable<Claim> claims);
	GenerateRefreshTokenDto GenerateRefreshToken();
	ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
}
