using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientInvoiceWorks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientInvoiceWorks",
                columns: table => new
                {
                    ClientInvoiceWorkId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientInvoiceId = table.Column<int>(nullable: false),
                    ClientTicketWorkId = table.Column<int>(nullable: false),
                    DateAdded = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientInvoiceWorks", x => x.ClientInvoiceWorkId);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceWorks_ClientInvoices_ClientInvoiceId",
                        column: x => x.ClientInvoiceId,
                        principalTable: "ClientInvoices",
                        principalColumn: "ClientInvoiceId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceWorks_ClientTicketWorks_ClientTicketWorkId",
                        column: x => x.ClientTicketWorkId,
                        principalTable: "ClientTicketWorks",
                        principalColumn: "ClientTicketWorkId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceWorks_ClientInvoiceId",
                table: "ClientInvoiceWorks",
                column: "ClientInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceWorks_ClientTicketWorkId",
                table: "ClientInvoiceWorks",
                column: "ClientTicketWorkId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientInvoiceWorks");
        }
    }
}
