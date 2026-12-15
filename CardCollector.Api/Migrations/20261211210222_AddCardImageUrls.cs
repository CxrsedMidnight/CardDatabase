using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardCollector.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCardImageUrls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageURL",
                table: "Cards");

            migrationBuilder.AddColumn<string>(
                name: "BackLargeImageURL",
                table: "Cards",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BackNormalImageURL",
                table: "Cards",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BackSmallImageURL",
                table: "Cards",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FrontLargeImageURL",
                table: "Cards",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FrontNormalImageURL",
                table: "Cards",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FrontSmallImageURL",
                table: "Cards",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackLargeImageURL",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "BackNormalImageURL",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "BackSmallImageURL",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "FrontLargeImageURL",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "FrontNormalImageURL",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "FrontSmallImageURL",
                table: "Cards");

            migrationBuilder.AddColumn<string>(
                name: "ImageURL",
                table: "Cards",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
