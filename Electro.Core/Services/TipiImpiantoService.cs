using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electro.Core.Services
{
    public class TipiImpiantoService : ITipiImpiantoService
    {
        private readonly ElectroContext _context;

        public TipiImpiantoService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<TipoImpiantoDto>>> GetTipi(ClaimsPrincipal chiamante)
        {
            var tipi = await _context.TipiImpianto
                .AsNoTracking()
                .VisibiliA(chiamante)
                .OrderBy(t => t.Nome)
                .ThenBy(t => t.Id)
                .ToListAsync();

            return new ServiceResponse<List<TipoImpiantoDto>>
            {
                Data = tipi.Select(TipoImpiantoDto.Da).ToList(),
                Message = tipi.Count == 0 ? "Nessun tipo di impianto trovato" : "Tipi di impianto trovati"
            };
        }

        public async Task<ServiceResponse<TipoImpiantoDto>> CreateTipo(NuovoTipoImpiantoDto dto)
        {
            var tipo = new TipoImpianto();
            dto.ApplicaA(tipo);
            _context.TipiImpianto.Add(tipo);
            await _context.SaveChangesAsync();

            return new ServiceResponse<TipoImpiantoDto>
            {
                Data = TipoImpiantoDto.Da(tipo),
                Message = "Tipo di impianto creato"
            };
        }

        public async Task<ServiceResponse<TipoImpiantoDto>> UpdateTipo(int id, AggiornaTipoImpiantoDto dto)
        {
            var tipo = await _context.TipiImpianto.FirstOrDefaultAsync(t => t.Id == id);

            if (tipo is null)
            {
                return new ServiceResponse<TipoImpiantoDto>
                {
                    Success = false,
                    Message = "Tipo di impianto non trovato"
                };
            }

            dto.ApplicaA(tipo);
            await _context.SaveChangesAsync();

            return new ServiceResponse<TipoImpiantoDto>
            {
                Data = TipoImpiantoDto.Da(tipo),
                Message = "Tipo di impianto aggiornato"
            };
        }
    }
}
