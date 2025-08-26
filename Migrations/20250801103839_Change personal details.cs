using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Changepersonaldetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aadhaar_Number",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "AdmissionExit",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "AdmissionQuota",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Age",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Caste",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Community",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunityNumber",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "EMIS_ID",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Father_Name",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Father_Phone_Number",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Guardian_Name",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Guardian_Phone_Number",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Mother_Name",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Mother_Phone_Number",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Mother_Tongue",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Nativity",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Personal_Email",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Personal_Phone_Number",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Register_Number",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Religion",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Roll_No",
                table: "PersonalDetails");

            migrationBuilder.RenameColumn(
                name: "Date_of_Birth",
                table: "PersonalDetails",
                newName: "AdmissionDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AdmissionDate",
                table: "PersonalDetails",
                newName: "Date_of_Birth");

            migrationBuilder.AddColumn<string>(
                name: "Aadhaar_Number",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 20,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "AdmissionExit",
                table: "PersonalDetails",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "AdmissionQuota",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Caste",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Community",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunityNumber",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "PersonalDetails",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "EMIS_ID",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Father_Name",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Father_Phone_Number",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Guardian_Name",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Guardian_Phone_Number",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Mother_Name",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Mother_Phone_Number",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Mother_Tongue",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Nativity",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Personal_Email",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Personal_Phone_Number",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 15,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Register_Number",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Religion",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Roll_No",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
