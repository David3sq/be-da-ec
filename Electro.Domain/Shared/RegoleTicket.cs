using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public static class RegoleTicket
    {
        private const decimal MinimoOnline = 0.50m;

        public const string Modificato = "Il ticket è stato modificato nel frattempo: ricaricalo e riprova.";
        public const string PrezzoDaConfermare = "Il prezzo sarà visibile dopo la conferma dell'ufficio.";

        public static string? Approva(this Ticket ticket, byte[]? versione)
        {
            if (ticket.BloccoDecisione(versione) is { } blocco)
                return blocco;

            ticket.Stato = StatoTicket.InEvasione;

            return null;
        }

        public static string? Rifiuta(this Ticket ticket, string motivo, byte[]? versione)
        {
            if (ticket.BloccoDecisione(versione) is { } blocco)
                return blocco;

            ticket.Stato = StatoTicket.Annullato;
            ticket.MotivoRifiuto = motivo.Trim();
            ticket.DataChiusura = DateTime.UtcNow;

            return null;
        }

        public static string? BloccoLavorazione(this Ticket ticket) =>
            ticket.Stato == StatoTicket.InEvasione ? null : "Il ticket non è in lavorazione: non si può modificare.";

        public static string? Assegna(this Ticket ticket, TicketOperatore operatore)
        {
            if (ticket.BloccoLavorazione() is { } blocco)
                return blocco;

            if (ticket.Operatori.Any(o => o.UtenteId == operatore.UtenteId))
                return "Il tecnico è già assegnato a questo ticket.";

            ticket.Operatori.Add(operatore);

            return null;
        }

        public static string? Rimuovi(this Ticket ticket, TicketOperatore operatore)
        {
            if (ticket.BloccoLavorazione() is { } blocco)
                return blocco;

            ticket.Operatori.Remove(operatore);

            return null;
        }

        public static string? ImpostaResponsabile(this Ticket ticket, TicketOperatore responsabile)
        {
            if (ticket.BloccoLavorazione() is { } blocco)
                return blocco;

            foreach (var operatore in ticket.Operatori)
                operatore.IsResponsabilePrincipale = operatore == responsabile;

            return null;
        }

        public static bool EResponsabile(this Ticket ticket, int utenteId) =>
            ticket.Operatori.Any(o => o.UtenteId == utenteId && o.IsResponsabilePrincipale);

        public static string? Chiudi(this Ticket ticket, byte[]? versione)
        {
            if (ticket.Stato != StatoTicket.InEvasione)
                return "Il ticket non è in lavorazione: non si può chiudere.";

            if (!ticket.RowVersion.SequenceEqual(versione ?? []))
                return Modificato;

            if (ticket.Operazioni.Count == 0)
                return "Registra almeno un'operazione prima di chiudere il ticket.";

            if (ticket.Operazioni.Any(o => o.DataCompletamento is null))
                return "Ci sono operazioni ancora da completare.";

            ticket.Stato = StatoTicket.Completo;
            ticket.DataChiusura = DateTime.UtcNow;
            ticket.ImportoTotale = CostiTicketDto.Da(ticket).TotaleIntervento;

            return null;
        }

        public static string? ConfermaImporto(this Ticket ticket, decimal? importo, string? nota, byte[]? versione)
        {
            if (ticket.Stato != StatoTicket.Completo)
                return "Il ticket non è chiuso: l'importo si conferma dopo la chiusura.";

            if (!ticket.RowVersion.SequenceEqual(versione ?? []))
                return Modificato;

            if (ticket.ImportoPagato > 0)
                return "Su questo ticket c'è già un pagamento: l'importo non si può più cambiare.";

            ticket.ImportoTotale = importo ?? ticket.ImportoTotale;
            ticket.NotaImporto = nota.ValoreONull();
            ticket.DataConfermaImporto = DateTime.UtcNow;
            ticket.StatoPagamento = ticket.Residuo() == 0 ? StatoPagamento.Pagato : StatoPagamento.NonPagato;

            return null;
        }

        public static bool PrezziVisibili(this Ticket ticket, VistaTicket vista) =>
            vista.PrezziDaConfermare || ticket.DataConfermaImporto is not null;

        public static string? Annulla(this Ticket ticket, bool daUfficio, byte[]? versione)
        {
            if (ticket.Stato is StatoTicket.Completo or StatoTicket.Annullato)
                return "Il ticket è già chiuso: non si può annullare.";

            if (ticket.Stato == StatoTicket.InEvasione && !daUfficio)
                return "La richiesta è già stata approvata: per annullarla contatta l'ufficio.";

            if (!ticket.RowVersion.SequenceEqual(versione ?? []))
                return Modificato;

            ticket.Stato = StatoTicket.Annullato;
            ticket.DataChiusura = DateTime.UtcNow;

            return null;
        }

        public static decimal Residuo(this Ticket ticket) =>
            PagamentoTicketDto.Da(ticket)?.Residuo ?? 0;

        public static string? BloccoPagamento(this Ticket ticket, byte[]? versione)
        {
            if (ticket.Stato != StatoTicket.Completo)
                return "Il ticket non è chiuso: i pagamenti si registrano dopo la chiusura.";

            if (!ticket.RowVersion.SequenceEqual(versione ?? []))
                return Modificato;

            if (ticket.DataConfermaImporto is null)
                return "L'importo non è ancora confermato: confermalo prima di registrare un pagamento.";

            return ticket.Residuo() == 0 ? "Su questo ticket non resta nulla da incassare." : null;
        }

        public static string? BloccoSaldo(this Ticket ticket)
        {
            if (ticket.Stato != StatoTicket.Completo)
                return "Il ticket non è ancora chiuso: si paga a lavoro finito.";

            if (ticket.DataConfermaImporto is null)
                return "L'ufficio non ha ancora confermato l'importo: si paga dopo la conferma.";

            return ticket.Residuo() == 0 ? "Su questo ticket non resta nulla da pagare." : null;
        }

        public static string? BloccoPagamentoOnline(this Ticket ticket) =>
            ticket.BloccoSaldo()
            ?? (ticket.Residuo() < MinimoOnline ? "Il residuo è troppo basso per il pagamento online: saldalo in ufficio." : null);

        public static void RegistraPagamento(this Ticket ticket, Pagamento pagamento)
        {
            ticket.Pagamenti.Add(pagamento);
            ticket.ImportoPagato = (ticket.ImportoPagato ?? 0) + pagamento.Importo;
            ticket.MetodoPagamento = pagamento.Metodo;
            ticket.DataPagamento = pagamento.Data;
            ticket.StatoPagamento = ticket.Residuo() == 0 ? StatoPagamento.Pagato : StatoPagamento.PagatoParziale;
        }

        private static string? BloccoDecisione(this Ticket ticket, byte[]? versione)
        {
            if (ticket.Stato != StatoTicket.Pending)
                return "La richiesta non è più in attesa di approvazione.";

            return ticket.RowVersion.SequenceEqual(versione ?? []) ? null : Modificato;
        }
    }
}
