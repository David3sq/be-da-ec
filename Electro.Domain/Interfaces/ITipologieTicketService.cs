using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface ITipologieTicketService
    {
        Task<ServiceResponse<List<TipologiaTicketDto>>> GetTipologie(ClaimsPrincipal chiamante);
        Task<ServiceResponse<TipologiaTicketDto>> CreateTipologia(NuovaTipologiaTicketDto dto);
        Task<ServiceResponse<TipologiaTicketDto>> UpdateTipologia(int id, AggiornaTipologiaTicketDto dto);
    }
}
