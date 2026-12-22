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
    }
}
