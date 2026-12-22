using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using Microsoft.Extensions.Configuration;

namespace Electro.Mock.Services
{
    // Gemello mock di Electro.AuthJWT.Services.AuthService.
    // Stesse risposte (messaggi compresi), ma legge e scrive su MockDataStore invece che sul database.
    // Il token JWT e' vero (stessa chiave AppSettings:Token), quindi Electro.Core lo accetta.
    //
    // Se cambi il comportamento di AuthService, aggiorna anche questa classe.
    public class MockAuthService : IAuthService
    {
        private readonly MockDataStore _db;
        private readonly IConfiguration _configuration;

        public MockAuthService(MockDataStore db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }

        public Task<ServiceResponse<int>> Register(Utente utente, string password)
        {
            var response = new ServiceResponse<int>();

            lock (_db.Sync)
            {
                if (TrovaUtente(utente.Username) is not null)
                {
                    response.Message = "Utente già registrato";
                    response.Success = false;
                    return Task.FromResult(response);
                }

                utente.Id = _db.Utenti.Count == 0 ? 1 : _db.Utenti.Max(u => u.Id) + 1;
                utente.Role = Ruolo.User;

                _db.Utenti.Add(utente);
                _db.Password[utente.Id] = password;

                response.Data = utente.Id;
                response.Success = true;
                response.Message = "Utente registrato con successo.";
            }

            return Task.FromResult(response);
        }

        public Task<ServiceResponse<string>> Login(string username, string password)
        {
            var response = new ServiceResponse<string>();

            lock (_db.Sync)
            {
                var utente = TrovaUtente(username);

                if (utente is null)
                {
                    response.Success = false;
                    response.Message = "User not found";
                }
                else if (!PasswordCorretta(utente, password))
                {
                    response.Success = false;
                    response.Message = "Wrong password";
                }
                else
                {
                    response.Data = JwtTokenGenerator.CreateToken(utente, _configuration);
                }
            }

            return Task.FromResult(response);
        }

        public Task<ServiceResponse<string>> DeleteAccount(string username, string password)
        {
            var response = new ServiceResponse<string>
            {
                Data = string.Empty,
                Message = "Account not deleted",
                Success = false
            };

            lock (_db.Sync)
            {
                var utente = TrovaUtente(username);

                if (utente is not null && PasswordCorretta(utente, password))
                {
                    var legami = _db.Utenti.AsQueryable().Where(u => u.Id == utente.Id).Select(LegamiUtente.Da).First();

                    if (legami.BloccoEliminazione() is { } blocco)
                        return Task.FromResult(ServiceResponse<string>.InConflitto(blocco));

                    response.Data = string.Concat(utente.Username, " ", utente.Id);

                    _db.Utenti.Remove(utente);
                    _db.AnagraficheUtenti.RemoveAll(a => a.UtenteId == utente.Id);
                    _db.DatiPagamentoUtenti.RemoveAll(d => d.UtenteId == utente.Id);
                    _db.Password.Remove(utente.Id);

                    response.Success = true;
                    response.Message = $"Account {response.Data} deleted successfully.";
                }
            }

            return Task.FromResult(response);
        }

        public Task<ServiceResponse<string>> ChangePassword(int utenteId, string passwordAttuale, string nuovaPassword)
        {
            var response = new ServiceResponse<string>
            {
                Message = "Password not changed",
                Success = false
            };

            if (string.IsNullOrWhiteSpace(nuovaPassword))
            {
                response.Message = "New password cannot be empty";
                return Task.FromResult(response);
            }

            lock (_db.Sync)
            {
                var utente = _db.Utenti.FirstOrDefault(u => u.Id == utenteId);

                if (utente is null || !PasswordCorretta(utente, passwordAttuale))
                {
                    response.Message = "Wrong password";
                    return Task.FromResult(response);
                }

                _db.Password[utente.Id] = nuovaPassword;

                response.Message = "Password changed successfully.";
                response.Success = true;
            }

            return Task.FromResult(response);
        }

        public Task<ServiceResponse<bool>> EnableUser(string username) =>
            ImpostaAbilitazione(username, true, "User enabled successfully.");

        public Task<ServiceResponse<bool>> DisableUser(string username) =>
            ImpostaAbilitazione(username, false, "User disabled successfully.");

        private Task<ServiceResponse<bool>> ImpostaAbilitazione(string username, bool abilitato, string messaggioOk)
        {
            var response = new ServiceResponse<bool>
            {
                Data = false,
                Message = "User not found",
                Success = false
            };

            lock (_db.Sync)
            {
                var utente = TrovaUtente(username);

                if (utente is not null)
                {
                    utente.IsEnabled = abilitato;
                    response.Data = true;
                    response.Message = messaggioOk;
                    response.Success = true;
                }
            }

            return Task.FromResult(response);
        }

        // Da chiamare dentro lock (_db.Sync).
        private Utente? TrovaUtente(string username) =>
            _db.Utenti.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

        // Da chiamare dentro lock (_db.Sync).
        private bool PasswordCorretta(Utente utente, string password) =>
            _db.Password.TryGetValue(utente.Id, out var salvata) && salvata == password;
    }
}
