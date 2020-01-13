using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientRate3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientRate_Clients_ClientId",
                table: "ClientRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientRate_CompanyRate_CompanyRateId",
                table: "ClientRate");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientRate",
                table: "ClientRate");

            migrationBuilder.RenameTable(
                name: "ClientRate",
                newName: "ClientRates");

            migrationBuilder.RenameIndex(
                name: "IX_ClientRate_CompanyRateId",
                table: "ClientRates",
                newName: "IX_ClientRates_CompanyRateId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientRate_ClientId",
                table: "ClientRates",
                newName: "IX_ClientRates_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientRates",
                table: "ClientRates",
                column: "ClientRateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientRates_Clients_ClientId",
                table: "ClientRates",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "ClientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientRates_CompanyRate_CompanyRateId",
                table: "ClientRates",
                column: "CompanyRateId",
                principalTable: "CompanyRate",
                principalColumn: "CompanyRateId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientRates_Clients_ClientId",
                table: "ClientRates");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientRates_CompanyRate_CompanyRateId",
                table: "ClientRates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientRates",
                table: "ClientRates");

            migrationBuilder.RenameTable(
                name: "ClientRates",
                newName: "ClientRate");

            migrationBuilder.RenameIndex(
                name: "IX_ClientRates_CompanyRateId",
                table: "ClientRate",
                newName: "IX_ClientRate_CompanyRateId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientRates_ClientId",
                table: "ClientRate",
                newName: "IX_ClientRate_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientRate",
                table: "ClientRate",
                column: "ClientRateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientRate_Clients_ClientId",
                table: "ClientRate",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "ClientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientRate_CompanyRate_CompanyRateId",
                table: "ClientRate",
                column: "CompanyRateId",
                principalTable: "CompanyRate",
                principalColumn: "CompanyRateId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
