using Electro.Domain.Dto;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    // Contratto del servizio informazioni utente.
    // Implementazioni:
    //  - Electro.Core.Services.InfoUserServices         -> dati reali dal database
    //  - Electro.Mock.Services.MockInfoUserServices     -> dati finti (flag "Mock": true)
    public interface IInfoUserServices
    {
        Task<ServiceResponse<UtenteInfoDto?>> GetInfo(int utenteId);
        Task<ServiceResponse<List<UtenteInfoDto?>>> GetInfoDisabledUser();
    }
}
