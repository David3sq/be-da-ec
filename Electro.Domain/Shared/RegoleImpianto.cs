using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public static class RegoleImpianto
    {
        public const string Modificato = "L'impianto è stato modificato nel frattempo: ricaricalo e riprova.";

        public static string? Dismetti(this Impianto impianto, byte[]? versione)
        {
            if (impianto.Stato == StatoImpianto.Dismesso)
                return "L'impianto è già dismesso.";

            if (!impianto.RowVersion.SequenceEqual(versione ?? []))
                return Modificato;

            if (impianto.Ticket.Any(t => t.Stato is StatoTicket.Pending or StatoTicket.InEvasione))
                return "Ci sono richieste ancora aperte: chiudile o annullale prima di dismettere l'impianto.";

            impianto.Stato = StatoImpianto.Dismesso;

            return null;
        }
    }
}
