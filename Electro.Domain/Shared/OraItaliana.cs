namespace Electro.Domain.Shared
{
    public static class OraItaliana
    {
        public static readonly TimeZoneInfo Fuso = TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome");

        public static DateOnly Oggi() =>
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Fuso));
    }
}
