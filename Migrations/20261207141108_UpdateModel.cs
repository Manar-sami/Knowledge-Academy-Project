using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Knowledge_Academy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "trainerId",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_trainerId",
                table: "Courses",
                column: "trainerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Trainers_trainerId",
                table: "Courses",
                column: "trainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Trainers_trainerId",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_Courses_trainerId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "trainerId",
                table: "Courses");
        }
    }
}
