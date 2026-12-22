using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Mock.Data;

namespace Electro.Mock.Services
{
    public class MockProfiloService : IProfiloService
    {
        private readonly MockDataStore _db;

        public MockProfiloService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<ProfiloDto>> GetProfilo(int utenteId)
        {
            var response = new ServiceResponse<ProfiloDto>
            {
                Success = false,
                Message = "Utente non trovato"
            };

            lock (_db.Sync)
            {
                var utente = _db.Utenti.FirstOrDefault(u => u.Id == utenteId);

                if (utente is null)
                    return Task.FromResult(response);

                response.Data = ProfiloDto.Da(utente);
                response.Success = true;
                response.Message = "Profilo trovato";
            }

            return Task.FromResult(response);
        }

        public Task<ServiceResponse<ProfiloDto>> UpdateProfilo(int utenteId, AggiornaProfiloDto dto)
        {
            var response = new ServiceResponse<ProfiloDto>
            {
                Success = false,
                Message = "Utente non trovato"
            };

            lock (_db.Sync)
            {
                var utente = _db.Utenti.FirstOrDefault(u => u.Id == utenteId);

                if (utente is null)
                    return Task.FromResult(response);

                var email = dto.Email.EmailNormalizzata();

                if (_db.Utenti.Any(u => u.Id != utenteId && string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
                    return Task.FromResult(ServiceResponse<ProfiloDto>.NonValido(new() { [nameof(dto.Email)] = RegoleUtente.EmailInUso }));

                if (utente.AnagraficaUtente is null)
                {
                    utente.AnagraficaUtente = new AnagraficaUtente
                    {
                        Id = _db.AnagraficheUtenti.Count == 0 ? 1 : _db.AnagraficheUtenti.Max(a => a.Id) + 1,
                        UtenteId = utente.Id,
                        Utente = utente
                    };
                    _db.AnagraficheUtenti.Add(utente.AnagraficaUtente);
                }
                else if (!utente.AnagraficaUtente.RowVersion.AsSpan().SequenceEqual(dto.RowVersion))
                {
                    response.Conflitto = true;
                    response.Message = "Il profilo è stato modificato nel frattempo: ricaricalo e riprova.";
                    return Task.FromResult(response);
                }
                else
                {
                    utente.AnagraficaUtente.DataUltimaModifica = DateTime.UtcNow;
                }

                dto.ApplicaA(utente);
                utente.AnagraficaUtente.RowVersion = _db.NuovaVersione();

                response.Data = ProfiloDto.Da(utente);
                response.Success = true;
                response.Message = "Profilo aggiornato";
            }

            return Task.FromResult(response);
        }
    }
}
