using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoadMan.Migrations
{
    /// <inheritdoc />
    public partial class QuizUserRecommendationResources2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRecommendationResources_TrackResources_ResourceId",
                table: "UserRecommendationResources");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRecommendationResources_UserRecommendations_UserRecommendationId",
                table: "UserRecommendationResources");

            migrationBuilder.DropIndex(
                name: "IX_Quizzes_UserRecommendationId",
                table: "Quizzes");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_UserRecommendationId_UserRecommendationResourcesId",
                table: "Quizzes",
                columns: new[] { "UserRecommendationId", "UserRecommendationResourcesId" },
                unique: true,
                filter: "[UserRecommendationResourcesId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecommendationResources_TrackResources_ResourceId",
                table: "UserRecommendationResources",
                column: "ResourceId",
                principalTable: "TrackResources",
                principalColumn: "TrackResourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecommendationResources_UserRecommendations_UserRecommendationId",
                table: "UserRecommendationResources",
                column: "UserRecommendationId",
                principalTable: "UserRecommendations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRecommendationResources_TrackResources_ResourceId",
                table: "UserRecommendationResources");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRecommendationResources_UserRecommendations_UserRecommendationId",
                table: "UserRecommendationResources");

            migrationBuilder.DropIndex(
                name: "IX_Quizzes_UserRecommendationId_UserRecommendationResourcesId",
                table: "Quizzes");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_UserRecommendationId",
                table: "Quizzes",
                column: "UserRecommendationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecommendationResources_TrackResources_ResourceId",
                table: "UserRecommendationResources",
                column: "ResourceId",
                principalTable: "TrackResources",
                principalColumn: "TrackResourceId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecommendationResources_UserRecommendations_UserRecommendationId",
                table: "UserRecommendationResources",
                column: "UserRecommendationId",
                principalTable: "UserRecommendations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
