using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Entities
{
    public class Operazione
    {
        public int Id { get; set; }
        [MaxLength(200)]
        public string Descrizione { get; set; } = string.Empty;
        public DateTime? DataIntervento { get; set; }
        public DateTime? DataCompletamento { get; set; }
        public decimal? CostoManodopera { get; set; }
        [MaxLength(200)]
        public string? Note { get; set; }

        // FK verso Ticket
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        // 1:N — materiali utilizzati in questa operazione
        public ICollection<MaterialeUtilizzato> MaterialiUtilizzati { get; set; } = [];

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];
    }
}
