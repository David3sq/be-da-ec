using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface IImpiantiService
    {
        Task<ServiceResponse<List<ImpiantoElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroImpiantiDto filtro);
        Task<ServiceResponse<ImpiantoDto>> GetDettaglio(ClaimsPrincipal chiamante, int id);
    }
}
