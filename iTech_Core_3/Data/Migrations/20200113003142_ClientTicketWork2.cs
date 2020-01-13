using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketWork2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketWorks_CompanyRate_CompanyRateId",
                table: "ClientTicketWorks");

            migrationBuilder.DropIndex(
                name: "IX_ClientTicketWorks_CompanyRateId",
                table: "ClientTicketWorks");

            migrationBuilder.DropColumn(
                name: "CompanyRateId",
                table: "ClientTicketWorks");

            migrationBuilder.AddColumn<int>(
                name: "ClientRateId",
                table: "ClientTicketWorks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketWorks_ClientRateId",
                table: "ClientTicketWorks",
                column: "ClientRateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketWorks_ClientRates_ClientRateId",
                table: "ClientTicketWorks",
                column: "ClientRateId",
                principalTable: "ClientRates",
                principalColumn: "ClientRateId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketWorks_ClientRates_ClientRateId",
                table: "ClientTicketWorks");

            migrationBuilder.DropIndex(
                name: "IX_ClientTicketWorks_ClientRateId",
                table: "ClientTicketWorks");

            migrationBuilder.DropColumn(
                name: "ClientRateId",
                table: "ClientTicketWorks");

            migrationBuilder.AddColumn<int>(
                name: "CompanyRateId",
                table: "ClientTicketWorks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketWorks_CompanyRateId",
                table: "ClientTicketWorks",
                column: "CompanyRateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketWorks_CompanyRate_CompanyRateId",
                table: "ClientTicketWorks",
                column: "CompanyRateId",
                principalTable: "CompanyRate",
                principalColumn: "CompanyRateId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
