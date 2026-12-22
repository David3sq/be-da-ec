using Electro.Domain.Entities;
using Electro.Domain.Shared;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class AggiornaFatturazioneDto
    {
        [MaxLength(100, ErrorMessage = "La ragione sociale può avere al massimo {1} caratteri.")]
        public string? RagioneSociale { get; set; }

        [MaxLength(100, ErrorMessage = "L'indirizzo può avere al massimo {1} caratteri.")]
        public string? Indirizzo { get; set; }

        [MaxLength(100, ErrorMessage = "La città può avere al massimo {1} caratteri.")]
        public string? Citta { get; set; }

        [RegularExpression("^[0-9]{5}$", ErrorMessage = "Il CAP deve avere 5 cifre.")]
        public string? Cap { get; set; }

        [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "La provincia deve avere 2 lettere.")]
        public string? Provincia { get; set; }

        [RegularExpression("^([A-Za-z0-9]{16}|[0-9]{11})$", ErrorMessage = "Il codice fiscale deve avere 16 caratteri, oppure 11 cifre per le aziende.")]
        public string? CodiceFiscale { get; set; }

        [RegularExpression("^[0-9]{11}$", ErrorMessage = "La partita IVA deve avere 11 cifre.")]
        public string? PartitaIva { get; set; }

        [MaxLength(100, ErrorMessage = "La PEC può avere al massimo {1} caratteri.")]
        [RegularExpression(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$", ErrorMessage = "La PEC non è valida.")]
        public string? Pec { get; set; }

        [RegularExpression("^[A-Za-z0-9]{7}$", ErrorMessage = "Il codice SDI deve avere 7 caratteri, lettere o cifre.")]
        public string? CodiceSdi { get; set; }

        [IbanValido(ErrorMessage = "L'IBAN non è valido.")]
        public string? Iban { get; set; }

        public byte[]? RowVersion { get; set; }

        public void ApplicaA(DatiPagamentoUtente dati)
        {
            dati.RagioneSociale = RagioneSociale.ValoreONull();
            dati.IndirizzoFatturazione = Indirizzo.ValoreONull();
            dati.CittaFatturazione = Citta.ValoreONull();
            dati.CapFatturazione = Cap.ValoreONull();
            dati.ProvinciaFatturazione = Provincia.ValoreONull()?.ToUpperInvariant();
            dati.CodiceFiscaleFatturazione = CodiceFiscale.ValoreONull()?.ToUpperInvariant();
            dati.PartitaIvaFatturazione = PartitaIva.ValoreONull();
            dati.Pec = Pec.ValoreONull();
            dati.CodiceSdi = CodiceSdi.ValoreONull()?.ToUpperInvariant();
            dati.Iban = Iban.ValoreONull() is { } iban ? IbanValidoAttribute.Normalizza(iban) : null;
        }
    }
}
