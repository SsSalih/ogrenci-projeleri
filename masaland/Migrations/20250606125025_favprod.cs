using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasaLand.Migrations
{
    /// <inheritdoc />
    public partial class favprod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "Description", "ImageUrl", "Index", "IsActive", "Title" },
                values: new object[] { 3, "Description 1", "ata.jpg", 4, true, "ata 1" });
        }
    }
}
