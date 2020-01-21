using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketNote2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_CreatorUserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropIndex(
                name: "IX_ClientTicketNotes_CreatorUserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "RawData",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "ClientTicketNotes");

            migrationBuilder.AlterColumn<string>(
                name: "From",
                table: "ClientTicketNotes",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Body",
                table: "ClientTicketNotes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Headers",
                table: "ClientTicketNotes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HtmlBody",
                table: "ClientTicketNotes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Importance",
                table: "ClientTicketNotes",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MimeVersion",
                table: "ClientTicketNotes",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "ClientTicketNotes",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "References",
                table: "ClientTicketNotes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReplyTo",
                table: "ClientTicketNotes",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sender",
                table: "ClientTicketNotes",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "ClientTicketNotes",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextBody",
                table: "ClientTicketNotes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XPriority",
                table: "ClientTicketNotes",
                maxLength: 255,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Body",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "Headers",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "HtmlBody",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "Importance",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "MimeVersion",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "References",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "ReplyTo",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "Sender",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "TextBody",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "XPriority",
                table: "ClientTicketNotes");

            migrationBuilder.AlterColumn<string>(
                name: "From",
                table: "ClientTicketNotes",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatorUserId",
                table: "ClientTicketNotes",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "ClientTicketNotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RawData",
                table: "ClientTicketNotes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "ClientTicketNotes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNotes_CreatorUserId",
                table: "ClientTicketNotes",
                column: "CreatorUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_CreatorUserId",
                table: "ClientTicketNotes",
                column: "CreatorUserId",
                principalTable: "AspNetUsers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
