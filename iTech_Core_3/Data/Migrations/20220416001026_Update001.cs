using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace iTech.Data.Migrations
{
    public partial class Update001 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ClientTicketWorks_ClientTickets_ClientTicketId",
            //    table: "ClientTicketWorks");

            //migrationBuilder.AlterColumn<string>(
            //    name: "Summary",
            //    table: "ClientTicketWorks",
            //    type: "nvarchar(255)",
            //    maxLength: 255,
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(255)",
            //    oldMaxLength: 255);

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsDefault",
            //    table: "ClientTicketStatuses",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AlterColumn<int>(
            //    name: "ClientRateId",
            //    table: "ClientInvoiceTotals",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .Annotation("Relational:ColumnOrder", 1);

            //migrationBuilder.AlterColumn<int>(
            //    name: "ClientInvoiceId",
            //    table: "ClientInvoiceTotals",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .Annotation("Relational:ColumnOrder", 0);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ClientTicketWorks_ClientTickets_ClientTicketId",
            //    table: "ClientTicketWorks",
            //    column: "ClientTicketId",
            //    principalTable: "ClientTickets",
            //    principalColumn: "ClientTicketId",
            //    onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ClientTicketWorks_ClientTickets_ClientTicketId",
            //    table: "ClientTicketWorks");

            //migrationBuilder.DropColumn(
            //    name: "IsDefault",
            //    table: "ClientTicketStatuses");

            //migrationBuilder.AlterColumn<string>(
            //    name: "Summary",
            //    table: "ClientTicketWorks",
            //    type: "nvarchar(255)",
            //    maxLength: 255,
            //    nullable: false,
            //    defaultValue: "",
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(255)",
            //    oldMaxLength: 255,
            //    oldNullable: true);

            //migrationBuilder.AlterColumn<int>(
            //    name: "ClientRateId",
            //    table: "ClientInvoiceTotals",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .OldAnnotation("Relational:ColumnOrder", 1);

            //migrationBuilder.AlterColumn<int>(
            //    name: "ClientInvoiceId",
            //    table: "ClientInvoiceTotals",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .OldAnnotation("Relational:ColumnOrder", 0);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ClientTicketWorks_ClientTickets_ClientTicketId",
            //    table: "ClientTicketWorks",
            //    column: "ClientTicketId",
            //    principalTable: "ClientTickets",
            //    principalColumn: "ClientTicketId",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
