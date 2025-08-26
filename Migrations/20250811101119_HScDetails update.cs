using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class HScDetailsupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RollNumber11th",
                table: "HSCDetails",
                newName: "RollNumber12th");

            migrationBuilder.RenameColumn(
                name: "RegisterNumber11th",
                table: "HSCDetails",
                newName: "RegisterNumber12th");

            migrationBuilder.RenameColumn(
                name: "MarkSheetNumber11th",
                table: "HSCDetails",
                newName: "MarkSheetNumber12th");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RollNumber12th",
                table: "HSCDetails",
                newName: "RollNumber11th");

            migrationBuilder.RenameColumn(
                name: "RegisterNumber12th",
                table: "HSCDetails",
                newName: "RegisterNumber11th");

            migrationBuilder.RenameColumn(
                name: "MarkSheetNumber12th",
                table: "HSCDetails",
                newName: "MarkSheetNumber11th");
        }
    }
}
