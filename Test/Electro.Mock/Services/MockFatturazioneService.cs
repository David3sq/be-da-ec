using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Mock.Data;

namespace Electro.Mock.Services
{
    public class MockFatturazioneService : IFatturazioneService
    {
        private readonly MockDataStore _db;

        public MockFatturazioneService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<FatturazioneDto>> GetDati(int utenteId)
        {
            lock (_db.Sync)
            {
                var utente = _db.Utenti.FirstOrDefault(u => u.Id == utenteId);

                if (utente is null)
                    return Task.FromResult(ServiceResponse<FatturazioneDto>.NonTrovato("Utente non trovato"));

                return Task.FromResult(ServiceResponse<FatturazioneDto>.Riuscito(
                    FatturazioneDto.Da(utente.DatiPagamentoUtente),
                    utente.DatiPagamentoUtente is null ? "Nessun dato di fatturazione" : "Dati di fatturazione trovati"));
            }
        }

        public Task<ServiceResponse<FatturazioneDto>> UpdateDati(int utenteId, AggiornaFatturazioneDto dto)
        {
            lock (_db.Sync)
            {
                var utente = _db.Utenti.FirstOrDefault(u => u.Id == utenteId);

                if (utente is null)
                    return Task.FromResult(ServiceResponse<FatturazioneDto>.NonTrovato("Utente non trovato"));

                if (utente.DatiPagamentoUtente is null)
                {
                    utente.DatiPagamentoUtente = new DatiPagamentoUtente
                    {
                        Id = _db.DatiPagamentoUtenti.Count == 0 ? 1 : _db.DatiPagamentoUtenti.Max(d => d.Id) + 1,
                        UtenteId = utente.Id,
                        Utente = utente
                    };
                    _db.DatiPagamentoUtenti.Add(utente.DatiPagamentoUtente);
                }
                else if (!utente.DatiPagamentoUtente.RowVersion.AsSpan().SequenceEqual(dto.RowVersion))
                {
                    return Task.FromResult(ServiceResponse<FatturazioneDto>.InConflitto(RegoleFatturazione.Modificati));
                }

                dto.ApplicaA(utente.DatiPagamentoUtente);
                utente.DatiPagamentoUtente.RowVersion = _db.NuovaVersione();

                return Task.FromResult(ServiceResponse<FatturazioneDto>.Riuscito(
                    FatturazioneDto.Da(utente.DatiPagamentoUtente),
                    "Dati di fatturazione aggiornati"));
            }
        }
    }
}
