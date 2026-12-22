namespace Electro.Domain.Shared
{
    public static class TestoExtensions
    {
        public static string? ValoreONull(this string? testo) =>
            string.IsNullOrWhiteSpace(testo) ? null : testo.Trim();

        public static string EmailNormalizzata(this string testo) =>
            testo.Trim().ToLowerInvariant();
    }
}
