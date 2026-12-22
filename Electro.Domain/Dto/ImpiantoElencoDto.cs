using Electro.Domain.Entities;
using Electro.Domain.Models;
using System.Linq.Expressions;

namespace Electro.Domain.Dto
{
    public class ImpiantoElencoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? IndirizzoInstallazione { get; set; }
        public StatoImpianto Stato { get; set; }
        public int TipoImpiantoId { get; set; }
        public string TipoImpianto { get; set; } = string.Empty;
        public int ProprietarioId { get; set; }
        public string Proprietario { get; set; } = string.Empty;
        public int RichiesteAperte { get; set; }

        public static Expression<Func<Impianto, ImpiantoElencoDto>> Da => i => new ImpiantoElencoDto
        {
            Id = i.Id,
            Nome = i.Nome,
            IndirizzoInstallazione = i.IndirizzoInstallazione,
            Stato = i.Stato,
            TipoImpiantoId = i.TipoImpiantoId,
            TipoImpianto = i.TipoImpianto.Nome,
            ProprietarioId = i.ProprietarioId,
            Proprietario = i.Proprietario.AnagraficaUtente == null
                ? i.Proprietario.Username
                : i.Proprietario.AnagraficaUtente.Nome + " " + i.Proprietario.AnagraficaUtente.Cognome,
            RichiesteAperte = i.Ticket.Count(t => t.Stato == StatoTicket.Pending || t.Stato == StatoTicket.InEvasione)
        };
    }
}
