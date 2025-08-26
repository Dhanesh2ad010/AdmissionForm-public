using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Diplomaaddedandremoveapplyforindiploma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiplomaApplyFor",
                table: "DiplomoDetails");

            migrationBuilder.AddColumn<int>(
                name: "DiplomoDetailsId",
                table: "SchoolDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SchoolDetailsId",
                table: "DiplomoDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolDetails_DiplomoDetailsId",
                table: "SchoolDetails",
                column: "DiplomoDetailsId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolDetails_DiplomoDetails_DiplomoDetailsId",
                table: "SchoolDetails",
                column: "DiplomoDetailsId",
                principalTable: "DiplomoDetails",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchoolDetails_DiplomoDetails_DiplomoDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropIndex(
                name: "IX_SchoolDetails_DiplomoDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropColumn(
                name: "DiplomoDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropColumn(
                name: "SchoolDetailsId",
                table: "DiplomoDetails");

            migrationBuilder.AddColumn<string>(
                name: "DiplomaApplyFor",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
