using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Updateadmissionrecorddetailstr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAcademic",
                table: "Departments",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "ID",
                keyValue: 1,
                column: "IsAcademic",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAcademic",
                table: "Departments");
        }
    }
}
