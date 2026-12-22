using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Electro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Pagamenti : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pagamenti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    Importo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Metodo = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataRegistrazione = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistratoDaId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagamenti", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagamenti_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pagamenti_Utenti_RegistratoDaId",
                        column: x => x.RegistratoDaId,
                        principalTable: "Utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pagamenti_RegistratoDaId",
                table: "Pagamenti",
                column: "RegistratoDaId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagamenti_TicketId",
                table: "Pagamenti",
                column: "TicketId");

            migrationBuilder.Sql("""
                INSERT INTO [Pagamenti] ([TicketId], [Importo], [Metodo], [Data], [DataRegistrazione])
                SELECT [Id], [ImportoPagato], COALESCE([MetodoPagamento], 99),
                       CAST(COALESCE([DataPagamento], [DataChiusura], [DataCreazione]) AS date), SYSUTCDATETIME()
                FROM [Tickets]
                WHERE [ImportoPagato] > 0;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pagamenti");
        }
    }
}
