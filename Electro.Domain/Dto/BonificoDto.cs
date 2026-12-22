using Electro.Domain.Entities;
using Electro.Domain.Shared;

namespace Electro.Domain.Dto
{
    public class BonificoDto
    {
        public string Intestatario { get; set; } = string.Empty;
        public string Iban { get; set; } = string.Empty;
        public decimal Importo { get; set; }
        public string Causale { get; set; } = string.Empty;

        public static BonificoDto Da(Ticket ticket, CoordinateBancarie coordinate) => new()
        {
            Intestatario = coordinate.Intestatario,
            Iban = coordinate.Iban,
            Importo = ticket.Residuo(),
            Causale = $"Intervento {ticket.Codice}"
        };
    }
}
