using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class RenameCompanyRates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientRates_CompanyRate_CompanyRateId",
                table: "ClientRates");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyRate_BillingTypes_BillingTypeId",
                table: "CompanyRate");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyRate_Companies_CompanyId",
                table: "CompanyRate");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyRate",
                table: "CompanyRate");

            migrationBuilder.DropColumn(
                name: "Body",
                table: "ClientTicketEmails");

            migrationBuilder.RenameTable(
                name: "CompanyRate",
                newName: "CompanyRates");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyRate_CompanyId",
                table: "CompanyRates",
                newName: "IX_CompanyRates_CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyRate_BillingTypeId",
                table: "CompanyRates",
                newName: "IX_CompanyRates_BillingTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyRates",
                table: "CompanyRates",
                column: "CompanyRateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientRates_CompanyRates_CompanyRateId",
                table: "ClientRates",
                column: "CompanyRateId",
                principalTable: "CompanyRates",
                principalColumn: "CompanyRateId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyRates_BillingTypes_BillingTypeId",
                table: "CompanyRates",
                column: "BillingTypeId",
                principalTable: "BillingTypes",
                principalColumn: "BillingTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyRates_Companies_CompanyId",
                table: "CompanyRates",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientRates_CompanyRates_CompanyRateId",
                table: "ClientRates");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyRates_BillingTypes_BillingTypeId",
                table: "CompanyRates");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyRates_Companies_CompanyId",
                table: "CompanyRates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyRates",
                table: "CompanyRates");

            migrationBuilder.RenameTable(
                name: "CompanyRates",
                newName: "CompanyRate");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyRates_CompanyId",
                table: "CompanyRate",
                newName: "IX_CompanyRate_CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyRates_BillingTypeId",
                table: "CompanyRate",
                newName: "IX_CompanyRate_BillingTypeId");

            migrationBuilder.AddColumn<string>(
                name: "Body",
                table: "ClientTicketEmails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyRate",
                table: "CompanyRate",
                column: "CompanyRateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientRates_CompanyRate_CompanyRateId",
                table: "ClientRates",
                column: "CompanyRateId",
                principalTable: "CompanyRate",
                principalColumn: "CompanyRateId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyRate_BillingTypes_BillingTypeId",
                table: "CompanyRate",
                column: "BillingTypeId",
                principalTable: "BillingTypes",
                principalColumn: "BillingTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyRate_Companies_CompanyId",
                table: "CompanyRate",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
