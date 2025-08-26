using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Checkdiplamo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TotalPercentages",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 100)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaTotalMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 5)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaObtainMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 100)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "TotalPercentages",
                keyValue: null,
                column: "TotalPercentages",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TotalPercentages",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 100,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "DiplomaTotalMark",
                keyValue: null,
                column: "DiplomaTotalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaTotalMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 5,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "DiplomaObtainMark",
                keyValue: null,
                column: "DiplomaObtainMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaObtainMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 100,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
