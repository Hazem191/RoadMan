using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoadMan.Migrations
{
    /// <inheritdoc />
    public partial class QuizUserRecommendationResources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserRecommendationResourcesId",
                table: "Quizzes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "userRecommendationResourceId",
                table: "Quizzes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_userRecommendationResourceId",
                table: "Quizzes",
                column: "userRecommendationResourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quizzes_UserRecommendationResources_userRecommendationResourceId",
                table: "Quizzes",
                column: "userRecommendationResourceId",
                principalTable: "UserRecommendationResources",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quizzes_UserRecommendationResources_userRecommendationResourceId",
                table: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_Quizzes_userRecommendationResourceId",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "UserRecommendationResourcesId",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "userRecommendationResourceId",
                table: "Quizzes");
        }
    }
}
