using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoadMan.Migrations
{
    /// <inheritdoc />
    public partial class AddLastPage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LastPage",
                table: "Questionnaires",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastPage",
                table: "Questionnaires");
        }
    }
}
