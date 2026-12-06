using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HabityFit.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddExerciseSetCompletedAndWorkoutSessionTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "COMPLETED",
                table: "EXERCISE_SETS",
                type: "boolean",
                nullable: false,
                defaultValue: false)
                .Annotation("Relational:ColumnOrder", 11);

            migrationBuilder.AddColumn<string>(
                name: "TITLE",
                table: "WORKOUT_SESSIONS",
                type: "text",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "COMPLETED",
                table: "EXERCISE_SETS");

            migrationBuilder.DropColumn(
                name: "TITLE",
                table: "WORKOUT_SESSIONS");
        }
    }
}
