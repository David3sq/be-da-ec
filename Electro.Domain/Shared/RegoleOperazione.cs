using Electro.Domain.Entities;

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
    }
}
