using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Electro.Core.Services
{
    public class ProfiloService : IProfiloService
    {
        private readonly ElectroContext _context;

        public ProfiloService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<ProfiloDto>> GetProfilo(int utenteId)
        {
            var response = new ServiceResponse<ProfiloDto>
            {
                Success = false,
                Message = "Utente non trovato"
            };

            var utente = await _context.Utenti
                .AsNoTracking()
                .Include(u => u.AnagraficaUtente)
                .FirstOrDefaultAsync(u => u.Id == utenteId);

            if (utente is null)
                return response;

            response.Data = ProfiloDto.Da(utente);
            response.Success = true;
            response.Message = "Profilo trovato";

            return response;
        }

        public async Task<ServiceResponse<ProfiloDto>> UpdateProfilo(int utenteId, AggiornaProfiloDto dto)
        {
            var response = new ServiceResponse<ProfiloDto>
            {
                Success = false,
                Message = "Utente non trovato"
            };

            var utente = await _context.Utenti
                .Include(u => u.AnagraficaUtente)
                .FirstOrDefaultAsync(u => u.Id == utenteId);

            if (utente is null)
                return response;

            var email = dto.Email.EmailNormalizzata();

            if (await _context.Utenti.AnyAsync(u => u.Id != utenteId && u.Email == email))
                return ServiceResponse<ProfiloDto>.NonValido(new() { [nameof(dto.Email)] = RegoleUtente.EmailInUso });

            if (utente.AnagraficaUtente is { } anagrafica)
            {
                _context.Entry(anagrafica).Property(a => a.RowVersion).OriginalValue = dto.RowVersion ?? [];
                anagrafica.DataUltimaModifica = DateTime.UtcNow;
            }

            dto.ApplicaA(utente);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex is DbUpdateConcurrencyException || ex.ViolaUnicita())
            {
                response.Conflitto = true;
                response.Message = "Il profilo è stato modificato nel frattempo: ricaricalo e riprova.";
                return response;
            }

            response.Data = ProfiloDto.Da(utente);
            response.Success = true;
            response.Message = "Profilo aggiornato";

            return response;
        }
    }
}
