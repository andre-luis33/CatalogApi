using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CatalogApi.Common.Dtos.Services.Auth;
using CatalogApi.Common.Dtos.Services.Token;
using Microsoft.IdentityModel.Tokens;

namespace CatalogApi.Services;

public class TokenService(IConfiguration configuration) : ITokenService
{
	private readonly IConfiguration _configuration = configuration;

	public string GenerateAccessToken(IEnumerable<Claim> claims)
	{
		var jwtOptions = _configuration.GetSection("JwtOptions");

		var jwtSecretKey = jwtOptions.GetValue<string>("SecretKey")!;
		var privateKey = Encoding.UTF8.GetBytes(jwtSecretKey);

		var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(privateKey), SecurityAlgorithms.HmacSha256Signature);
		var tokenDescription = new SecurityTokenDescriptor()
		{
			Subject = new ClaimsIdentity(claims),
			Expires = DateTime.UtcNow.AddMinutes(jwtOptions.GetValue<double>("TokenExpirationInMinutes")),
			Audience = jwtOptions.GetValue<string>("ValidAudience"),
			Issuer = jwtOptions.GetValue<string>("ValidIssuer"),
			SigningCredentials = signingCredentials
		};

		var tokenHandler = new JwtSecurityTokenHandler();
		var jwtSecurityToken = tokenHandler.CreateJwtSecurityToken(tokenDescription);
		return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
	}

	public GenerateRefreshTokenDto GenerateRefreshToken()
	{
		var randomBytes = new byte[128];

		using var randomNumberGenerator = RandomNumberGenerator.Create();
		randomNumberGenerator.GetBytes(randomBytes);

		var refreshToken = Convert.ToBase64String(randomBytes);
		_ = int.TryParse(_configuration["JwtOptions:RefreshTokenExpirationInMinutes"], out int refreshTokenExpiration);

		return new GenerateRefreshTokenDto()
		{
			RefreshToken = refreshToken,
			ExpiresAt = DateTime.UtcNow.AddMinutes(refreshTokenExpiration),
		};
	}

	public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
	{
		var secretKey = _configuration["JwtOptions:SecretKey"]!;

		var tokenValidationParameters = new TokenValidationParameters
		{
			ValidateAudience = false,
			ValidateIssuer = false,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
			ValidateLifetime = false
		};

		var tokenHandler = new JwtSecurityTokenHandler();
		try
		{
			var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

			if (securityToken is not JwtSecurityToken jwtSecurityToken ||
			    !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
				throw new SecurityTokenException("Invalid accessToken");

			return principal;
		}
		catch (SecurityTokenException)
		{
			throw new BadHttpRequestException("Invalid access token");
		}
		catch (ArgumentException)
		{
			throw new BadHttpRequestException("Invalid access token");
		}
	}
}
