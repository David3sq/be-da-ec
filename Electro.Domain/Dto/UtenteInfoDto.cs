using Electro.Domain.Entities;
using System.Linq.Expressions;

namespace Electro.Domain.Dto
{
    // Proiezione di lettura: espone solo i campi pubblici dell'utente,
    // mai PasswordHash / PasswordSalt dell'entita' Utente.
    public class UtenteInfoDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsEnabled { get; set; }

        public string? Nome { get; set; }
        public string? Cognome { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }

        public static Expression<Func<Utente, UtenteInfoDto>> Proiezione => u => new UtenteInfoDto
        {
            Id = u.Id,
            Username = u.Username,
            Role = u.Role,
            IsEnabled = u.IsEnabled,
            Nome = u.AnagraficaUtente == null ? null : u.AnagraficaUtente.Nome,
            Cognome = u.AnagraficaUtente == null ? null : u.AnagraficaUtente.Cognome,
            Email = u.AnagraficaUtente == null ? null : u.AnagraficaUtente.Email,
            Telefono = u.AnagraficaUtente == null ? null : u.AnagraficaUtente.Telefono
        };
    }
}
