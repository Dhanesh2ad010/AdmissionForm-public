using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Changeinacadmictableremovesomefield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameOfStd6thTo10th",
                table: "AcademicDetails");

            migrationBuilder.DropColumn(
                name: "SchoolNameOfStd11thTo12th",
                table: "AcademicDetails");

            migrationBuilder.DropColumn(
                name: "Std11thTo12thSchoolType",
                table: "AcademicDetails");

            migrationBuilder.DropColumn(
                name: "Std6thTo10thSchoolType",
                table: "AcademicDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameOfStd6thTo10th",
                table: "AcademicDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "SchoolNameOfStd11thTo12th",
                table: "AcademicDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Std11thTo12thSchoolType",
                table: "AcademicDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Std6thTo10thSchoolType",
                table: "AcademicDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
