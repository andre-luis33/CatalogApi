using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Common.Dtos.Request.Auth;

public class RegisterRequestDto
{
	[Required]
	public string? Username { get; set; }

	[Required]
	[EmailAddress]
	public string? Email { get; set; }

	[Required]
	[DataType(DataType.Password)]
	public string? Password { get; set; }
}
