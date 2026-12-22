namespace Electro.Domain.Shared
{
    public static class TestoExtensions
    {
        public static string? ValoreONull(this string? testo) =>
            string.IsNullOrWhiteSpace(testo) ? null : testo.Trim();

        public static string EmailNormalizzata(this string testo) =>
            testo.Trim().ToLowerInvariant();

        public static string[] Parole(this string? testo) =>
            (testo ?? string.Empty).ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}
