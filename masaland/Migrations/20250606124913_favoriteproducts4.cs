using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasaLand.Migrations
{
    /// <inheritdoc />
    public partial class favoriteproducts4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BestSellers", "CategoryId", "Description", "EmplooyerId", "FavoriProduct", "HomePage", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, true, 1, "Description 1", 1, true, true, "ata/png", "Order 1", 10.0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BestSellers", "CategoryId", "Description", "EmplooyerId", "FavoriProduct", "HomePage", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, true, 1, "Description 1", 1, true, true, "ata/png", "Order 1", 10.0 });
        }
    }
}
