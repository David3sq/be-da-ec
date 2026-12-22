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

        private static string? BloccoDecisione(this Ticket ticket, byte[]? versione)
        {
            if (ticket.Stato != StatoTicket.Pending)
                return "La richiesta non è più in attesa di approvazione.";

            return ticket.RowVersion.SequenceEqual(versione ?? []) ? null : Modificato;
        }
    }
}
