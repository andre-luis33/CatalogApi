namespace CatalogApi.Common.Dtos.Services.Token;

public class GenerateRefreshTokenDto
{
	public string? RefreshToken { get; set; }
	public DateTime ExpiresAt { get; set; }
}
