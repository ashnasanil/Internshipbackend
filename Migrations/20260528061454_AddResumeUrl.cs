using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternshipHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddResumeUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "StudentProfiles",
                keyColumn: "ResumeUrl",
                keyValue: null,
                column: "ResumeUrl",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ResumeUrl",
                table: "StudentProfiles",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ResumeUrl",
                table: "StudentProfiles",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
