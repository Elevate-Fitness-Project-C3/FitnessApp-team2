using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingService.Migrations;

public partial class EnforceOneActiveUserTrainingProgram : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_UserTrainingPrograms_UserId",
            table: "UserTrainingPrograms");

        migrationBuilder.CreateIndex(
            name: "IX_UserTrainingPrograms_UserId",
            table: "UserTrainingPrograms",
            column: "UserId",
            unique: true,
            filter: "[Status] = 1");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_UserTrainingPrograms_UserId",
            table: "UserTrainingPrograms");

        migrationBuilder.CreateIndex(
            name: "IX_UserTrainingPrograms_UserId",
            table: "UserTrainingPrograms",
            column: "UserId",
            unique: false);
    }
}
