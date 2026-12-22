using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electro.Core.Services
{
    public class ImpiantiService : IImpiantiService
    {
        private readonly ElectroContext _context;

        public ImpiantiService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<ImpiantoElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroImpiantiDto filtro)
        {
            var impianti = await filtro.Applica(_context.Impianti.AsNoTracking().VisibiliA(chiamante))
                .Select(ImpiantoElencoDto.Da)
                .ToListAsync();

            return new ServiceResponse<List<ImpiantoElencoDto>>
            {
                Data = impianti,
                Message = impianti.Count == 0 ? "Nessun impianto trovato" : "Impianti trovati"
            };
        }
    }
}
