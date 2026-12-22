using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Electro.Core.Services
{
    public class FatturazioneService : IFatturazioneService
    {
        private readonly ElectroContext _context;

        public FatturazioneService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<FatturazioneDto>> GetDati(int utenteId)
        {
            var utente = await _context.Utenti
                .AsNoTracking()
                .Include(u => u.DatiPagamentoUtente)
                .FirstOrDefaultAsync(u => u.Id == utenteId);

            if (utente is null)
                return ServiceResponse<FatturazioneDto>.NonTrovato("Utente non trovato");

            return ServiceResponse<FatturazioneDto>.Riuscito(
                FatturazioneDto.Da(utente.DatiPagamentoUtente),
                utente.DatiPagamentoUtente is null ? "Nessun dato di fatturazione" : "Dati di fatturazione trovati");
        }

        public async Task<ServiceResponse<FatturazioneDto>> UpdateDati(int utenteId, AggiornaFatturazioneDto dto)
        {
            var utente = await _context.Utenti
                .Include(u => u.DatiPagamentoUtente)
                .FirstOrDefaultAsync(u => u.Id == utenteId);

            if (utente is null)
                return ServiceResponse<FatturazioneDto>.NonTrovato("Utente non trovato");

            if (utente.DatiPagamentoUtente is null)
                utente.DatiPagamentoUtente = new DatiPagamentoUtente();
            else if (!utente.DatiPagamentoUtente.RowVersion.AsSpan().SequenceEqual(dto.RowVersion))
                return ServiceResponse<FatturazioneDto>.InConflitto(RegoleFatturazione.Modificati);

            dto.ApplicaA(utente.DatiPagamentoUtente);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex is DbUpdateConcurrencyException || ex.ViolaUnicita())
            {
                return ServiceResponse<FatturazioneDto>.InConflitto(RegoleFatturazione.Modificati);
            }

            return ServiceResponse<FatturazioneDto>.Riuscito(
                FatturazioneDto.Da(utente.DatiPagamentoUtente),
                "Dati di fatturazione aggiornati");
        }
    }
}
