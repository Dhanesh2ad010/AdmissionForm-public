using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdmissionForm.Migrations
{
    /// <inheritdoc />
    public partial class Createadmissionrecorddetails3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CommunicationeAddressTaluk",
                table: "PersonalDetails",
                newName: "CommunicationAddressTaluk");

            migrationBuilder.RenameColumn(
                name: "CommunicationeAddressPincode",
                table: "PersonalDetails",
                newName: "CommunicationAddressPincode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CommunicationAddressTaluk",
                table: "PersonalDetails",
                newName: "CommunicationeAddressTaluk");

            migrationBuilder.RenameColumn(
                name: "CommunicationAddressPincode",
                table: "PersonalDetails",
                newName: "CommunicationeAddressPincode");
        }
    }
}
