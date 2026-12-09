using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Knowledge_Academy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModelcourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Trainers_trainerId",
                table: "Courses");

            migrationBuilder.RenameColumn(
                name: "trainerId",
                table: "Courses",
                newName: "TrainerId");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_trainerId",
                table: "Courses",
                newName: "IX_Courses_TrainerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Trainers_TrainerId",
                table: "Courses",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Trainers_TrainerId",
                table: "Courses");

            migrationBuilder.RenameColumn(
                name: "TrainerId",
                table: "Courses",
                newName: "trainerId");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_TrainerId",
                table: "Courses",
                newName: "IX_Courses_trainerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Trainers_trainerId",
                table: "Courses",
                column: "trainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
