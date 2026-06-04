using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternshipHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddInternshipIdToMaterials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InternshipId",
                table: "StudyMaterials",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternshipId",
                table: "StudyMaterials");
        }
    }
}
