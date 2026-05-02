using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Common.Dtos.Request.Category;

public class CreateCategoryRequestDto
{
	[Required]
	[StringLength(80)]
	public string? Name { get; set; }

	[Required]
	[StringLength(300)]
	public string? ImageUrl { get; set; }
}
