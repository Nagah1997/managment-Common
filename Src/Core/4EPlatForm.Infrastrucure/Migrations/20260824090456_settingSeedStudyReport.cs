using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class settingSeedStudyReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClanderItemDto",
                columns: table => new
                {
                    SourceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: true),
                    IsFinished = table.Column<bool>(type: "bit", nullable: true),
                    RelevantDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResponsibleUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResponsibleUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponsibleImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponsibleFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupervisorUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TaskTypeNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaskTypeNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JudgmentCount = table.Column<int>(type: "int", nullable: true),
                    StudyType = table.Column<int>(type: "int", nullable: true),
                    TeamMemberType = table.Column<int>(type: "int", nullable: true),
                    ItemType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PleadingData = table.Column<int>(type: "int", nullable: true),
                    BlogType = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "JudgmentReportsBlogArchives",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlogType = table.Column<int>(type: "int", nullable: false),
                    JudgmentCount = table.Column<int>(type: "int", nullable: false),
                    PublishType = table.Column<int>(type: "int", nullable: false),
                    PublishDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StageTeamsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "JudgmentReportsReturnedJudgments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JudgmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumberOfJudgment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JudgmentType = table.Column<int>(type: "int", nullable: true),
                    ReturnedFromStageType = table.Column<int>(type: "int", nullable: true),
                    ReturnedFromUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReturnedFromUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReturnedToStageType = table.Column<int>(type: "int", nullable: true),
                    ReturnedToUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReturnedToUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReturnNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "OperationalReportStatisticsDto",
                columns: table => new
                {
                    TasksInProgress = table.Column<int>(type: "int", nullable: false),
                    TasksCompleted = table.Column<int>(type: "int", nullable: false),
                    TotalJudgments = table.Column<int>(type: "int", nullable: false),
                    CompletionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "StudyReportsCurrentStudies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudyType = table.Column<int>(type: "int", nullable: false),
                    StudyWeight = table.Column<int>(type: "int", nullable: false),
                    LKTransactionTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TransactionTypeNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionTypeNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudyStatus = table.Column<int>(type: "int", nullable: false),
                    FinalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LKStudyDirectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StudyDirectionNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudyDirectionNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LKTransactionLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TransactionLevelNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionLevelNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LKSecretLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SecretLevelNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecretLevelNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClanderItemDto");

            migrationBuilder.DropTable(
                name: "JudgmentReportsBlogArchives");

            migrationBuilder.DropTable(
                name: "JudgmentReportsReturnedJudgments");

            migrationBuilder.DropTable(
                name: "OperationalReportStatisticsDto");

            migrationBuilder.DropTable(
                name: "StudyReportsCurrentStudies");
        }
    }
}
