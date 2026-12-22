using Electro.Domain.Dto;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    public interface IProfiloService
    {
        Task<ServiceResponse<ProfiloDto>> GetProfilo(int utenteId);
        Task<ServiceResponse<ProfiloDto>> UpdateProfilo(int utenteId, AggiornaProfiloDto dto);
    }
}
