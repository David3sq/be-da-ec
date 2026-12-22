using Electro.Domain.Entities;
using Electro.Domain.Shared;

namespace Electro.Domain.Dto
{
    public class OperatoreDto
    {
        public int UtenteId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool IsResponsabilePrincipale { get; set; }
        public DateTime DataAssegnazione { get; set; }

        public static List<OperatoreDto> Da(Ticket ticket) =>
            ticket.Operatori
                .OrderByDescending(o => o.IsResponsabilePrincipale)
                .ThenBy(o => o.DataAssegnazione)
                .ThenBy(o => o.UtenteId)
                .Select(o => new OperatoreDto
                {
                    UtenteId = o.UtenteId,
                    Nome = o.Utente.NomeVisibile(),
                    IsResponsabilePrincipale = o.IsResponsabilePrincipale,
                    DataAssegnazione = o.DataAssegnazione
                })
                .ToList();
    }
}
