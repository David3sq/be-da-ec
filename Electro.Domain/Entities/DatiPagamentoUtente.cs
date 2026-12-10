using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Entities
{
    public class DatiPagamentoUtente
    {
        public int Id { get; set; }

        // FK 1:0..1 verso Utente
        public int UtenteId { get; set; }
        public Utente Utente { get; set; } = null!;

        [MaxLength(100)]
        public string? RagioneSociale { get; set; }
        [MaxLength(100)]
        public string? IndirizzoFatturazione { get; set; }
        [MaxLength(100)]
        public string? CittaFatturazione { get; set; }
        [MaxLength(10)]
        public string? CapFatturazione { get; set; }
        [MaxLength(100)]
        public string? ProvinciaFatturazione { get; set; }
        [MaxLength(16)]
        public string? CodiceFiscaleFatturazione { get; set; }
        [MaxLength(11)]
        public string? PartitaIvaFatturazione { get; set; }
        [MaxLength(100)]
        public string? Pec { get; set; }
        [MaxLength(20)]
        public string? CodiceSdi { get; set; }
        [MaxLength(34)]
        public string? Iban { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];
    }
}
