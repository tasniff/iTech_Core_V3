using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientInvoiceTotals : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientInvoiceTotals",
                columns: table => new
                {
                    ClientInvoiceId = table.Column<int>(nullable: false),
                    ClientRateId = table.Column<int>(nullable: false),
                    ClientRateName = table.Column<string>(maxLength: 250, nullable: false),
                    CompanyRateId = table.Column<int>(nullable: false),
                    CompanyRateName = table.Column<string>(maxLength: 250, nullable: false),
                    Quantity = table.Column<decimal>(nullable: false),
                    CompanyRate = table.Column<decimal>(nullable: false),
                    Total = table.Column<decimal>(nullable: false),
                    DateGenerated = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientInvoiceTotals", x => new { x.ClientInvoiceId, x.ClientRateId });
                    table.ForeignKey(
                        name: "FK_ClientInvoiceTotals_ClientInvoices_ClientInvoiceId",
                        column: x => x.ClientInvoiceId,
                        principalTable: "ClientInvoices",
                        principalColumn: "ClientInvoiceId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceTotals_ClientRates_ClientRateId",
                        column: x => x.ClientRateId,
                        principalTable: "ClientRates",
                        principalColumn: "ClientRateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceTotals_ClientRateId",
                table: "ClientInvoiceTotals",
                column: "ClientRateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientInvoiceTotals");
        }
    }
}
