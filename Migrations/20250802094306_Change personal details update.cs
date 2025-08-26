using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Changepersonaldetailsupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AadhaarNumber",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 12,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "AdmissionFor",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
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
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunicationAddressDistrict",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunicationAddressLocation",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunicationAddressNo",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunicationAddressState",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunicationAddressStreet",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunicationeAddressPincode",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 6,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunicationeAddressTaluk",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Community",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CommunityNumber",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfBirth",
                table: "PersonalDetails",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FatherMobileNo",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 10,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "FatherProfilePhoto",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "GuardianMobileNo",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 10,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "GuardianName",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Mode",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "MotherMobileNo",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 10,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "MotherProfilePhoto",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MotherTongue",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Nativity",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddressDistrict",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddressLocation",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddressNo",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddressPincode",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 6,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddressState",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddressStreet",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddressTaluk",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PersonalEmailID",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PersonalMobileNo",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 10,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "ProfilePhoto",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Quota",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "RegisterationNumber",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Religion",
                table: "PersonalDetails",
                type: "varchar(255)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "RollNumber",
                table: "PersonalDetails",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Signature",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AadhaarNumber",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "AdmissionFor",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Age",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Caste",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunicationAddressDistrict",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunicationAddressLocation",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunicationAddressNo",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunicationAddressState",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunicationAddressStreet",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunicationeAddressPincode",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunicationeAddressTaluk",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Community",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "CommunityNumber",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "FatherMobileNo",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "FatherName",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "FatherProfilePhoto",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "GuardianMobileNo",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "GuardianName",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Mode",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "MotherMobileNo",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "MotherName",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "MotherProfilePhoto",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "MotherTongue",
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
                name: "PermanentAddressDistrict",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PermanentAddressLocation",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PermanentAddressNo",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PermanentAddressPincode",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PermanentAddressState",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PermanentAddressStreet",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PermanentAddressTaluk",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PersonalEmailID",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "PersonalMobileNo",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "ProfilePhoto",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Quota",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "RegisterationNumber",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Religion",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "RollNumber",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "Signature",
                table: "PersonalDetails");
        }
    }
}
