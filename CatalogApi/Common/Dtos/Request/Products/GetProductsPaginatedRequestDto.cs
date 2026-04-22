using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Common.Dtos.Request.Products;

public class GetProductsPaginatedRequestDto : GetDataPaginatedRequestDto, IValidatableObject
{
	public double? MinPrice { get; set; }
	public double? MaxPrice { get; set; }

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if ((MaxPrice != null && MinPrice > MaxPrice) || (MinPrice != null && MaxPrice < MinPrice))
			yield return new ValidationResult("MaxPrice must be greater than MinPrice", ["Pricing"]);
	}
}
