using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    public interface IProviderPagamenti
    {
        bool Attivo { get; }
        Task<PagamentoOnlineDto?> CreaSessione(Ticket ticket, decimal importo);
        bool FirmaValida(string corpo, string? firma);
        ConfermaPagamento? LeggiConferma(string corpo);
    }
}
