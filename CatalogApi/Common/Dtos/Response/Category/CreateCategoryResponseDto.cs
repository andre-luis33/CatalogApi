namespace CatalogApi.Common.Dtos.Response.Category;

public class CreateCategoryResponseDto
{
	public required int Id { get; set; }

	public required string Name { get; set; }

	public required string ImageUrl { get; set; }

}
