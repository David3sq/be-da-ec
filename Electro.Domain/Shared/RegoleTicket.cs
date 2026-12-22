using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public static class RegoleTicket
    {
        public const string Modificato = "Il ticket è stato modificato nel frattempo: ricaricalo e riprova.";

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

        private static string? BloccoDecisione(this Ticket ticket, byte[]? versione)
        {
            if (ticket.Stato != StatoTicket.Pending)
                return "La richiesta non è più in attesa di approvazione.";

            return ticket.RowVersion.SequenceEqual(versione ?? []) ? null : Modificato;
        }
    }
}
