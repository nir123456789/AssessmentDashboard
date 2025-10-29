using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssessmentDashboard.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnclass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Class",
                table: "AssessmentRecords",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Class",
                table: "AssessmentRecords");
        }
    }
}
