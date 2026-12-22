using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public static class RegoleOperazione
    {
        public const string Modificata = "L'operazione è stata modificata nel frattempo: ricaricala e riprova.";

        public static string? BloccoModifica(this Operazione operazione) =>
            operazione.DataCompletamento is null
                ? operazione.Ticket.BloccoLavorazione()
                : "L'operazione è completata: non si può più modificare.";

        public static string? BloccoModifica(this Operazione operazione, byte[]? versione)
        {
            if (operazione.BloccoModifica() is { } blocco)
                return blocco;

            return operazione.RowVersion.SequenceEqual(versione ?? []) ? null : Modificata;
        }

        public static string? Completa(this Operazione operazione, decimal costoManodopera)
        {
            if (operazione.BloccoModifica() is { } blocco)
                return blocco;

            operazione.CostoManodopera = costoManodopera;
            operazione.DataCompletamento = DateTime.UtcNow;

            var impianto = operazione.Ticket.Impianto;

            if (impianto.Stato == StatoImpianto.Bozza)
                impianto.Stato = StatoImpianto.Attivo;

            return null;
        }
    }
}
