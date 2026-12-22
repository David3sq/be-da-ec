using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface IOperazioniService
    {
        Task<ServiceResponse<OperazioneDto>> CreateOperazione(ClaimsPrincipal chiamante, int ticketId, NuovaOperazioneDto dto);
        Task<ServiceResponse<OperazioneDto>> UpdateOperazione(ClaimsPrincipal chiamante, int id, AggiornaOperazioneDto dto);
        Task<ServiceResponse<OperazioneDto>> CompletaOperazione(ClaimsPrincipal chiamante, int id, CompletaOperazioneDto dto);
    }
}
