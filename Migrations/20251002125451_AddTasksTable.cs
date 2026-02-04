using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisasterReliefApp.Migrations
{
    /// <inheritdoc />
    public partial class AddTasksTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskItems_Volunteers_VolunteerId",
                table: "TaskItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TaskItems",
                table: "TaskItems");

            migrationBuilder.RenameTable(
                name: "TaskItems",
                newName: "Tasks");

            migrationBuilder.RenameColumn(
                name: "VolunteerId",
                table: "Tasks",
                newName: "VolunteerID");

            migrationBuilder.RenameColumn(
                name: "TaskItemId",
                table: "Tasks",
                newName: "TaskID");

            migrationBuilder.RenameIndex(
                name: "IX_TaskItems_VolunteerId",
                table: "Tasks",
                newName: "IX_Tasks_VolunteerID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks",
                column: "TaskID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Volunteers_VolunteerID",
                table: "Tasks",
                column: "VolunteerID",
                principalTable: "Volunteers",
                principalColumn: "VolunteerID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Volunteers_VolunteerID",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks");

            migrationBuilder.RenameTable(
                name: "Tasks",
                newName: "TaskItems");

            migrationBuilder.RenameColumn(
                name: "VolunteerID",
                table: "TaskItems",
                newName: "VolunteerId");

            migrationBuilder.RenameColumn(
                name: "TaskID",
                table: "TaskItems",
                newName: "TaskItemId");

            migrationBuilder.RenameIndex(
                name: "IX_Tasks_VolunteerID",
                table: "TaskItems",
                newName: "IX_TaskItems_VolunteerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TaskItems",
                table: "TaskItems",
                column: "TaskItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItems_Volunteers_VolunteerId",
                table: "TaskItems",
                column: "VolunteerId",
                principalTable: "Volunteers",
                principalColumn: "VolunteerID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
