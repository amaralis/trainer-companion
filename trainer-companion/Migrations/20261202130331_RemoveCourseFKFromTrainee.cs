using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace trainer_companion.Migrations;

/// <inheritdoc />
public partial class _20261202130331_RemoveCourseFKFromTrainee : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CourseId",
            table: "Trainees");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "CourseId",
            table: "Trainees",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);
    }
}
