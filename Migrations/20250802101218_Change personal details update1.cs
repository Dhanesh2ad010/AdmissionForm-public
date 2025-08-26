using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Changepersonaldetailsupdate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FatherProfilePhoto",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "MotherProfilePhoto",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "ProfilePhoto",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Signature",
                table: "PersonalDetails");

            migrationBuilder.AlterColumn<string>(
                name: "DateOfBirth",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "DateOfBirth",
                table: "PersonalDetails",
                type: "date",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "FatherProfilePhoto",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MotherProfilePhoto",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProfilePhoto",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Signature",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
