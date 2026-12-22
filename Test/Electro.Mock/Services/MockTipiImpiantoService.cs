using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using System.Security.Claims;

namespace Electro.Mock.Services
{
    public class MockTipiImpiantoService : ITipiImpiantoService
    {
        private readonly MockDataStore _db;

        public MockTipiImpiantoService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<List<TipoImpiantoDto>>> GetTipi(ClaimsPrincipal chiamante)
        {
            lock (_db.Sync)
            {
                var tipi = _db.TipiImpianto.AsQueryable()
                    .VisibiliA(chiamante)
                    .AsEnumerable()
                    .OrderBy(t => t.Nome, StringComparer.InvariantCultureIgnoreCase)
                    .ThenBy(t => t.Id)
                    .Select(TipoImpiantoDto.Da)
                    .ToList();

                return Task.FromResult(new ServiceResponse<List<TipoImpiantoDto>>
                {
                    Data = tipi,
                    Message = tipi.Count == 0 ? "Nessun tipo di impianto trovato" : "Tipi di impianto trovati"
                });
            }
        }

        public Task<ServiceResponse<TipoImpiantoDto>> CreateTipo(NuovoTipoImpiantoDto dto)
        {
            lock (_db.Sync)
            {
                var tipo = new TipoImpianto
                {
                    Id = _db.TipiImpianto.Count == 0 ? 1 : _db.TipiImpianto.Max(t => t.Id) + 1
                };
                dto.ApplicaA(tipo);
                _db.TipiImpianto.Add(tipo);

                return Task.FromResult(new ServiceResponse<TipoImpiantoDto>
                {
                    Data = TipoImpiantoDto.Da(tipo),
                    Message = "Tipo di impianto creato"
                });
            }
        }

        public Task<ServiceResponse<TipoImpiantoDto>> UpdateTipo(int id, AggiornaTipoImpiantoDto dto)
        {
            lock (_db.Sync)
            {
                var tipo = _db.TipiImpianto.FirstOrDefault(t => t.Id == id);

                if (tipo is null)
                {
                    return Task.FromResult(new ServiceResponse<TipoImpiantoDto>
                    {
                        Success = false,
                        Message = "Tipo di impianto non trovato"
                    });
                }

                dto.ApplicaA(tipo);

                return Task.FromResult(new ServiceResponse<TipoImpiantoDto>
                {
                    Data = TipoImpiantoDto.Da(tipo),
                    Message = "Tipo di impianto aggiornato"
                });
            }
        }
    }
}
