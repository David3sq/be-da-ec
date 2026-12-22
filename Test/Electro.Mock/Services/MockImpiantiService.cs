using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using System.Security.Claims;

namespace Electro.Mock.Services
{
    public class MockImpiantiService : IImpiantiService
    {
        private readonly MockDataStore _db;

        public MockImpiantiService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<List<ImpiantoElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroImpiantiDto filtro)
        {
            lock (_db.Sync)
            {
                var impianti = filtro.Applica(_db.Impianti.AsQueryable().VisibiliA(chiamante))
                    .Select(ImpiantoElencoDto.Da)
                    .ToList();

                return Task.FromResult(new ServiceResponse<List<ImpiantoElencoDto>>
                {
                    Data = impianti,
                    Message = impianti.Count == 0 ? "Nessun impianto trovato" : "Impianti trovati"
                });
            }
        }

        public Task<ServiceResponse<ImpiantoDto>> GetDettaglio(ClaimsPrincipal chiamante, int id)
        {
            lock (_db.Sync)
            {
                var query = _db.Impianti.AsQueryable().Where(i => i.Id == id);
                var impianto = query.VisibiliA(chiamante).Select(ImpiantoDto.Da(conPagamento: !chiamante.ETecnico())).FirstOrDefault();

                if (impianto is null)
                {
                    var esiste = query.Any();

                    return Task.FromResult(new ServiceResponse<ImpiantoDto>
                    {
                        Success = false,
                        Vietato = esiste,
                        Message = esiste ? "Non hai accesso a questo impianto" : "Impianto non trovato"
                    });
                }

                return Task.FromResult(new ServiceResponse<ImpiantoDto>
                {
                    Data = impianto,
                    Message = "Impianto trovato"
                });
            }
        }

        public Task<ServiceResponse<ImpiantoDto>> CreateImpianto(NuovoImpiantoDto dto)
        {
            lock (_db.Sync)
            {
                var errori = Controlla(dto, null);

                if (errori.Count > 0)
                    return Task.FromResult(NonValido(errori));

                var impianto = new Impianto
                {
                    Id = _db.Impianti.Count == 0 ? 1 : _db.Impianti.Max(i => i.Id) + 1
                };
                _db.Impianti.Add(impianto);

                return Task.FromResult(Salva(impianto, dto, "Impianto creato"));
            }
        }

        public Task<ServiceResponse<ImpiantoDto>> UpdateImpianto(int id, AggiornaImpiantoDto dto)
        {
            lock (_db.Sync)
            {
                var impianto = _db.Impianti.FirstOrDefault(i => i.Id == id);

                if (impianto is null)
                {
                    return Task.FromResult(new ServiceResponse<ImpiantoDto>
                    {
                        Success = false,
                        Message = "Impianto non trovato"
                    });
                }

                if (!impianto.RowVersion.SequenceEqual(dto.RowVersion ?? []))
                {
                    return Task.FromResult(new ServiceResponse<ImpiantoDto>
                    {
                        Success = false,
                        Conflitto = true,
                        Message = RegoleImpianto.Modificato
                    });
                }

                var errori = Controlla(dto, impianto);

                if (errori.Count > 0)
                    return Task.FromResult(NonValido(errori));

                return Task.FromResult(Salva(impianto, dto, "Impianto aggiornato"));
            }
        }

        public Task<ServiceResponse<ImpiantoDto>> Dismetti(int id, VersioneDto dto)
        {
            lock (_db.Sync)
            {
                var impianto = _db.Impianti.FirstOrDefault(i => i.Id == id);

                if (impianto is null)
                    return Task.FromResult(ServiceResponse<ImpiantoDto>.NonTrovato("Impianto non trovato"));

                if (impianto.Dismetti(dto.RowVersion) is { } blocco)
                    return Task.FromResult(ServiceResponse<ImpiantoDto>.InConflitto(blocco));

                impianto.RowVersion = _db.NuovaVersione();

                return Task.FromResult(Dettaglio(impianto, "Impianto dismesso"));
            }
        }

        private Dictionary<string, string> Controlla(NuovoImpiantoDto dto, Impianto? attuale)
        {
            var errori = new Dictionary<string, string>();

            if (dto.TipoImpiantoId != attuale?.TipoImpiantoId
                && !_db.TipiImpianto.Any(t => t.Id == dto.TipoImpiantoId && t.IsAttivo))
            {
                errori[nameof(dto.TipoImpiantoId)] = "Scegliere un tipo di impianto attivo.";
            }

            if (dto.ProprietarioId != attuale?.ProprietarioId
                && !_db.Utenti.Any(u => u.Id == dto.ProprietarioId && u.Role == Ruolo.User && u.IsEnabled))
            {
                errori[nameof(dto.ProprietarioId)] = "Il proprietario deve essere un cliente esistente e abilitato.";
            }

            return errori;
        }

        private ServiceResponse<ImpiantoDto> Salva(Impianto impianto, NuovoImpiantoDto dto, string messaggio)
        {
            dto.ApplicaA(impianto);
            impianto.RowVersion = _db.NuovaVersione();

            impianto.TipoImpianto?.Impianti.Remove(impianto);
            impianto.TipoImpianto = _db.TipiImpianto.First(t => t.Id == impianto.TipoImpiantoId);
            impianto.TipoImpianto.Impianti.Add(impianto);

            impianto.Proprietario?.Impianti.Remove(impianto);
            impianto.Proprietario = _db.Utenti.First(u => u.Id == impianto.ProprietarioId);
            impianto.Proprietario.Impianti.Add(impianto);

            return Dettaglio(impianto, messaggio);
        }

        private ServiceResponse<ImpiantoDto> Dettaglio(Impianto impianto, string messaggio) => new()
        {
            Data = _db.Impianti.AsQueryable().Where(i => i.Id == impianto.Id).Select(ImpiantoDto.Da(conPagamento: true)).First(),
            Message = messaggio
        };

        private static ServiceResponse<ImpiantoDto> NonValido(Dictionary<string, string> errori) => new()
        {
            Success = false,
            Errori = errori
        };
    }
}
