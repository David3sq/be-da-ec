using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class FiltroTicketDto
    {
        public const string PagamentiRiservati = "I pagamenti non sono visibili ai tecnici";

        public StatoTicket? Stato { get; set; }
        public SituazioneTicket? Situazione { get; set; }
        public int? ImpiantoId { get; set; }
        public int? ProprietarioId { get; set; }
        public int? TecnicoId { get; set; }
        public DateOnly? Da { get; set; }
        public DateOnly? A { get; set; }

        [MaxLength(100, ErrorMessage = "La ricerca può avere al massimo {1} caratteri.")]
        public string? Cerca { get; set; }

        [Range(1, 100000, ErrorMessage = "La pagina deve essere compresa tra {1} e {2}.")]
        public int? Pagina { get; set; }

        public bool ChiedePagamenti() =>
            Situazione is SituazioneTicket.DaPagare or SituazioneTicket.Pagato;

        public IQueryable<Ticket> Applica(IQueryable<Ticket> ticket)
        {
            if (Stato is { } stato)
                ticket = ticket.Where(t => t.Stato == stato);

            ticket = Situazione switch
            {
                SituazioneTicket.DaAssegnare => ticket.Where(t => t.Stato == StatoTicket.InEvasione && !t.Operatori.Any()),
                SituazioneTicket.DaConfermare => ticket.Where(t => t.Stato == StatoTicket.Completo && t.DataConfermaImporto == null),
                SituazioneTicket.DaPagare => ticket.Where(t => t.DataConfermaImporto != null
                    && (t.StatoPagamento == StatoPagamento.NonPagato || t.StatoPagamento == StatoPagamento.PagatoParziale)),
                SituazioneTicket.Pagato => ticket.Where(t => t.DataConfermaImporto != null && t.StatoPagamento == StatoPagamento.Pagato),
                _ => ticket
            };

            if (ImpiantoId is { } impiantoId)
                ticket = ticket.Where(t => t.ImpiantoId == impiantoId);

            if (ProprietarioId is { } proprietarioId)
                ticket = ticket.Where(t => t.Impianto.ProprietarioId == proprietarioId);

            if (TecnicoId is { } tecnicoId)
                ticket = ticket.Where(t => t.Operatori.Any(o => o.UtenteId == tecnicoId));

            if (Da is { } da)
            {
                var inizio = TimeZoneInfo.ConvertTimeToUtc(da.ToDateTime(TimeOnly.MinValue), OraItaliana.Fuso);
                ticket = ticket.Where(t => t.DataCreazione >= inizio);
            }

            if (A is { } a)
            {
                var fine = TimeZoneInfo.ConvertTimeToUtc(a.ToDateTime(TimeOnly.MaxValue), OraItaliana.Fuso);
                ticket = ticket.Where(t => t.DataCreazione <= fine);
            }

            foreach (var parola in Cerca.Parole())
            {
                ticket = ticket.Where(t =>
                    t.Codice.ToLower().Contains(parola)
                    || t.TicketAnagrafica.Nome.ToLower().Contains(parola)
                    || t.Impianto.Nome.ToLower().Contains(parola)
                    || (t.Note != null && t.Note.ToLower().Contains(parola))
                    || (t.Impianto.Proprietario.AnagraficaUtente == null
                        ? t.Impianto.Proprietario.Email.ToLower().Contains(parola)
                        : t.Impianto.Proprietario.AnagraficaUtente.Nome.ToLower().Contains(parola)
                            || t.Impianto.Proprietario.AnagraficaUtente.Cognome.ToLower().Contains(parola)));
            }

            return ticket
                .OrderByDescending(t => t.DataCreazione)
                .ThenByDescending(t => t.Id);
        }
    }
}
