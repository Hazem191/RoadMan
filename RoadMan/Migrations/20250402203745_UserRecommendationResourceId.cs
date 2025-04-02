using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoadMan.Migrations
{
    /// <inheritdoc />
    public partial class UserRecommendationResourceId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quizzes_UserRecommendationResources_userRecommendationResourceId",
                table: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_Quizzes_UserRecommendationId_UserRecommendationResourcesId",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "UserRecommendationResourcesId",
                table: "Quizzes");

            migrationBuilder.RenameColumn(
                name: "userRecommendationResourceId",
                table: "Quizzes",
                newName: "UserRecommendationResourceId");

            migrationBuilder.RenameIndex(
                name: "IX_Quizzes_userRecommendationResourceId",
                table: "Quizzes",
                newName: "IX_Quizzes_UserRecommendationResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_UserRecommendationId_UserRecommendationResourceId",
                table: "Quizzes",
                columns: new[] { "UserRecommendationId", "UserRecommendationResourceId" },
                unique: true,
                filter: "[UserRecommendationResourceId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Quizzes_UserRecommendationResources_UserRecommendationResourceId",
                table: "Quizzes",
                column: "UserRecommendationResourceId",
                principalTable: "UserRecommendationResources",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quizzes_UserRecommendationResources_UserRecommendationResourceId",
                table: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_Quizzes_UserRecommendationId_UserRecommendationResourceId",
                table: "Quizzes");

            migrationBuilder.RenameColumn(
                name: "UserRecommendationResourceId",
                table: "Quizzes",
                newName: "userRecommendationResourceId");

            migrationBuilder.RenameIndex(
                name: "IX_Quizzes_UserRecommendationResourceId",
                table: "Quizzes",
                newName: "IX_Quizzes_userRecommendationResourceId");

            migrationBuilder.AddColumn<int>(
                name: "UserRecommendationResourcesId",
                table: "Quizzes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_UserRecommendationId_UserRecommendationResourcesId",
                table: "Quizzes",
                columns: new[] { "UserRecommendationId", "UserRecommendationResourcesId" },
                unique: true,
                filter: "[UserRecommendationResourcesId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Quizzes_UserRecommendationResources_userRecommendationResourceId",
                table: "Quizzes",
                column: "userRecommendationResourceId",
                principalTable: "UserRecommendationResources",
                principalColumn: "Id");
        }
    }
}
