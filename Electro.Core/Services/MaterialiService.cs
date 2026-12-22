using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Electro.Core.Services
{
    public class MaterialiService : IMaterialiService
    {
        private readonly ElectroContext _context;

        public MaterialiService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<MaterialeDto>>> GetMateriali(string? cerca, bool attivi)
        {
            var query = _context.Materiali
                .AsNoTracking()
                .Where(m => m.IsAttivo == attivi);

            if (!string.IsNullOrWhiteSpace(cerca))
            {
                var testo = cerca.Trim();
                query = query.Where(m => m.Codice.Contains(testo) || m.Nome.Contains(testo));
            }

            var materiali = await query
                .OrderBy(m => m.Nome)
                .ThenBy(m => m.Codice)
                .ToListAsync();

            return new ServiceResponse<List<MaterialeDto>>
            {
                Data = materiali.Select(MaterialeDto.Da).ToList(),
                Message = materiali.Count == 0 ? "Nessun materiale trovato" : "Materiali trovati"
            };
        }

        public async Task<ServiceResponse<MaterialeDto>> CreateMateriale(NuovoMaterialeDto dto)
        {
            var materiale = new Materiale();
            dto.ApplicaA(materiale);
            _context.Materiali.Add(materiale);

            return await Salva(materiale, "Materiale creato");
        }

        public async Task<ServiceResponse<MaterialeDto>> UpdateMateriale(int id, AggiornaMaterialeDto dto)
        {
            var materiale = await _context.Materiali.FirstOrDefaultAsync(m => m.Id == id);

            if (materiale is null)
            {
                return new ServiceResponse<MaterialeDto>
                {
                    Success = false,
                    Message = "Materiale non trovato"
                };
            }

            if (!materiale.RowVersion.SequenceEqual(dto.RowVersion ?? []))
                return Conflitto("Il materiale è stato modificato nel frattempo: ricaricalo e riprova.");

            dto.ApplicaA(materiale);

            return await Salva(materiale, "Materiale aggiornato");
        }

        private async Task<ServiceResponse<MaterialeDto>> Salva(Materiale materiale, string messaggio)
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflitto("Il materiale è stato modificato nel frattempo: ricaricalo e riprova.");
            }
            catch (DbUpdateException ex) when (ex.ViolaUnicita())
            {
                return Conflitto("Esiste già un materiale con questo codice.");
            }

            return new ServiceResponse<MaterialeDto>
            {
                Data = MaterialeDto.Da(materiale),
                Message = messaggio
            };
        }

        private static ServiceResponse<MaterialeDto> Conflitto(string messaggio) => new()
        {
            Success = false,
            Conflitto = true,
            Message = messaggio
        };
    }
}
