using Electro.Domain.Entities;
using Electro.Domain.Models;
using System.Linq.Expressions;

namespace Electro.Domain.Dto
{
    public class TicketElencoDto
    {
        public int Id { get; set; }
        public string Codice { get; set; } = string.Empty;
        public string Tipologia { get; set; } = string.Empty;
        public int ImpiantoId { get; set; }
        public string Impianto { get; set; } = string.Empty;
        public StatoTicket Stato { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime? DataChiusura { get; set; }
        public decimal? ImportoTotale { get; set; }

        public static Expression<Func<Ticket, TicketElencoDto>> Da => t => new TicketElencoDto
        {
            Id = t.Id,
            Codice = t.Codice,
            Tipologia = t.TicketAnagrafica.Nome,
            ImpiantoId = t.ImpiantoId,
            Impianto = t.Impianto.Nome,
            Stato = t.Stato,
            DataCreazione = t.DataCreazione,
            DataChiusura = t.DataChiusura,
            ImportoTotale = t.ImportoTotale
        };
    }
}
