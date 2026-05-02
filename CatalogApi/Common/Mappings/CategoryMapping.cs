using CatalogApi.Common.Dtos.Request.Category;
using CatalogApi.Common.Dtos.Response.Category;
using CatalogApi.Entities;

namespace CatalogApi.Common.Mappings;

public static class CategoryMapping
{
	public static Category ToEntity(this CreateCategoryRequestDto dto)
	{
		return new Category
		{
			Name = dto.Name,
			ImageUrl = dto.ImageUrl
		};
	}

	public static CreateCategoryResponseDto ToResponse(this Category entity)
	{
		return new CreateCategoryResponseDto
		{
			Id = entity.Id,
			Name = entity.Name!,
			ImageUrl = entity.ImageUrl!
		};
	}
}
