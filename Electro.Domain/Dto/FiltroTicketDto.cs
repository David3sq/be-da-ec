using Electro.Domain.Entities;
using Electro.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class FiltroTicketDto
    {
        private static readonly TimeZoneInfo FusoItaliano = TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome");

        public StatoTicket? Stato { get; set; }
        public int? ImpiantoId { get; set; }
        public DateOnly? Da { get; set; }
        public DateOnly? A { get; set; }

        [Range(1, 100000, ErrorMessage = "La pagina deve essere compresa tra {1} e {2}.")]
        public int? Pagina { get; set; }

        public IQueryable<Ticket> Applica(IQueryable<Ticket> ticket)
        {
            if (Stato is { } stato)
                ticket = ticket.Where(t => t.Stato == stato);

            if (ImpiantoId is { } impiantoId)
                ticket = ticket.Where(t => t.ImpiantoId == impiantoId);

            if (Da is { } da)
            {
                var inizio = TimeZoneInfo.ConvertTimeToUtc(da.ToDateTime(TimeOnly.MinValue), FusoItaliano);
                ticket = ticket.Where(t => t.DataCreazione >= inizio);
            }

            if (A is { } a)
            {
                var fine = TimeZoneInfo.ConvertTimeToUtc(a.ToDateTime(TimeOnly.MaxValue), FusoItaliano);
                ticket = ticket.Where(t => t.DataCreazione <= fine);
            }

            return ticket
                .OrderByDescending(t => t.DataCreazione)
                .ThenByDescending(t => t.Id);
        }
    }
}
