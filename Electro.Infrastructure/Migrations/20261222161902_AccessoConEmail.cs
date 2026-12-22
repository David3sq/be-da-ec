using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Electro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AccessoConEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Utenti_Username",
                table: "Utenti");

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Utenti",
                newName: "Email");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Utenti",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.Sql("""
                UPDATE u
                SET u.[Email] = LOWER(LTRIM(RTRIM(a.[Email])))
                FROM [Utenti] AS u
                INNER JOIN [AnagraficheUtenti] AS a ON a.[UtenteId] = u.[Id]
                WHERE a.[Email] LIKE '%_@_%._%'
                  AND NOT EXISTS (
                      SELECT 1 FROM [AnagraficheUtenti] AS altra
                      WHERE altra.[UtenteId] <> u.[Id] AND LTRIM(RTRIM(altra.[Email])) = LTRIM(RTRIM(a.[Email])))
                  AND NOT EXISTS (
                      SELECT 1 FROM [Utenti] AS altro
                      WHERE altro.[Id] <> u.[Id] AND altro.[Email] = LTRIM(RTRIM(a.[Email])));
                """);

            migrationBuilder.DropColumn(
                name: "Email",
                table: "AnagraficheUtenti");

            migrationBuilder.CreateIndex(
                name: "IX_Utenti_Email",
                table: "Utenti",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Utenti_Email",
                table: "Utenti");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "AnagraficheUtenti",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE a
                SET a.[Email] = u.[Email]
                FROM [AnagraficheUtenti] AS a
                INNER JOIN [Utenti] AS u ON u.[Id] = a.[UtenteId];
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Utenti",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Utenti",
                newName: "Username");

            migrationBuilder.CreateIndex(
                name: "IX_Utenti_Username",
                table: "Utenti",
                column: "Username",
                unique: true);
        }
    }
}
