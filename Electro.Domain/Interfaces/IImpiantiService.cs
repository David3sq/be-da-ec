using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface IImpiantiService
    {
        Task<ServiceResponse<List<ImpiantoElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroImpiantiDto filtro);
        Task<ServiceResponse<ImpiantoDto>> GetDettaglio(ClaimsPrincipal chiamante, int id);
        Task<ServiceResponse<ImpiantoDto>> CreateImpianto(NuovoImpiantoDto dto);
        Task<ServiceResponse<ImpiantoDto>> UpdateImpianto(int id, AggiornaImpiantoDto dto);
        Task<ServiceResponse<ImpiantoDto>> Dismetti(int id, VersioneDto dto);
    }
}
