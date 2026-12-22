using Electro.Domain.Entities;
using Electro.Domain.Shared;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class AggiornaProfiloDto
    {
        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        [MaxLength(50, ErrorMessage = "Il nome può avere al massimo {1} caratteri.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il cognome è obbligatorio.")]
        [MaxLength(50, ErrorMessage = "Il cognome può avere al massimo {1} caratteri.")]
        public string Cognome { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email è obbligatoria.")]
        [MaxLength(100, ErrorMessage = "L'email può avere al massimo {1} caratteri.")]
        [RegularExpression(RegoleUtente.FormatoEmail, ErrorMessage = "L'email non è valida.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il telefono è obbligatorio.")]
        [MaxLength(20, ErrorMessage = "Il telefono può avere al massimo {1} caratteri.")]
        [RegularExpression("^[+]?[0-9]([ ./-]?[0-9]){5,14}$", ErrorMessage = "Il telefono non è valido.")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'indirizzo è obbligatorio.")]
        [MaxLength(100, ErrorMessage = "L'indirizzo può avere al massimo {1} caratteri.")]
        public string Indirizzo { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "La città può avere al massimo {1} caratteri.")]
        public string? Citta { get; set; }

        [RegularExpression("^[0-9]{5}$", ErrorMessage = "Il CAP deve avere 5 cifre.")]
        public string? Cap { get; set; }

        [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "La provincia deve avere 2 lettere.")]
        public string? Provincia { get; set; }

        [MaxLength(16, ErrorMessage = "Il codice fiscale può avere al massimo {1} caratteri.")]
        public string? CodiceFiscale { get; set; }

        [MaxLength(11, ErrorMessage = "La partita IVA può avere al massimo {1} caratteri.")]
        public string? PartitaIva { get; set; }

        public byte[]? RowVersion { get; set; }

        public void ApplicaA(Utente utente)
        {
            var anagrafica = utente.AnagraficaUtente ??= new AnagraficaUtente();

            utente.Email = Email.EmailNormalizzata();
            anagrafica.Nome = Nome.Trim();
            anagrafica.Cognome = Cognome.Trim();
            anagrafica.Telefono = Telefono;
            anagrafica.Indirizzo = Indirizzo.Trim();
            anagrafica.Citta = Citta.ValoreONull();
            anagrafica.Cap = Cap.ValoreONull();
            anagrafica.Provincia = Provincia.ValoreONull()?.ToUpperInvariant();
            anagrafica.CodiceFiscale = CodiceFiscale.ValoreONull()?.ToUpperInvariant();
            anagrafica.PartitaIva = PartitaIva.ValoreONull();
        }
    }
}
