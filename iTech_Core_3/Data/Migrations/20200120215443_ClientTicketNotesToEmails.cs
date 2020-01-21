using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketNotesToEmails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientTicketNotes");

            migrationBuilder.CreateTable(
                name: "ClientTicketEmails",
                columns: table => new
                {
                    ClientTicketNoteId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientTicketId = table.Column<int>(nullable: false),
                    PrivacyTypeId = table.Column<int>(nullable: false),
                    MessageId = table.Column<string>(maxLength: 1000, nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    Sender = table.Column<string>(maxLength: 1000, nullable: true),
                    From = table.Column<string>(maxLength: 1000, nullable: true),
                    To = table.Column<string>(maxLength: 4000, nullable: true),
                    Cc = table.Column<string>(maxLength: 4000, nullable: true),
                    ReplyTo = table.Column<string>(maxLength: 4000, nullable: true),
                    MimeVersion = table.Column<string>(maxLength: 255, nullable: true),
                    Subject = table.Column<string>(maxLength: 1000, nullable: true),
                    Body = table.Column<string>(nullable: true),
                    HtmlBody = table.Column<string>(nullable: true),
                    TextBody = table.Column<string>(nullable: true),
                    Headers = table.Column<string>(nullable: true),
                    References = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateModified = table.Column<DateTime>(nullable: false),
                    XPriority = table.Column<string>(maxLength: 255, nullable: true),
                    Priority = table.Column<string>(maxLength: 255, nullable: true),
                    Importance = table.Column<string>(maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTicketEmails", x => x.ClientTicketNoteId);
                    table.ForeignKey(
                        name: "FK_ClientTicketEmails_ClientTickets_ClientTicketId",
                        column: x => x.ClientTicketId,
                        principalTable: "ClientTickets",
                        principalColumn: "ClientTicketId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientTicketEmails_PrivacyTypes_PrivacyTypeId",
                        column: x => x.PrivacyTypeId,
                        principalTable: "PrivacyTypes",
                        principalColumn: "PrivacyTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketEmails_ClientTicketId",
                table: "ClientTicketEmails",
                column: "ClientTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketEmails_PrivacyTypeId",
                table: "ClientTicketEmails",
                column: "PrivacyTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientTicketEmails");

            migrationBuilder.CreateTable(
                name: "ClientTicketNotes",
                columns: table => new
                {
                    ClientTicketNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cc = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ClientTicketId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false),
                    From = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Headers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HtmlBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Importance = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MessageId = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MimeVersion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PrivacyTypeId = table.Column<int>(type: "int", nullable: false),
                    References = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReplyTo = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Sender = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TextBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    To = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    XPriority = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTicketNotes", x => x.ClientTicketNoteId);
                    table.ForeignKey(
                        name: "FK_ClientTicketNotes_ClientTickets_ClientTicketId",
                        column: x => x.ClientTicketId,
                        principalTable: "ClientTickets",
                        principalColumn: "ClientTicketId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientTicketNotes_PrivacyTypes_PrivacyTypeId",
                        column: x => x.PrivacyTypeId,
                        principalTable: "PrivacyTypes",
                        principalColumn: "PrivacyTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNotes_ClientTicketId",
                table: "ClientTicketNotes",
                column: "ClientTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNotes_PrivacyTypeId",
                table: "ClientTicketNotes",
                column: "PrivacyTypeId");
        }
    }
}
