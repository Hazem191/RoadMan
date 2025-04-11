using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoadMan.Migrations
{
    /// <inheritdoc />
    public partial class userRecommendationJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserRecommendationJobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserRecommendationId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRecommendationJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRecommendationJobs_JobResources_JobId",
                        column: x => x.JobId,
                        principalTable: "JobResources",
                        principalColumn: "JobResourceId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserRecommendationJobs_UserRecommendations_UserRecommendationId",
                        column: x => x.UserRecommendationId,
                        principalTable: "UserRecommendations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserRecommendationJobs_JobId",
                table: "UserRecommendationJobs",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRecommendationJobs_UserRecommendationId",
                table: "UserRecommendationJobs",
                column: "UserRecommendationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserRecommendationJobs");
        }
    }
}
