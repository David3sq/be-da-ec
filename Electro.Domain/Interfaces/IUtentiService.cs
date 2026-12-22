using Electro.Domain.Dto;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    public interface IUtentiService
    {
        Task<ServiceResponse<PaginaDto<UtenteInfoDto>>> GetElenco(FiltroUtentiDto filtro);
        Task<ServiceResponse<UtenteInfoDto>> GetUtente(int id);
        Task<ServiceResponse<UtenteInfoDto>> CambiaRuolo(int chiamanteId, int id, CambiaRuoloDto dto);
        Task<ServiceResponse<UtenteInfoDto>> ImpostaAbilitazione(int chiamanteId, int id, bool abilitato);
        Task<ServiceResponse<int>> Elimina(int chiamanteId, int id);
    }
}
