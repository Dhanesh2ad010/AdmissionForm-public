using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Createadmissionrecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdmissionFor",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "AdmissionNo",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "PersonalDetails");

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                table: "PersonalDetails");

            migrationBuilder.AddColumn<string>(
                name: "AdmissionFor",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "AdmissionNo",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
