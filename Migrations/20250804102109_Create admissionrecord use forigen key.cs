using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Createadmissionrecorduseforigenkey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdmissionRecordsId",
                table: "TransportDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SchoolDetailsId",
                table: "SSLCDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AdmissionRecordsId",
                table: "SchoolDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HSCDetailsId",
                table: "SchoolDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SSLCDetailsId",
                table: "SchoolDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PersonalDetailsId",
                table: "PersonalDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SchoolDetailsId",
                table: "HSCDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AdmissionRecordsId",
                table: "AcademicDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AdmissionRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    AdmissionNo = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AdmissionFor = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quota = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Department = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Mode = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PersonalDetailsId = table.Column<int>(type: "int", nullable: false),
                    AcademicDetailsId = table.Column<int>(type: "int", nullable: false),
                    SchoolDetailsId = table.Column<int>(type: "int", nullable: true),
                    TransportDetailsId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionRecords_AcademicDetails_AcademicDetailsId",
                        column: x => x.AcademicDetailsId,
                        principalTable: "AcademicDetails",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdmissionRecords_PersonalDetails_PersonalDetailsId",
                        column: x => x.PersonalDetailsId,
                        principalTable: "PersonalDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdmissionRecords_SchoolDetails_SchoolDetailsId",
                        column: x => x.SchoolDetailsId,
                        principalTable: "SchoolDetails",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_AdmissionRecords_TransportDetails_TransportDetailsId",
                        column: x => x.TransportDetailsId,
                        principalTable: "TransportDetails",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolDetails_HSCDetailsId",
                table: "SchoolDetails",
                column: "HSCDetailsId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolDetails_SSLCDetailsId",
                table: "SchoolDetails",
                column: "SSLCDetailsId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionRecords_AcademicDetailsId",
                table: "AdmissionRecords",
                column: "AcademicDetailsId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionRecords_PersonalDetailsId",
                table: "AdmissionRecords",
                column: "PersonalDetailsId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionRecords_SchoolDetailsId",
                table: "AdmissionRecords",
                column: "SchoolDetailsId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionRecords_TransportDetailsId",
                table: "AdmissionRecords",
                column: "TransportDetailsId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolDetails_HSCDetails_HSCDetailsId",
                table: "SchoolDetails",
                column: "HSCDetailsId",
                principalTable: "HSCDetails",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolDetails_SSLCDetails_SSLCDetailsId",
                table: "SchoolDetails",
                column: "SSLCDetailsId",
                principalTable: "SSLCDetails",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchoolDetails_HSCDetails_HSCDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SchoolDetails_SSLCDetails_SSLCDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropTable(
                name: "AdmissionRecords");

            migrationBuilder.DropIndex(
                name: "IX_SchoolDetails_HSCDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropIndex(
                name: "IX_SchoolDetails_SSLCDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropColumn(
                name: "AdmissionRecordsId",
                table: "TransportDetails");

            migrationBuilder.DropColumn(
                name: "SchoolDetailsId",
                table: "SSLCDetails");

            migrationBuilder.DropColumn(
                name: "AdmissionRecordsId",
                table: "SchoolDetails");

            migrationBuilder.DropColumn(
                name: "HSCDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropColumn(
                name: "SSLCDetailsId",
                table: "SchoolDetails");

            migrationBuilder.DropColumn(
                name: "PersonalDetailsId",
                table: "PersonalDetails");

            migrationBuilder.DropColumn(
                name: "SchoolDetailsId",
                table: "HSCDetails");

            migrationBuilder.DropColumn(
                name: "AdmissionRecordsId",
                table: "AcademicDetails");
        }
    }
}
