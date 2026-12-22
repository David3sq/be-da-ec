using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using System.Linq.Expressions;

namespace Electro.Domain.Dto
{
    public class ImpiantoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descrizione { get; set; }
        public string? IndirizzoInstallazione { get; set; }
        public DateOnly DataInstallazione { get; set; }
        public StatoImpianto Stato { get; set; }
        public int TipoImpiantoId { get; set; }
        public string TipoImpianto { get; set; } = string.Empty;
        public int ProprietarioId { get; set; }
        public string Proprietario { get; set; } = string.Empty;
        public List<TicketElencoDto> Storico { get; set; } = [];
        public byte[] RowVersion { get; set; } = [];

        public static Expression<Func<Impianto, ImpiantoDto>> Da(VistaTicket vista) => i => new ImpiantoDto
        {
            Id = i.Id,
            Nome = i.Nome,
            Descrizione = i.Descrizione,
            IndirizzoInstallazione = i.IndirizzoInstallazione,
            DataInstallazione = DateOnly.FromDateTime(i.DataInstallazione),
            Stato = i.Stato,
            TipoImpiantoId = i.TipoImpiantoId,
            TipoImpianto = i.TipoImpianto.Nome,
            ProprietarioId = i.ProprietarioId,
            Proprietario = i.Proprietario.AnagraficaUtente == null
                ? i.Proprietario.Email
                : i.Proprietario.AnagraficaUtente.Nome + " " + i.Proprietario.AnagraficaUtente.Cognome,
            Storico = i.Ticket.AsQueryable()
                .OrderByDescending(t => t.DataCreazione)
                .ThenByDescending(t => t.Id)
                .Select(TicketElencoDto.Da(vista))
                .ToList(),
            RowVersion = i.RowVersion
        };
    }
}
