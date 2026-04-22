using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CatalogApi.Entities;

[Table("products")]
public class Product : TEntity
{
	[Key]
	public override int Id { get; set; }

	[Required]
	[StringLength(80)]
	public string? Name { get; set; }

	[Required]
	[StringLength(200)]
	public string? Description { get; set; }

	[Required]
	[Column(TypeName = "decimal(10,2)")]
	public double Price { get; set; }

	[Required]
	[StringLength(300)]
	public string? ImageUrl { get; set; }

	[Required]
	public float Stock { get; set; }

	[Required]
	public DateTime CreatedAt { get; set; }

	[Required]
	public int CategoryId { get; set; }

	public Category? Category { get; set; }
}
