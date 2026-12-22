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

        public async Task<ServiceResponse<ImpiantoDto>> GetDettaglio(ClaimsPrincipal chiamante, int id)
        {
            var query = _context.Impianti.AsNoTracking().Where(i => i.Id == id);
            var impianto = await query.VisibiliA(chiamante).Select(ImpiantoDto.Da).FirstOrDefaultAsync();

            if (impianto is null)
            {
                var esiste = await query.AnyAsync();

                return new ServiceResponse<ImpiantoDto>
                {
                    Success = false,
                    Vietato = esiste,
                    Message = esiste ? "Non hai accesso a questo impianto" : "Impianto non trovato"
                };
            }

            return new ServiceResponse<ImpiantoDto>
            {
                Data = impianto,
                Message = "Impianto trovato"
            };
        }
    }
}
