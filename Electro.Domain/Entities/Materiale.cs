using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Entities
{
    public class Materiale
    {
        public int Id { get; set; }
        [MaxLength(30)]
        public string Codice { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Descrizione { get; set; }
        public decimal PrezzoUnitario { get; set; }
        [MaxLength(10)]
        public string UnitaMisura { get; set; } = "pz";
        public bool IsAttivo { get; set; } = true;

        // 1:N — utilizzi di questo materiale nelle operazioni
        public ICollection<MaterialeUtilizzato> MaterialiUtilizzati { get; set; } = [];

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];
    }
}
