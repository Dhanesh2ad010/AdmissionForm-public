using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class diplomarequiadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Sem6TotalMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 15)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Sem6ObtainMark",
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
                name: "Sem5TotalMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 15)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Sem5ObtainMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 15)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "Sem6TotalMark",
                keyValue: null,
                column: "Sem6TotalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem6TotalMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 15,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "Sem6ObtainMark",
                keyValue: null,
                column: "Sem6ObtainMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem6ObtainMark",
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
                keyColumn: "Sem5TotalMark",
                keyValue: null,
                column: "Sem5TotalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem5TotalMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 15,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "Sem5ObtainMark",
                keyValue: null,
                column: "Sem5ObtainMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem5ObtainMark",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 15,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
