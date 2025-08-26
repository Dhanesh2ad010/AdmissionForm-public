using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Createadmissionrecorddetailsadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdmittedCategory",
                table: "AdmissionRecords",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "AllottedCommunity",
                table: "AdmissionRecords",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "CertificateStatus",
                table: "AdmissionRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CertificateVerificationDate",
                table: "AdmissionRecords",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GroupCode",
                table: "AdmissionRecords",
                type: "varchar(255)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Round",
                table: "AdmissionRecords",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdmittedCategory",
                table: "AdmissionRecords");

            migrationBuilder.DropColumn(
                name: "AllottedCommunity",
                table: "AdmissionRecords");

            migrationBuilder.DropColumn(
                name: "CertificateStatus",
                table: "AdmissionRecords");

            migrationBuilder.DropColumn(
                name: "CertificateVerificationDate",
                table: "AdmissionRecords");

            migrationBuilder.DropColumn(
                name: "GroupCode",
                table: "AdmissionRecords");

            migrationBuilder.DropColumn(
                name: "Round",
                table: "AdmissionRecords");
        }
    }
}
