using Microsoft.AspNetCore.Identity;

namespace CatalogApi.Entities;

public class ApplicationUser : IdentityUser
{
	public DateTime CreatedAt { get; set; }
	public string? RefreshToken { get; set; }
	public DateTime? RefreshTokenExpiresAt { get; set; }
}
