using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;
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
        public int ProprietarioId { get; set; }
        public string Proprietario { get; set; } = string.Empty;
        public StatoTicket Stato { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime? DataChiusura { get; set; }
        public decimal? ImportoTotale { get; set; }
        public DateTime? DataConfermaImporto { get; set; }
        public PagamentoTicketDto? Pagamento { get; set; }
        public string? Note { get; set; }
        public string? MotivoRifiuto { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public static Expression<Func<Ticket, TicketElencoDto>> Da(VistaTicket vista) => t => new TicketElencoDto
        {
            Id = t.Id,
            Codice = t.Codice,
            Tipologia = t.TicketAnagrafica.Nome,
            ImpiantoId = t.ImpiantoId,
            Impianto = t.Impianto.Nome,
            ProprietarioId = t.Impianto.ProprietarioId,
            Proprietario = t.Impianto.Proprietario.AnagraficaUtente == null
                ? t.Impianto.Proprietario.Email
                : t.Impianto.Proprietario.AnagraficaUtente.Nome + " " + t.Impianto.Proprietario.AnagraficaUtente.Cognome,
            Stato = t.Stato,
            DataCreazione = t.DataCreazione,
            DataChiusura = t.DataChiusura,
            ImportoTotale = vista.PrezziDaConfermare || t.DataConfermaImporto != null ? t.ImportoTotale : null,
            DataConfermaImporto = t.DataConfermaImporto,
            Pagamento = vista.Pagamenti && t.DataConfermaImporto != null && t.ImportoTotale != null
                ? new PagamentoTicketDto
                {
                    Totale = t.ImportoTotale.Value,
                    Pagato = t.ImportoPagato ?? 0,
                    Stato = t.StatoPagamento
                }
                : null,
            Note = t.Note,
            MotivoRifiuto = t.MotivoRifiuto,
            RowVersion = t.RowVersion
        };
    }
}
