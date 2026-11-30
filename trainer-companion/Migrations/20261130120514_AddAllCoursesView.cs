using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace trainer_companion.Migrations;

/// <inheritdoc />
public partial class _20261130120514_AddAllCoursesView : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "CourseId",
            table: "Students",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Students_CourseId",
            table: "Students",
            column: "CourseId");

        migrationBuilder.AddForeignKey(
            name: "FK_Students_Courses_CourseId",
            table: "Students",
            column: "CourseId",
            principalTable: "Courses",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Students_Courses_CourseId",
            table: "Students");

        migrationBuilder.DropIndex(
            name: "IX_Students_CourseId",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "CourseId",
            table: "Students");
    }
}
