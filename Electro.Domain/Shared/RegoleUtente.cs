using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public static class RegoleUtente
    {
        public const string Modificato = "L'utente è stato modificato nel frattempo: ricaricalo e riprova.";
        public const string InUso = "L'account è collegato ad altri dati e non si può cancellare. Per togliergli l'accesso, disabilitalo.";

        public static bool EOwnerAbilitato(this Utente utente) =>
            utente.Role == Ruolo.Owner && utente.IsEnabled;

        public static string? CambiaRuolo(this Utente utente, string ruolo, int chiamanteId)
        {
            if (utente.Id == chiamanteId && ruolo != Ruolo.Owner)
                return "Non puoi toglierti da solo il ruolo di Owner.";

            utente.Role = ruolo;

            return null;
        }
    }
}
