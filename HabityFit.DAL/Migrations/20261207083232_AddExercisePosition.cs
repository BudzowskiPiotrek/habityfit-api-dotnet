using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HabityFit.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddExercisePosition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "POSITION",
                table: "EXERCISE",
                type: "text",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.CreateIndex(
                name: "IX_USERS_EMAIL",
                table: "USERS",
                column: "EMAIL",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_USER_INVITATIONS_TOKEN",
                table: "USER_INVITATIONS",
                column: "TOKEN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_USERS_EMAIL",
                table: "USERS");

            migrationBuilder.DropIndex(
                name: "IX_USER_INVITATIONS_TOKEN",
                table: "USER_INVITATIONS");

            migrationBuilder.DropColumn(
                name: "POSITION",
                table: "EXERCISE");
        }
    }
}
