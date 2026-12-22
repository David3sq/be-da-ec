using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Electro.Infrastructure.Data
{
    public class DateTimeUtcConverter : ValueConverter<DateTime, DateTime>
    {
        public DateTimeUtcConverter() : base(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
        {
        }
    }
}
