using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Electro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PagamentoOnline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Riferimento",
                table: "Pagamenti",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagamenti_Riferimento",
                table: "Pagamenti",
                column: "Riferimento",
                unique: true,
                filter: "[Riferimento] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pagamenti_Riferimento",
                table: "Pagamenti");

            migrationBuilder.DropColumn(
                name: "Riferimento",
                table: "Pagamenti");
        }
    }
}
