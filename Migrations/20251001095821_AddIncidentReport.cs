using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisasterReliefApp.Migrations
{
    /// <inheritdoc />
    public partial class AddIncidentReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentReports_Users_UserId",
                table: "IncidentReports");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IncidentReports",
                table: "IncidentReports");

            migrationBuilder.RenameTable(
                name: "IncidentReports",
                newName: "Incidents");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Incidents",
                newName: "UserID");

            migrationBuilder.RenameColumn(
                name: "IncidentReportId",
                table: "Incidents",
                newName: "IncidentID");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentReports_UserId",
                table: "Incidents",
                newName: "IX_Incidents_UserID");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Incidents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Incidents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Incidents",
                table: "Incidents",
                column: "IncidentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Users_UserID",
                table: "Incidents",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Users_UserID",
                table: "Incidents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Incidents",
                table: "Incidents");

            migrationBuilder.RenameTable(
                name: "Incidents",
                newName: "IncidentReports");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "IncidentReports",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "IncidentID",
                table: "IncidentReports",
                newName: "IncidentReportId");

            migrationBuilder.RenameIndex(
                name: "IX_Incidents_UserID",
                table: "IncidentReports",
                newName: "IX_IncidentReports_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "IncidentReports",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "IncidentReports",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddPrimaryKey(
                name: "PK_IncidentReports",
                table: "IncidentReports",
                column: "IncidentReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentReports_Users_UserId",
                table: "IncidentReports",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
