using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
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

        public async Task<ServiceResponse<UtenteInfoDto>> GetUtente(int id)
        {
            var utente = await _context.Utenti
                .Where(u => u.Id == id)
                .Select(UtenteInfoDto.Proiezione)
                .FirstOrDefaultAsync();

            return utente is null
                ? ServiceResponse<UtenteInfoDto>.NonTrovato("Utente non trovato")
                : ServiceResponse<UtenteInfoDto>.Riuscito(utente, "Utente trovato");
        }

        public Task<ServiceResponse<UtenteInfoDto>> CambiaRuolo(int chiamanteId, int id, CambiaRuoloDto dto) =>
            Aggiorna(chiamanteId, id, utente => utente.CambiaRuolo(dto.Ruolo ?? string.Empty, chiamanteId), "Ruolo aggiornato");

        public Task<ServiceResponse<UtenteInfoDto>> ImpostaAbilitazione(int chiamanteId, int id, bool abilitato) =>
            Aggiorna(chiamanteId, id, utente => utente.ImpostaAbilitazione(abilitato, chiamanteId), abilitato ? "Utente abilitato" : "Utente disabilitato");

        public async Task<ServiceResponse<int>> Elimina(int chiamanteId, int id)
        {
            if (!await EOwner(chiamanteId))
                return ServiceResponse<int>.NonPermesso(RegoleUtente.SoloOwner);

            var utente = await _context.Utenti.FirstOrDefaultAsync(u => u.Id == id);

            if (utente is null)
                return ServiceResponse<int>.NonTrovato("Utente non trovato");

            var legami = await _context.Utenti.Where(u => u.Id == id).Select(LegamiUtente.Da).FirstOrDefaultAsync();

            if (legami?.BloccoEliminazione(chiamanteId) is { } blocco)
                return ServiceResponse<int>.InConflitto(blocco);

            _context.Utenti.Remove(utente);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ServiceResponse<int>.InConflitto(RegoleUtente.Modificato);
            }
            catch (DbUpdateException ex) when (ex.ViolaRiferimento())
            {
                return ServiceResponse<int>.InConflitto(RegoleUtente.InUso);
            }

            return ServiceResponse<int>.Riuscito(id, "Account cancellato");
        }

        private async Task<bool> EOwner(int chiamanteId)
        {
            var chiamante = await _context.Utenti.AsNoTracking().FirstOrDefaultAsync(u => u.Id == chiamanteId);

            return chiamante is not null && chiamante.EOwnerAbilitato();
        }

        private async Task<ServiceResponse<UtenteInfoDto>> Aggiorna(int chiamanteId, int id, Func<Utente, string?> regola, string messaggio)
        {
            if (!await EOwner(chiamanteId))
                return ServiceResponse<UtenteInfoDto>.NonPermesso(RegoleUtente.SoloOwner);

            var utente = await _context.Utenti.FirstOrDefaultAsync(u => u.Id == id);

            if (utente is null)
                return ServiceResponse<UtenteInfoDto>.NonTrovato("Utente non trovato");

            if (regola(utente) is { } blocco)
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
