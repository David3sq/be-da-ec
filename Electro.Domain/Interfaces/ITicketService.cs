using Electro.Domain.Dto;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Domain.Interfaces
{
    public interface ITicketService
    {
        Task<ServiceResponse<PaginaDto<TicketElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroTicketDto filtro);
        Task<ServiceResponse<TicketDto>> GetDettaglio(ClaimsPrincipal chiamante, int id);
        Task<ServiceResponse<CostiTicketDto>> GetCosti(ClaimsPrincipal chiamante, int id);
        Task<ServiceResponse<BonificoDto>> GetBonifico(ClaimsPrincipal chiamante, int id);
        Task<ServiceResponse<TicketElencoDto>> Apri(ClaimsPrincipal chiamante, NuovoTicketDto dto);
        Task<ServiceResponse<List<TicketElencoDto>>> GetDaApprovare();
        Task<ServiceResponse<TicketElencoDto>> Approva(int id, VersioneDto dto);
        Task<ServiceResponse<TicketElencoDto>> Rifiuta(int id, RifiutaTicketDto dto);
        Task<ServiceResponse<TicketElencoDto>> Annulla(ClaimsPrincipal chiamante, int id, VersioneDto dto);
        Task<ServiceResponse<TicketElencoDto>> Chiudi(ClaimsPrincipal chiamante, int id, VersioneDto dto);
        Task<ServiceResponse<TicketElencoDto>> ConfermaImporto(int id, ConfermaImportoDto dto);
        Task<ServiceResponse<TicketElencoDto>> RegistraPagamento(int utenteId, int id, NuovoPagamentoDto dto);
    }
}
