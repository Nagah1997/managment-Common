using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class AddRegularPeriodrelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystematicPeriods_RegularPeriods_RegularPeriodId",
                table: "SystematicPeriods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserVacations",
                table: "UserVacations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystematicPeriods",
                table: "SystematicPeriods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RegularPeriods",
                table: "RegularPeriods");

            migrationBuilder.RenameTable(
                name: "UserVacations",
                newName: "UserVacation");

            migrationBuilder.RenameTable(
                name: "SystematicPeriods",
                newName: "SystematicPeriod");

            migrationBuilder.RenameTable(
                name: "RegularPeriods",
                newName: "RegularPeriod");

            migrationBuilder.RenameIndex(
                name: "IX_SystematicPeriods_RegularPeriodId",
                table: "SystematicPeriod",
                newName: "IX_SystematicPeriod_RegularPeriodId");

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                table: "SystematicPeriod",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                table: "SystematicPeriod",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserVacation",
                table: "UserVacation",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystematicPeriod",
                table: "SystematicPeriod",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RegularPeriod",
                table: "RegularPeriod",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystematicPeriod_RegularPeriod_RegularPeriodId",
                table: "SystematicPeriod",
                column: "RegularPeriodId",
                principalTable: "RegularPeriod",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystematicPeriod_RegularPeriod_RegularPeriodId",
                table: "SystematicPeriod");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserVacation",
                table: "UserVacation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SystematicPeriod",
                table: "SystematicPeriod");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RegularPeriod",
                table: "RegularPeriod");

            migrationBuilder.RenameTable(
                name: "UserVacation",
                newName: "UserVacations");

            migrationBuilder.RenameTable(
                name: "SystematicPeriod",
                newName: "SystematicPeriods");

            migrationBuilder.RenameTable(
                name: "RegularPeriod",
                newName: "RegularPeriods");

            migrationBuilder.RenameIndex(
                name: "IX_SystematicPeriod_RegularPeriodId",
                table: "SystematicPeriods",
                newName: "IX_SystematicPeriods_RegularPeriodId");

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                table: "SystematicPeriods",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                table: "SystematicPeriods",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserVacations",
                table: "UserVacations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystematicPeriods",
                table: "SystematicPeriods",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RegularPeriods",
                table: "RegularPeriods",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystematicPeriods_RegularPeriods_RegularPeriodId",
                table: "SystematicPeriods",
                column: "RegularPeriodId",
                principalTable: "RegularPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
