using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Dto
{
    public class PagamentoTicketDto
    {
        public decimal Totale { get; set; }
        public decimal Pagato { get; set; }
        public decimal Residuo => Stato == StatoPagamento.Rimborsato ? 0 : Math.Max(0, Totale - Pagato);
        public StatoPagamento Stato { get; set; }

        public static PagamentoTicketDto? Da(Ticket ticket) =>
            ticket is { DataConfermaImporto: not null, ImportoTotale: { } totale }
                ? new PagamentoTicketDto
                {
                    Totale = totale,
                    Pagato = ticket.ImportoPagato ?? 0,
                    Stato = ticket.StatoPagamento
                }
                : null;
    }
}
