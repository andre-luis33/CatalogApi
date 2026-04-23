namespace CatalogApi.Common.Dtos.Services.Auth;

public class RefreshTokenAsyncDto
{
	public string? AccessToken { get; set; }
	public string? RefreshToken { get; set; }
	public DateTime ExpiresAt { get; set; }
}
