using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public static class UtenteExtensions
    {
        public static string NomeVisibile(this Utente utente) =>
            utente.AnagraficaUtente is { } anagrafica
                ? $"{anagrafica.Nome} {anagrafica.Cognome}"
                : utente.Username;

        public static bool ETecnicoAbilitato(this Utente utente) =>
            utente.Role == Ruolo.Tech && utente.IsEnabled;
    }
}
