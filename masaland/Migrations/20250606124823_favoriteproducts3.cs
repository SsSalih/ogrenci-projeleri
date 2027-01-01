using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasaLand.Migrations
{
    /// <inheritdoc />
    public partial class favoriteproducts3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BestSellers", "CategoryId", "Description", "EmplooyerId", "FavoriProduct", "HomePage", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, true, 1, "Description 1", 1, true, true, "ata/png", "Order 1", 10.0 });

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "Description", "ImageUrl", "Index", "IsActive", "Title" },
                values: new object[] { 3, "Description 1", "ata.jpg", 4, true, "ata 1" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BestSellers", "CategoryId", "Description", "EmplooyerId", "FavoriProduct", "HomePage", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, true, 1, "Description 1", 1, true, true, "ata/png", "Order 1", 10.0 });

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "Description", "ImageUrl", "Index", "IsActive", "Title" },
                values: new object[] { 1, "Description 1", "ata.jpg", 1, true, "ata 1" });
        }
    }
}
