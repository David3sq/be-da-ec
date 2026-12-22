using Electro.Domain.Dto;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    public interface IMaterialiService
    {
        Task<ServiceResponse<List<MaterialeDto>>> GetMateriali(string? cerca, bool attivi);
        Task<ServiceResponse<MaterialeDto>> CreateMateriale(NuovoMaterialeDto dto);
        Task<ServiceResponse<MaterialeDto>> UpdateMateriale(int id, AggiornaMaterialeDto dto);
    }
}
