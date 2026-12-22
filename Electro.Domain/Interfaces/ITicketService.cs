using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface ITicketService
    {
        Task<ServiceResponse<PaginaDto<TicketElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroTicketDto filtro);
    }
}
