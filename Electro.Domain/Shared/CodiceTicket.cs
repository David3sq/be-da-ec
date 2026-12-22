using Electro.Domain.Entities;

namespace Electro.Domain.Shared
{
    public static class CodiceTicket
    {
        private const string Prefisso = "TCK-";
        private const int InizioProgressivo = 9;

        public static IQueryable<string> Progressivi(this IQueryable<Ticket> ticket) =>
            ticket
                .Where(t => t.Codice.StartsWith(Prefisso))
                .Select(t => t.Codice.Substring(InizioProgressivo))
                .OrderByDescending(p => p.Length)
                .ThenByDescending(p => p);

        public static string Successivo(DateTime dataCreazione, string? ultimoProgressivo)
        {
            var anno = TimeZoneInfo.ConvertTimeFromUtc(dataCreazione, OraItaliana.Fuso).Year;
            _ = int.TryParse(ultimoProgressivo, out var ultimo);

            return $"{Prefisso}{anno}-{ultimo + 1:D4}";
        }
    }
}
