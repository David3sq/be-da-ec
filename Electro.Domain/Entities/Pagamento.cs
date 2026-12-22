using Electro.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Entities
{
    public class Pagamento
    {
        public int Id { get; set; }

        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        public decimal Importo { get; set; }
        public MetodoPagamento Metodo { get; set; }
        public DateTime Data { get; set; }
        public DateTime DataRegistrazione { get; set; } = DateTime.UtcNow;
        [MaxLength(255)]
        public string? Riferimento { get; set; }

        public int? RegistratoDaId { get; set; }
        public Utente? RegistratoDa { get; set; }
    }
}
