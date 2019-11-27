using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketWorks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientTicketWorks",
                columns: table => new
                {
                    ClientTicketWorkId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientTicketId = table.Column<int>(nullable: false),
                    UserId = table.Column<string>(maxLength: 450, nullable: true),
                    CompanyRateId = table.Column<int>(nullable: true),
                    DateWorkDone = table.Column<DateTime>(nullable: false),
                    Hours = table.Column<double>(nullable: false),
                    Summary = table.Column<string>(maxLength: 255, nullable: false),
                    Notes = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateModified = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTicketWorks", x => x.ClientTicketWorkId);
                    table.ForeignKey(
                        name: "FK_ClientTicketWorks_ClientTickets_ClientTicketId",
                        column: x => x.ClientTicketId,
                        principalTable: "ClientTickets",
                        principalColumn: "ClientTicketId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientTicketWorks_CompanyRate_CompanyRateId",
                        column: x => x.CompanyRateId,
                        principalTable: "CompanyRate",
                        principalColumn: "CompanyRateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientTicketWorks_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketWorks_ClientTicketId",
                table: "ClientTicketWorks",
                column: "ClientTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketWorks_CompanyRateId",
                table: "ClientTicketWorks",
                column: "CompanyRateId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketWorks_UserId",
                table: "ClientTicketWorks",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientTicketWorks");
        }
    }
}
