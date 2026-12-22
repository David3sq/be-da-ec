using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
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
                var impianto = query.VisibiliA(chiamante).Select(ImpiantoDto.Da).FirstOrDefault();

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
    }
}
