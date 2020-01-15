using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class clientticketnotes2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNote_ClientTickets_ClientTicketId",
                table: "ClientTicketNote");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNote_PrivacyTypes_PrivacyTypeId",
                table: "ClientTicketNote");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNote_AspNetUsers_UserId",
                table: "ClientTicketNote");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientTicketNote",
                table: "ClientTicketNote");

            migrationBuilder.RenameTable(
                name: "ClientTicketNote",
                newName: "ClientTicketNotes");

            migrationBuilder.RenameIndex(
                name: "IX_ClientTicketNote_UserId",
                table: "ClientTicketNotes",
                newName: "IX_ClientTicketNotes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientTicketNote_PrivacyTypeId",
                table: "ClientTicketNotes",
                newName: "IX_ClientTicketNotes_PrivacyTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientTicketNote_ClientTicketId",
                table: "ClientTicketNotes",
                newName: "IX_ClientTicketNotes_ClientTicketId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientTicketNotes",
                table: "ClientTicketNotes",
                column: "ClientTicketNoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNotes_ClientTickets_ClientTicketId",
                table: "ClientTicketNotes",
                column: "ClientTicketId",
                principalTable: "ClientTickets",
                principalColumn: "ClientTicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNotes_PrivacyTypes_PrivacyTypeId",
                table: "ClientTicketNotes",
                column: "PrivacyTypeId",
                principalTable: "PrivacyTypes",
                principalColumn: "PrivacyTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_UserId",
                table: "ClientTicketNotes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNotes_ClientTickets_ClientTicketId",
                table: "ClientTicketNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNotes_PrivacyTypes_PrivacyTypeId",
                table: "ClientTicketNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_UserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientTicketNotes",
                table: "ClientTicketNotes");

            migrationBuilder.RenameTable(
                name: "ClientTicketNotes",
                newName: "ClientTicketNote");

            migrationBuilder.RenameIndex(
                name: "IX_ClientTicketNotes_UserId",
                table: "ClientTicketNote",
                newName: "IX_ClientTicketNote_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientTicketNotes_PrivacyTypeId",
                table: "ClientTicketNote",
                newName: "IX_ClientTicketNote_PrivacyTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientTicketNotes_ClientTicketId",
                table: "ClientTicketNote",
                newName: "IX_ClientTicketNote_ClientTicketId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientTicketNote",
                table: "ClientTicketNote",
                column: "ClientTicketNoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNote_ClientTickets_ClientTicketId",
                table: "ClientTicketNote",
                column: "ClientTicketId",
                principalTable: "ClientTickets",
                principalColumn: "ClientTicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNote_PrivacyTypes_PrivacyTypeId",
                table: "ClientTicketNote",
                column: "PrivacyTypeId",
                principalTable: "PrivacyTypes",
                principalColumn: "PrivacyTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNote_AspNetUsers_UserId",
                table: "ClientTicketNote",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
