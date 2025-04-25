using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoadMan.Migrations
{
    /// <inheritdoc />
    public partial class edit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "TrackResources");

            migrationBuilder.DropColumn(
                name: "Tilte",
                table: "TrackResources");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "TrackResources",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "TrackResources");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TrackResources",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tilte",
                table: "TrackResources",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
