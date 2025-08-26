using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class HScDetailsupdatenullfield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocVocationalTheoryName",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocVocationalTheoryMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocTotalMarks",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocPracticalMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocPCMAverage",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocMathematicsOrPhysicsName",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocMathematicsOrPhysicsMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocLanguageMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocEnglishMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocCutOffMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocChemistryMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaTotalMarks",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaPhysicsMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaPCMAverage",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaMathematicsMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaLanguageMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaEnglishMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaElectiveName",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaElectiveMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaCutOffMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaChemistryMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocVocationalTheoryName",
                keyValue: null,
                column: "TwelfthStdVocVocationalTheoryName",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocVocationalTheoryName",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocVocationalTheoryMark",
                keyValue: null,
                column: "TwelfthStdVocVocationalTheoryMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocVocationalTheoryMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocTotalMarks",
                keyValue: null,
                column: "TwelfthStdVocTotalMarks",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocTotalMarks",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocPracticalMark",
                keyValue: null,
                column: "TwelfthStdVocPracticalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocPracticalMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocPCMAverage",
                keyValue: null,
                column: "TwelfthStdVocPCMAverage",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocPCMAverage",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocMathematicsOrPhysicsName",
                keyValue: null,
                column: "TwelfthStdVocMathematicsOrPhysicsName",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocMathematicsOrPhysicsName",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocMathematicsOrPhysicsMark",
                keyValue: null,
                column: "TwelfthStdVocMathematicsOrPhysicsMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocMathematicsOrPhysicsMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocLanguageMark",
                keyValue: null,
                column: "TwelfthStdVocLanguageMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocLanguageMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocEnglishMark",
                keyValue: null,
                column: "TwelfthStdVocEnglishMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocEnglishMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocCutOffMark",
                keyValue: null,
                column: "TwelfthStdVocCutOffMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocCutOffMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdVocChemistryMark",
                keyValue: null,
                column: "TwelfthStdVocChemistryMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdVocChemistryMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaTotalMarks",
                keyValue: null,
                column: "TwelfthStdAcaTotalMarks",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaTotalMarks",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaPhysicsMark",
                keyValue: null,
                column: "TwelfthStdAcaPhysicsMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaPhysicsMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaPCMAverage",
                keyValue: null,
                column: "TwelfthStdAcaPCMAverage",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaPCMAverage",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaMathematicsMark",
                keyValue: null,
                column: "TwelfthStdAcaMathematicsMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaMathematicsMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaLanguageMark",
                keyValue: null,
                column: "TwelfthStdAcaLanguageMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaLanguageMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaEnglishMark",
                keyValue: null,
                column: "TwelfthStdAcaEnglishMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaEnglishMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaElectiveName",
                keyValue: null,
                column: "TwelfthStdAcaElectiveName",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaElectiveName",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaElectiveMark",
                keyValue: null,
                column: "TwelfthStdAcaElectiveMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaElectiveMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaCutOffMark",
                keyValue: null,
                column: "TwelfthStdAcaCutOffMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaCutOffMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "TwelfthStdAcaChemistryMark",
                keyValue: null,
                column: "TwelfthStdAcaChemistryMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "TwelfthStdAcaChemistryMark",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
