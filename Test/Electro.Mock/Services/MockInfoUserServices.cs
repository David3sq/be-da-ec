using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Mock.Data;

namespace Electro.Mock.Services
{
    // Gemello mock di Electro.Core.Services.InfoUserServices.
    // Stesse risposte (messaggi compresi), ma legge da MockDataStore invece che dal database.
    //
    // Se cambi il comportamento di InfoUserServices, aggiorna anche questa classe.
    public class MockInfoUserServices : IInfoUserServices
    {
        private readonly MockDataStore _db;

        public MockInfoUserServices(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<UtenteInfoDto?>> GetInfo(int utenteId)
        {
            var response = new ServiceResponse<UtenteInfoDto?>
            {
                Data = null,
                Success = false,
                Message = "Utente non trovato"
            };

            lock (_db.Sync)
            {
                var utente = _db.Utenti.FirstOrDefault(u => u.Id == utenteId);

                if (utente is null)
                    return Task.FromResult(response);

                response.Data = ToDto(utente);
                response.Success = true;
                response.Message = "Utente trovato";
            }

            return Task.FromResult(response);
        }

        public Task<ServiceResponse<List<UtenteInfoDto?>>> GetInfoDisabledUser()
        {
            var response = new ServiceResponse<List<UtenteInfoDto?>>
            {
                Data = new List<UtenteInfoDto?>(),
                Success = false,
                Message = "Non ci sono utenti disabilitati"
            };

            lock (_db.Sync)
            {
                var utentiDisabilitati = _db.Utenti.Where(u => !u.IsEnabled).ToList();

                if (utentiDisabilitati.Count == 0)
                    return Task.FromResult(response);

                foreach (var utente in utentiDisabilitati)
                {
                    response.Data.Add(ToDto(utente));
                }

                response.Success = true;
                response.Message = "Utenti trovati";
            }

            return Task.FromResult(response);
        }

        private static UtenteInfoDto ToDto(Utente utente) => new()
        {
            Id = utente.Id,
            Username = utente.Username,
            Role = utente.Role,
            IsEnabled = utente.IsEnabled,
            Nome = utente.AnagraficaUtente?.Nome,
            Cognome = utente.AnagraficaUtente?.Cognome,
            Email = utente.AnagraficaUtente?.Email,
            Telefono = utente.AnagraficaUtente?.Telefono
        };
    }
}
