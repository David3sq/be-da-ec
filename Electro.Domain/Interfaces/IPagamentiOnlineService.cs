using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface IPagamentiOnlineService
    {
        Task<ServiceResponse<PagamentoOnlineDto>> Avvia(ClaimsPrincipal chiamante, int ticketId);
        Task<ServiceResponse<string>> Conferma(string corpo, string? firma);
    }
}
