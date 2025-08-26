using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Createadmissionrecorddetailsaddedsomeothereditinpersonaldetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonalDetailsId",
                table: "PersonalDetails",
                newName: "AdmissionRecordsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AdmissionRecordsId",
                table: "PersonalDetails",
                newName: "PersonalDetailsId");
        }
    }
}
