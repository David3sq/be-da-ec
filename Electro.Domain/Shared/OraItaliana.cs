namespace Electro.Domain.Shared
{
    public static class OraItaliana
    {
        public static readonly TimeZoneInfo Fuso = TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome");

        public static DateOnly Giorno(DateTimeOffset istante) =>
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(istante, Fuso).DateTime);

        public static DateOnly Oggi() => Giorno(DateTimeOffset.UtcNow);
    }
}
