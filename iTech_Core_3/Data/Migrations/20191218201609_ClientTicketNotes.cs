using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketNotes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientTicketNote",
                columns: table => new
                {
                    ClientTicketNoteId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientTicketId = table.Column<int>(nullable: false),
                    UserId = table.Column<string>(maxLength: 450, nullable: true),
                    PrivacyTypeId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    From = table.Column<string>(maxLength: 400, nullable: true),
                    To = table.Column<string>(maxLength: 4000, nullable: true),
                    Cc = table.Column<string>(maxLength: 4000, nullable: true),
                    Summary = table.Column<string>(maxLength: 1000, nullable: false),
                    Note = table.Column<string>(nullable: false),
                    RawData = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateModified = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTicketNote", x => x.ClientTicketNoteId);
                    table.ForeignKey(
                        name: "FK_ClientTicketNote_ClientTickets_ClientTicketId",
                        column: x => x.ClientTicketId,
                        principalTable: "ClientTickets",
                        principalColumn: "ClientTicketId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientTicketNote_PrivacyTypes_PrivacyTypeId",
                        column: x => x.PrivacyTypeId,
                        principalTable: "PrivacyTypes",
                        principalColumn: "PrivacyTypeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientTicketNote_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNote_ClientTicketId",
                table: "ClientTicketNote",
                column: "ClientTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNote_PrivacyTypeId",
                table: "ClientTicketNote",
                column: "PrivacyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNote_UserId",
                table: "ClientTicketNote",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientTicketNote");
        }
    }
}
