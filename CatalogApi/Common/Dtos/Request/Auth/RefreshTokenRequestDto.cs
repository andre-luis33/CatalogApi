using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Common.Dtos.Request.Auth;

public class RefreshTokenRequestDto
{
	[Required]
	public string? AccessToken { get; set; }

	[Required]
	public string? RefreshToken { get; set; }
}
