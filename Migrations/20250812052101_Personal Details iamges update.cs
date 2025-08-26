using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class PersonalDetailsiamgesupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Signature",
                table: "PersonalDetails",
                newName: "SignaturePath");

            migrationBuilder.RenameColumn(
                name: "ProfilePhoto",
                table: "PersonalDetails",
                newName: "ProfilePhotoPath");

            migrationBuilder.RenameColumn(
                name: "MotherProfilePhoto",
                table: "PersonalDetails",
                newName: "MotherProfilePhotoPath");

            migrationBuilder.RenameColumn(
                name: "FatherProfilePhoto",
                table: "PersonalDetails",
                newName: "FatherProfilePhotoPath");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SignaturePath",
                table: "PersonalDetails",
                newName: "Signature");

            migrationBuilder.RenameColumn(
                name: "ProfilePhotoPath",
                table: "PersonalDetails",
                newName: "ProfilePhoto");

            migrationBuilder.RenameColumn(
                name: "MotherProfilePhotoPath",
                table: "PersonalDetails",
                newName: "MotherProfilePhoto");

            migrationBuilder.RenameColumn(
                name: "FatherProfilePhotoPath",
                table: "PersonalDetails",
                newName: "FatherProfilePhoto");
        }
    }
}
