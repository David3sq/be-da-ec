using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Electro.AuthJWT.Services
{
    public class UtentiService : IUtentiService
    {
        private readonly ElectroContext _context;

        public UtentiService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<PaginaDto<UtenteInfoDto>>> GetElenco(FiltroUtentiDto filtro)
        {
            var query = filtro.Applica(_context.Utenti.AsNoTracking());
            var pagina = filtro.Pagina ?? 1;
            var totale = await query.CountAsync();

            return ServiceResponse<PaginaDto<UtenteInfoDto>>.Riuscito(
                new PaginaDto<UtenteInfoDto>
                {
                    Elementi = await query.Pagina(pagina).Select(UtenteInfoDto.Proiezione).ToListAsync(),
                    Pagina = pagina,
                    Totale = totale
                },
                totale == 0 ? "Nessun utente trovato" : "Utenti trovati");
        }

        public async Task<ServiceResponse<UtenteInfoDto>> CambiaRuolo(int chiamanteId, int id, CambiaRuoloDto dto)
        {
            if (!await EOwner(chiamanteId))
                return ServiceResponse<UtenteInfoDto>.NonPermesso("Solo un Owner può cambiare i ruoli");

            var utente = await _context.Utenti.FirstOrDefaultAsync(u => u.Id == id);

            if (utente is null)
                return ServiceResponse<UtenteInfoDto>.NonTrovato("Utente non trovato");

            return await Salva(utente, utente.CambiaRuolo(dto.Ruolo ?? string.Empty, chiamanteId), "Ruolo aggiornato");
        }

        private async Task<bool> EOwner(int chiamanteId)
        {
            var chiamante = await _context.Utenti.AsNoTracking().FirstOrDefaultAsync(u => u.Id == chiamanteId);

            return chiamante is not null && chiamante.EOwnerAbilitato();
        }

        private async Task<ServiceResponse<UtenteInfoDto>> Salva(Utente utente, string? blocco, string messaggio)
        {
            if (blocco is not null)
                return ServiceResponse<UtenteInfoDto>.InConflitto(blocco);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ServiceResponse<UtenteInfoDto>.InConflitto(RegoleUtente.Modificato);
            }

            return ServiceResponse<UtenteInfoDto>.Riuscito(
                await _context.Utenti.Where(u => u.Id == utente.Id).Select(UtenteInfoDto.Proiezione).FirstAsync(),
                messaggio);
        }
    }
}
