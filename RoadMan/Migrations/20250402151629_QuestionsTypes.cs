using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoadMan.Migrations
{
    /// <inheritdoc />
    public partial class QuestionsTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsField",
                table: "Questionnaires");

            migrationBuilder.AddColumn<int>(
                name: "QuestionType",
                table: "Questionnaires",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuestionType",
                table: "Questionnaires");

            migrationBuilder.AddColumn<bool>(
                name: "IsField",
                table: "Questionnaires",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
