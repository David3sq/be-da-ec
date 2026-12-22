using Electro.Domain.Entities;
using Electro.Domain.Shared;

namespace Electro.Domain.Dto
{
    public class CostiTicketDto
    {
        public List<RigaCostoDto> Materiali { get; set; } = [];
        public decimal TotaleMateriali { get; set; }
        public decimal TotaleManodopera { get; set; }
        public decimal TotaleIntervento { get; set; }

        public static CostiTicketDto Da(Ticket ticket)
        {
            var materiali = ticket.Operazioni
                .InOrdineDiData()
                .SelectMany(o => o.MaterialiUtilizzati.OrderBy(m => m.Id))
                .Select(RigaCostoDto.Da)
                .ToList();
            var totaleMateriali = materiali.Sum(r => r.Subtotale);
            var totaleManodopera = ticket.Operazioni.Sum(o => o.CostoManodopera ?? 0);

            return new CostiTicketDto
            {
                Materiali = materiali,
                TotaleMateriali = totaleMateriali,
                TotaleManodopera = totaleManodopera,
                TotaleIntervento = totaleMateriali + totaleManodopera
            };
        }
    }
}
