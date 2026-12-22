using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface ITipiImpiantoService
    {
        Task<ServiceResponse<List<TipoImpiantoDto>>> GetTipi(ClaimsPrincipal chiamante);
        Task<ServiceResponse<TipoImpiantoDto>> CreateTipo(NuovoTipoImpiantoDto dto);
        Task<ServiceResponse<TipoImpiantoDto>> UpdateTipo(int id, AggiornaTipoImpiantoDto dto);
    }
}
