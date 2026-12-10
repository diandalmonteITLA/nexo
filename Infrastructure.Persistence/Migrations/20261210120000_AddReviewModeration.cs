using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(NexoContext))]
    [Migration("20261210120000_AddReviewModeration")]
    public partial class AddReviewModeration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(name: "IsHidden", table: "ServiceReviews", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "IsDeleted", table: "ServiceReviews", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "SupportAlertPending", table: "ServiceReviews", type: "bit", nullable: false, defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ReviewReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    ServiceReviewId = table.Column<int>(type: "int", nullable: false),
                    ReporterUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsResolved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewReports", item => item.Id);
                    table.ForeignKey("FK_ReviewReports_ServiceReviews_ServiceReviewId", item => item.ServiceReviewId,
                        "ServiceReviews", "Id", onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.CreateIndex("IX_ReviewReports_ServiceReviewId", "ReviewReports", "ServiceReviewId");

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Notifications", item => item.Id));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ReviewReports");
            migrationBuilder.DropTable(name: "Notifications");
            migrationBuilder.DropColumn(name: "IsHidden", table: "ServiceReviews");
            migrationBuilder.DropColumn(name: "IsDeleted", table: "ServiceReviews");
            migrationBuilder.DropColumn(name: "SupportAlertPending", table: "ServiceReviews");
        }
    }
}
