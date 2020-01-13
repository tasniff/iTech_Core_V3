using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientRate2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientRate",
                columns: table => new
                {
                    ClientRateId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(nullable: false),
                    CompanyRateId = table.Column<int>(nullable: false),
                    Disabled = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 250, nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateModified = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientRate", x => x.ClientRateId);
                    table.ForeignKey(
                        name: "FK_ClientRate_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "ClientId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientRate_CompanyRate_CompanyRateId",
                        column: x => x.CompanyRateId,
                        principalTable: "CompanyRate",
                        principalColumn: "CompanyRateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientRate_ClientId",
                table: "ClientRate",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRate_CompanyRateId",
                table: "ClientRate",
                column: "CompanyRateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientRate");
        }
    }
}
