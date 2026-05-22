using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentXpress.Migrations
{
    /// <inheritdoc />
    public partial class AddImageUrlToVoiture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Voitures",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Voitures");
        }
    }
}
