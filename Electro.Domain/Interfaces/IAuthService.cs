using Electro.Domain.Entities;
using Electro.Domain.Shared;

namespace Electro.Domain.Interfaces
{
    // Contratto del servizio di autenticazione.
    // Implementazioni:
    //  - Electro.AuthJWT.Services.AuthService      -> dati reali dal database
    //  - Electro.Mock.Services.MockAuthService      -> dati finti (flag "Mock": true)
    public interface IAuthService
    {
        Task<ServiceResponse<int>> Register(Utente utente, string password);
        Task<ServiceResponse<string>> Login(string username, string password);
        Task<ServiceResponse<string>> DeleteAccount(string username, string password);
        Task<ServiceResponse<string>> ChangePassword(int utenteId, string passwordAttuale, string nuovaPassword);
        Task<ServiceResponse<bool>> EnableUser(string username);
        Task<ServiceResponse<bool>> DisableUser(string username);
    }
}
