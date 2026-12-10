using Electro.Domain.Models;
using System.Security.Claims;

namespace Electro.Infrastructure.Security
{
    // Risponde alla domanda "chi sta chiamando questa API?" leggendo il token.
    // Il "this" permette di scrivere, in qualsiasi controller, User.EStaff() invece di ChiChiama.EStaff(User).
    // Le regole stanno solo qui: se cambia chi fa parte dello staff, si modifica EStaff() e basta.
    public static class ChiChiama
    {
        // Nome del claim che dice se l'utente è abilitato: usato da JwtTokenGenerator e dalla policy "UserEnabled".
        public const string ClaimAbilitato = "IsEnabled";

        // Id dell'utente (tabella Utente) scritto nel token al login.
        public static int IdUtente(this ClaimsPrincipal user)
        {
            if (int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            {
                return id;
            }

            throw new InvalidOperationException(
                "Il token non contiene l'Id utente: usare IdUtente() solo in API protette da [Authorize].");
        }

        // Ruolo scritto nel token: uno dei valori di Ruolo (Owner, Admin, Technician, User).
        public static string? RuoloUtente(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.Role);

        // Utente abilitato (stesso controllo della policy "UserEnabled").
        public static bool EAbilitato(this ClaimsPrincipal user) =>
            user.HasClaim(ClaimAbilitato, bool.TrueString);

        // Staff = l'ufficio: Owner o Admin.
        public static bool EStaff(this ClaimsPrincipal user) =>
            user.IsInRole(Ruolo.Owner) || user.IsInRole(Ruolo.Admin);

        public static bool ETecnico(this ClaimsPrincipal user) =>
            user.IsInRole(Ruolo.Tech);

        public static bool ECliente(this ClaimsPrincipal user) =>
            user.IsInRole(Ruolo.User);
    }
}
