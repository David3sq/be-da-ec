using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Entities
{
    public class TicketAnagrafica
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Descrizione { get; set; }
        public bool IsAttivo { get; set; } = true;

        public ICollection<Ticket> Ticket { get; set; } = [];
    }
}
