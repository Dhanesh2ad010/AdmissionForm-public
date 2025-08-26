using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class changeinacadmictable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BankHolderName",
                table: "AcademicDetails",
                newName: "AccountHolderName");

            migrationBuilder.AlterColumn<string>(
                name: "Studiedin12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolType12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolType11th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolName12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolName11th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolMedium12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolMedium11th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolCategory12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolCategory11th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "RollNumber12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "RegisterNumber12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "PlaceofSchool12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "PlaceofSchool11th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "PassingYear12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "PassingYear11th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "MarkSheetNumber12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "EducationQualification12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "YearOfPassing",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Sem4TotalMark",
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
                name: "Sem4ObtainMark",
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
                name: "Sem3TotalMark",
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
                name: "Sem3ObtainMark",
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
                name: "Sem2TotalMark",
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
                name: "Sem2ObtainMark",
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
                name: "Sem1TotalMark",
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
                name: "Sem1ObtainMark",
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
                name: "PolytechnicCollegePlace",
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
                name: "NameOfThePolytechnicCollege",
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
                name: "MediumOfStudy",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaStudiedIn",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaRegisterNo",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaCertificateNo",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AccountHolderName",
                table: "AcademicDetails",
                newName: "BankHolderName");

            migrationBuilder.UpdateData(
                table: "HSCDetails",
                keyColumn: "Studiedin12th",
                keyValue: null,
                column: "Studiedin12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Studiedin12th",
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
                keyColumn: "SchoolType12th",
                keyValue: null,
                column: "SchoolType12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolType12th",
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
                keyColumn: "SchoolType11th",
                keyValue: null,
                column: "SchoolType11th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolType11th",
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
                keyColumn: "SchoolName12th",
                keyValue: null,
                column: "SchoolName12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolName12th",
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
                keyColumn: "SchoolName11th",
                keyValue: null,
                column: "SchoolName11th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolName11th",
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
                keyColumn: "SchoolMedium12th",
                keyValue: null,
                column: "SchoolMedium12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolMedium12th",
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
                keyColumn: "SchoolMedium11th",
                keyValue: null,
                column: "SchoolMedium11th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolMedium11th",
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
                keyColumn: "SchoolCategory12th",
                keyValue: null,
                column: "SchoolCategory12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolCategory12th",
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
                keyColumn: "SchoolCategory11th",
                keyValue: null,
                column: "SchoolCategory11th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SchoolCategory11th",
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
                keyColumn: "RollNumber12th",
                keyValue: null,
                column: "RollNumber12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "RollNumber12th",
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
                keyColumn: "RegisterNumber12th",
                keyValue: null,
                column: "RegisterNumber12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "RegisterNumber12th",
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
                keyColumn: "PlaceofSchool12th",
                keyValue: null,
                column: "PlaceofSchool12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "PlaceofSchool12th",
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
                keyColumn: "PlaceofSchool11th",
                keyValue: null,
                column: "PlaceofSchool11th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "PlaceofSchool11th",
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
                keyColumn: "PassingYear12th",
                keyValue: null,
                column: "PassingYear12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "PassingYear12th",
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
                keyColumn: "PassingYear11th",
                keyValue: null,
                column: "PassingYear11th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "PassingYear11th",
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
                keyColumn: "MarkSheetNumber12th",
                keyValue: null,
                column: "MarkSheetNumber12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "MarkSheetNumber12th",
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
                keyColumn: "EducationQualification12th",
                keyValue: null,
                column: "EducationQualification12th",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "EducationQualification12th",
                table: "HSCDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "YearOfPassing",
                keyValue: null,
                column: "YearOfPassing",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "YearOfPassing",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "Sem4TotalMark",
                keyValue: null,
                column: "Sem4TotalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem4TotalMark",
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
                keyColumn: "Sem4ObtainMark",
                keyValue: null,
                column: "Sem4ObtainMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem4ObtainMark",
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
                keyColumn: "Sem3TotalMark",
                keyValue: null,
                column: "Sem3TotalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem3TotalMark",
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
                keyColumn: "Sem3ObtainMark",
                keyValue: null,
                column: "Sem3ObtainMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem3ObtainMark",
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
                keyColumn: "Sem2TotalMark",
                keyValue: null,
                column: "Sem2TotalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem2TotalMark",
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
                keyColumn: "Sem2ObtainMark",
                keyValue: null,
                column: "Sem2ObtainMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem2ObtainMark",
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
                keyColumn: "Sem1TotalMark",
                keyValue: null,
                column: "Sem1TotalMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem1TotalMark",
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
                keyColumn: "Sem1ObtainMark",
                keyValue: null,
                column: "Sem1ObtainMark",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sem1ObtainMark",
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
                keyColumn: "PolytechnicCollegePlace",
                keyValue: null,
                column: "PolytechnicCollegePlace",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "PolytechnicCollegePlace",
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
                keyColumn: "NameOfThePolytechnicCollege",
                keyValue: null,
                column: "NameOfThePolytechnicCollege",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "NameOfThePolytechnicCollege",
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
                keyColumn: "MediumOfStudy",
                keyValue: null,
                column: "MediumOfStudy",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "MediumOfStudy",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "DiplomaStudiedIn",
                keyValue: null,
                column: "DiplomaStudiedIn",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaStudiedIn",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "DiplomaRegisterNo",
                keyValue: null,
                column: "DiplomaRegisterNo",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaRegisterNo",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "DiplomoDetails",
                keyColumn: "DiplomaCertificateNo",
                keyValue: null,
                column: "DiplomaCertificateNo",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "DiplomaCertificateNo",
                table: "DiplomoDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
