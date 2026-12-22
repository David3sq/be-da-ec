using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public static class RegoleUtente
    {
        public const string FormatoEmail = @"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$";

        public const string GiaRegistrato = "Utente già registrato";
        public const string EmailInUso = "Questa email è già usata da un altro account.";
        public const string Modificato = "L'utente è stato modificato nel frattempo: ricaricalo e riprova.";
        public const string SoloOwner = "Solo un Owner può gestire gli account";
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

        public static string? ImpostaAbilitazione(this Utente utente, bool abilitato, int chiamanteId)
        {
            if (utente.Id == chiamanteId && !abilitato)
                return "Non puoi disabilitare il tuo account.";

            utente.IsEnabled = abilitato;

            return null;
        }
    }
}
