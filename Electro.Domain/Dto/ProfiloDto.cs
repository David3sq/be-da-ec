using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class ProfiloDto : UtenteInfoDto
    {
        public string? Indirizzo { get; set; }
        public string? Citta { get; set; }
        public string? Cap { get; set; }
        public string? Provincia { get; set; }
        public string? CodiceFiscale { get; set; }
        public string? PartitaIva { get; set; }
        public byte[]? RowVersion { get; set; }

        public static ProfiloDto Da(Utente utente) => new()
        {
            Id = utente.Id,
            Username = utente.Username,
            Role = utente.Role,
            IsEnabled = utente.IsEnabled,
            Nome = utente.AnagraficaUtente?.Nome,
            Cognome = utente.AnagraficaUtente?.Cognome,
            Email = utente.AnagraficaUtente?.Email,
            Telefono = utente.AnagraficaUtente?.Telefono,
            Indirizzo = utente.AnagraficaUtente?.Indirizzo,
            Citta = utente.AnagraficaUtente?.Citta,
            Cap = utente.AnagraficaUtente?.Cap,
            Provincia = utente.AnagraficaUtente?.Provincia,
            CodiceFiscale = utente.AnagraficaUtente?.CodiceFiscale,
            PartitaIva = utente.AnagraficaUtente?.PartitaIva,
            RowVersion = utente.AnagraficaUtente?.RowVersion
        };
    }
}
