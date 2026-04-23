using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Common.Dtos.Request.Auth;

public class LoginRequestDto
{
	[Required]
	public string? Username { get; set; }

	[Required]
	public string? Password { get; set; }
}
