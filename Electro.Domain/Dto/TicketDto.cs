using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;

namespace Electro.Domain.Dto
{
    public class TicketDto
    {
        public int Id { get; set; }
        public string Codice { get; set; } = string.Empty;
        public StatoTicket Stato { get; set; }
        public int TipologiaId { get; set; }
        public string Tipologia { get; set; } = string.Empty;
        public int ImpiantoId { get; set; }
        public string Impianto { get; set; } = string.Empty;
        public string TipoImpianto { get; set; } = string.Empty;
        public StatoImpianto StatoImpianto { get; set; }
        public string? IndirizzoInstallazione { get; set; }
        public int ProprietarioId { get; set; }
        public string Proprietario { get; set; } = string.Empty;
        public int ApertoDaId { get; set; }
        public string ApertoDa { get; set; } = string.Empty;
        public DateTime DataCreazione { get; set; }
        public DateTime? DataChiusura { get; set; }
        public decimal? ImportoTotale { get; set; }
        public DateTime? DataConfermaImporto { get; set; }
        public PagamentoTicketDto? Pagamento { get; set; }
        public string? Note { get; set; }
        public string? MotivoRifiuto { get; set; }
        public List<OperatoreDto> Operatori { get; set; } = [];
        public List<OperazioneDto> Operazioni { get; set; } = [];
        public List<PagamentoDto> Pagamenti { get; set; } = [];
        public CostiTicketDto? Costi { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public static TicketDto Da(Ticket ticket, VistaTicket vista) => new()
        {
            Id = ticket.Id,
            Codice = ticket.Codice,
            Stato = ticket.Stato,
            TipologiaId = ticket.TicketAnagraficaId,
            Tipologia = ticket.TicketAnagrafica.Nome,
            ImpiantoId = ticket.ImpiantoId,
            Impianto = ticket.Impianto.Nome,
            TipoImpianto = ticket.Impianto.TipoImpianto.Nome,
            StatoImpianto = ticket.Impianto.Stato,
            IndirizzoInstallazione = ticket.Impianto.IndirizzoInstallazione,
            ProprietarioId = ticket.Impianto.ProprietarioId,
            Proprietario = ticket.Impianto.Proprietario.NomeVisibile(),
            ApertoDaId = ticket.UtenteCreatoreId,
            ApertoDa = ticket.UtenteCreatore.NomeVisibile(),
            DataCreazione = ticket.DataCreazione,
            DataChiusura = ticket.DataChiusura,
            ImportoTotale = ticket.PrezziVisibili(vista) ? ticket.ImportoTotale : null,
            DataConfermaImporto = ticket.DataConfermaImporto,
            Pagamento = vista.Pagamenti ? PagamentoTicketDto.Da(ticket) : null,
            Note = ticket.Note,
            MotivoRifiuto = ticket.MotivoRifiuto,
            Operatori = OperatoreDto.Da(ticket),
            Operazioni = ticket.Operazioni
                .InOrdineDiData()
                .Select(o => OperazioneDto.Da(o, vista.NoteOperazioni, ticket.PrezziVisibili(vista)))
                .ToList(),
            Pagamenti = vista.Pagamenti ? PagamentoDto.Da(ticket, vista.AutorePagamenti) : [],
            Costi = ticket.PrezziVisibili(vista) ? CostiTicketDto.Da(ticket) : null,
            RowVersion = ticket.RowVersion
        };
    }
}
