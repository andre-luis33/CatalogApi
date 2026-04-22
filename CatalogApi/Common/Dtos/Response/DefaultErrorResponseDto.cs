using System.Text.Json.Serialization;

namespace CatalogApi.Common.Dtos.Response;

public class DefaultErrorResponseDto
{
	public string Message { get; set; } = string.Empty;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? StackTrace { get; set; }
}
