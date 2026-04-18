using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Agent_Web_App.Migrations
{
    /// <inheritdoc />
    public partial class InitialAgencyTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgencyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PlsAgencyNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HwidPls = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartOfOperations = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RftiDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AaFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AaTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AaMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SuretyBondFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SuretyBondTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SbMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SbPolicyNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Municipality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CivilStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Occupation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zipcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AaDateSigned = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransferOfSiteHistory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransferOfOwnershipHistory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlockingUnblocking = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    No = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agencies", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agencies");
        }
    }
}
