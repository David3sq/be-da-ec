using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class FiltroUtentiDto
    {
        [AllowedValues(null, Models.Ruolo.Owner, Models.Ruolo.Admin, Models.Ruolo.Tech, Models.Ruolo.User, ErrorMessage = "Il ruolo deve essere Owner, Admin, Technician o User.")]
        public string? Ruolo { get; set; }

        public bool? Abilitato { get; set; }

        [MaxLength(100, ErrorMessage = "La ricerca può avere al massimo {1} caratteri.")]
        public string? Cerca { get; set; }

        [Range(1, 100000, ErrorMessage = "La pagina deve essere compresa tra {1} e {2}.")]
        public int? Pagina { get; set; }

        public IQueryable<Utente> Applica(IQueryable<Utente> utenti)
        {
            if (Ruolo is { } ruolo)
                utenti = utenti.Where(u => u.Role == ruolo);

            if (Abilitato is { } abilitato)
                utenti = utenti.Where(u => u.IsEnabled == abilitato);

            foreach (var parola in (Cerca ?? string.Empty).ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                utenti = utenti.Where(u =>
                    u.Username.ToLower().Contains(parola)
                    || (u.AnagraficaUtente != null
                        && (u.AnagraficaUtente.Nome.ToLower().Contains(parola)
                            || u.AnagraficaUtente.Cognome.ToLower().Contains(parola)
                            || u.AnagraficaUtente.Email.ToLower().Contains(parola))));
            }

            return utenti
                .OrderBy(u => u.Username)
                .ThenBy(u => u.Id);
        }
    }
}
