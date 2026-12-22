using Electro.Domain.Entities;
using System.Linq.Expressions;

namespace Electro.Domain.Shared
{
    public class LegamiUtente
    {
        public int Id { get; set; }
        public int Impianti { get; set; }
        public int Ticket { get; set; }
        public int Interventi { get; set; }
        public int Pagamenti { get; set; }

        public static Expression<Func<Utente, LegamiUtente>> Da => u => new LegamiUtente
        {
            Id = u.Id,
            Impianti = u.Impianti.Count,
            Ticket = u.TicketCreati.Count,
            Interventi = u.TicketAssegnati.Count,
            Pagamenti = u.PagamentiRegistrati.Count
        };

        public string? BloccoEliminazione(int chiamanteId)
        {
            if (Id == chiamanteId)
                return "Non puoi cancellare il tuo account.";

            var legami = new List<string>();

            if (Impianti > 0)
                legami.Add(Impianti == 1 ? "1 impianto" : $"{Impianti} impianti");

            if (Ticket > 0)
                legami.Add($"{Ticket} ticket");

            if (Interventi > 0)
                legami.Add(Interventi == 1 ? "1 intervento assegnato" : $"{Interventi} interventi assegnati");

            if (Pagamenti > 0)
                legami.Add(Pagamenti == 1 ? "1 pagamento registrato" : $"{Pagamenti} pagamenti registrati");

            return legami.Count == 0
                ? null
                : $"L'account non si può cancellare perché ha {string.Join(", ", legami)}. Per togliergli l'accesso, disabilitalo.";
        }
    }
}
