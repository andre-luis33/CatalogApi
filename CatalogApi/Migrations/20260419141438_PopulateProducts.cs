using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogApi.Migrations
{
	/// <inheritdoc />
	public partial class PopulateProducts : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder mb)
		{
			mb.Sql(@"
				INSERT INTO products (Name, Description, Price, ImageUrl, Stock, CreatedAt, CategoryId) VALUES
					('Coca Cola', 'Regrigerante de Cola 350ml', 5.99, 'cocacola.jpg', 50, now(), 1),
					('Lanche de Atum', 'Lanche de atum com maionse', 8.5, 'lanche-atum.jpg', 10, now(), 2),
					('Fatia Pudim', 'Fatia de pudim de leite condensado', 10, 'fatia-pudim.jpg', 20, now(), 3);
			");
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder mb)
		{
			mb.Sql("DELETE FROM products");
		}
	}
}
