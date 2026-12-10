using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Entities
{
    public class AnagraficaUtente
    {
        public int Id { get; set; }

        // FK 1:1 verso Utente
        public int UtenteId { get; set; }
        public Utente Utente { get; set; } = null!;

        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Cognome { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Telefono { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Indirizzo { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? Citta { get; set; }
        [MaxLength(10)]
        public string? Cap { get; set; }
        [MaxLength(100)]
        public string? Provincia { get; set; }
        [MaxLength(16)]
        public string? CodiceFiscale { get; set; }
        [MaxLength(11)]
        public string? PartitaIva { get; set; }

        public DateTime DataCreazione { get; set; } = DateTime.UtcNow;
        public DateTime? DataUltimaModifica { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];
    }
}
