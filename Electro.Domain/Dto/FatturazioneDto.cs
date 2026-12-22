using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class FatturazioneDto
    {
        public string? RagioneSociale { get; set; }
        public string? Indirizzo { get; set; }
        public string? Citta { get; set; }
        public string? Cap { get; set; }
        public string? Provincia { get; set; }
        public string? CodiceFiscale { get; set; }
        public string? PartitaIva { get; set; }
        public string? Pec { get; set; }
        public string? CodiceSdi { get; set; }
        public string? Iban { get; set; }
        public byte[]? RowVersion { get; set; }

        public static FatturazioneDto Da(DatiPagamentoUtente? dati) => new()
        {
            RagioneSociale = dati?.RagioneSociale,
            Indirizzo = dati?.IndirizzoFatturazione,
            Citta = dati?.CittaFatturazione,
            Cap = dati?.CapFatturazione,
            Provincia = dati?.ProvinciaFatturazione,
            CodiceFiscale = dati?.CodiceFiscaleFatturazione,
            PartitaIva = dati?.PartitaIvaFatturazione,
            Pec = dati?.Pec,
            CodiceSdi = dati?.CodiceSdi,
            Iban = dati?.Iban,
            RowVersion = dati?.RowVersion
        };
    }
}
