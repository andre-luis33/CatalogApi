using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CatalogApi.Common.Dtos.Services.Auth;
using CatalogApi.Common.Dtos.Services.Token;
using CatalogApi.Common.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CatalogApi.Services;

public class TokenService(IConfiguration configuration, IOptions<JwtOptions> jwtOptions) : ITokenService
{
	private readonly IConfiguration _configuration = configuration;
	private readonly JwtOptions _jwtOptions = jwtOptions.Value;

	public string GenerateAccessToken(IEnumerable<Claim> claims)
	{
		var secretKey = Encoding.UTF8.GetBytes(_jwtOptions.SecretKey);

		var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature);
		var tokenDescription = new SecurityTokenDescriptor()
		{
			Subject = new ClaimsIdentity(claims),
			Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.TokenExpirationInMinutes),
			Audience = _jwtOptions.ValidAudience,
			Issuer = _jwtOptions.ValidIssuer,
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

		return new GenerateRefreshTokenDto()
		{
			RefreshToken = Convert.ToBase64String(randomBytes),
			ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.RefreshTokenExpirationInMinutes),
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
