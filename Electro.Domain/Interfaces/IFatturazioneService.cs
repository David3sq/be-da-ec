using Electro.Domain.Dto;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    public interface IFatturazioneService
    {
        Task<ServiceResponse<FatturazioneDto>> GetDati(int utenteId);
        Task<ServiceResponse<FatturazioneDto>> UpdateDati(int utenteId, AggiornaFatturazioneDto dto);
    }
}
