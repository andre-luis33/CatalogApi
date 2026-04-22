using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Common.Dtos.Request.Products;

public class ProductRequestDto : IValidatableObject
{
	[Required]
	public string? Name { get; set; }

	[Required]
	public string? Description { get; set; }

	[Range(1, 99999, ErrorMessage = "Price should not be greater than 99999")]
	public double Price { get; set; }

	public string? ImageUrl { get; set; }

	public float Stock { get; set; }

	public int CategoryId { get; set; }

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (string.IsNullOrWhiteSpace(ImageUrl))
		{
			yield return new ValidationResult("ImageUrl is required", [nameof(ImageUrl)]);
		}
		else if (!ImageUrl.StartsWith("https://") && !ImageUrl.StartsWith("http://"))
		{
			yield return new ValidationResult("ImageUrl must be a valid URL", [nameof(ImageUrl)]);
		}
	}
}
