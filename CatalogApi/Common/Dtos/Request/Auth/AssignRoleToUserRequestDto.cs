using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Common.Dtos.Request.Auth;

public class AssignRoleToUserRequestDto
{
	[Required]
	public string? Username { get; set; }

	[Required]
	public string? RoleName { get; set; }
}
