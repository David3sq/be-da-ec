using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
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
            var impianto = await query.VisibiliA(chiamante).Select(ImpiantoDto.Da(conPagamento: !chiamante.ETecnico())).FirstOrDefaultAsync();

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

        public async Task<ServiceResponse<ImpiantoDto>> CreateImpianto(NuovoImpiantoDto dto)
        {
            var errori = await Controlla(dto, null);

            if (errori.Count > 0)
                return NonValido(errori);

            var impianto = new Impianto();
            dto.ApplicaA(impianto);
            _context.Impianti.Add(impianto);

            return await Salva(impianto, "Impianto creato");
        }

        public async Task<ServiceResponse<ImpiantoDto>> UpdateImpianto(int id, AggiornaImpiantoDto dto)
        {
            var impianto = await _context.Impianti.FirstOrDefaultAsync(i => i.Id == id);

            if (impianto is null)
            {
                return new ServiceResponse<ImpiantoDto>
                {
                    Success = false,
                    Message = "Impianto non trovato"
                };
            }

            if (!impianto.RowVersion.SequenceEqual(dto.RowVersion ?? []))
                return Modificato();

            var errori = await Controlla(dto, impianto);

            if (errori.Count > 0)
                return NonValido(errori);

            dto.ApplicaA(impianto);

            return await Salva(impianto, "Impianto aggiornato");
        }

        public async Task<ServiceResponse<ImpiantoDto>> Dismetti(int id, VersioneDto dto)
        {
            var impianto = await _context.Impianti
                .Include(i => i.Ticket.Where(t => t.Stato == StatoTicket.Pending || t.Stato == StatoTicket.InEvasione))
                .FirstOrDefaultAsync(i => i.Id == id);

            if (impianto is null)
                return ServiceResponse<ImpiantoDto>.NonTrovato("Impianto non trovato");

            return impianto.Dismetti(dto.RowVersion) is { } blocco
                ? ServiceResponse<ImpiantoDto>.InConflitto(blocco)
                : await Salva(impianto, "Impianto dismesso");
        }

        private async Task<Dictionary<string, string>> Controlla(NuovoImpiantoDto dto, Impianto? attuale)
        {
            var errori = new Dictionary<string, string>();

            if (dto.TipoImpiantoId != attuale?.TipoImpiantoId
                && !await _context.TipiImpianto.AnyAsync(t => t.Id == dto.TipoImpiantoId && t.IsAttivo))
            {
                errori[nameof(dto.TipoImpiantoId)] = "Scegliere un tipo di impianto attivo.";
            }

            if (dto.ProprietarioId != attuale?.ProprietarioId
                && !await _context.Utenti.AnyAsync(u => u.Id == dto.ProprietarioId && u.Role == Ruolo.User && u.IsEnabled))
            {
                errori[nameof(dto.ProprietarioId)] = "Il proprietario deve essere un cliente esistente e abilitato.";
            }

            return errori;
        }

        private async Task<ServiceResponse<ImpiantoDto>> Salva(Impianto impianto, string messaggio)
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Modificato();
            }

            return new ServiceResponse<ImpiantoDto>
            {
                Data = await _context.Impianti.Where(i => i.Id == impianto.Id).Select(ImpiantoDto.Da(conPagamento: true)).FirstAsync(),
                Message = messaggio
            };
        }

        private static ServiceResponse<ImpiantoDto> Modificato() => new()
        {
            Success = false,
            Conflitto = true,
            Message = RegoleImpianto.Modificato
        };

        private static ServiceResponse<ImpiantoDto> NonValido(Dictionary<string, string> errori) => new()
        {
            Success = false,
            Errori = errori
        };
    }
}
