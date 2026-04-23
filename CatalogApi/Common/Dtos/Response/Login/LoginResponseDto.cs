namespace CatalogApi.Common.Dtos.Response.Login;

public class LoginResponseDto
{
	public string? AccessToken { get; set; }
	public string? RefreshToken { get; set; }
}
