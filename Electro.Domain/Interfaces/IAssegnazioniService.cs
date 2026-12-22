using Electro.Domain.Dto;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    public interface IAssegnazioniService
    {
        Task<ServiceResponse<List<OperatoreDto>>> Assegna(int ticketId, AssegnaTecnicoDto dto);
        Task<ServiceResponse<List<OperatoreDto>>> Rimuovi(int ticketId, int utenteId);
        Task<ServiceResponse<List<OperatoreDto>>> ImpostaResponsabile(int ticketId, AssegnaTecnicoDto dto);
    }
}
