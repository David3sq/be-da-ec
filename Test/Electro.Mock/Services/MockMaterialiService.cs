using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Mock.Data;

namespace Electro.Mock.Services
{
    public class MockMaterialiService : IMaterialiService
    {
        private readonly MockDataStore _db;

        public MockMaterialiService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<List<MaterialeDto>>> GetMateriali(string? cerca, bool attivi)
        {
            var testo = cerca?.Trim() ?? string.Empty;

            lock (_db.Sync)
            {
                var materiali = _db.Materiali
                    .Where(m => m.IsAttivo == attivi)
                    .Where(m => m.Codice.Contains(testo, StringComparison.OrdinalIgnoreCase)
                        || m.Nome.Contains(testo, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(m => m.Nome, StringComparer.InvariantCultureIgnoreCase)
                    .ThenBy(m => m.Codice, StringComparer.InvariantCultureIgnoreCase)
                    .Select(MaterialeDto.Da)
                    .ToList();

                return Task.FromResult(new ServiceResponse<List<MaterialeDto>>
                {
                    Data = materiali,
                    Message = materiali.Count == 0 ? "Nessun materiale trovato" : "Materiali trovati"
                });
            }
        }

        public Task<ServiceResponse<MaterialeDto>> CreateMateriale(NuovoMaterialeDto dto)
        {
            lock (_db.Sync)
            {
                if (CodiceEsistente(dto.Codice, null))
                    return Task.FromResult(Conflitto("Esiste già un materiale con questo codice."));

                var materiale = new Materiale
                {
                    Id = _db.Materiali.Count == 0 ? 1 : _db.Materiali.Max(m => m.Id) + 1
                };
                _db.Materiali.Add(materiale);

                return Task.FromResult(Salva(materiale, dto, "Materiale creato"));
            }
        }

        public Task<ServiceResponse<MaterialeDto>> UpdateMateriale(int id, AggiornaMaterialeDto dto)
        {
            lock (_db.Sync)
            {
                var materiale = _db.Materiali.FirstOrDefault(m => m.Id == id);

                if (materiale is null)
                {
                    return Task.FromResult(new ServiceResponse<MaterialeDto>
                    {
                        Success = false,
                        Message = "Materiale non trovato"
                    });
                }

                if (!materiale.RowVersion.SequenceEqual(dto.RowVersion ?? []))
                    return Task.FromResult(Conflitto("Il materiale è stato modificato nel frattempo: ricaricalo e riprova."));

                if (CodiceEsistente(dto.Codice, id))
                    return Task.FromResult(Conflitto("Esiste già un materiale con questo codice."));

                return Task.FromResult(Salva(materiale, dto, "Materiale aggiornato"));
            }
        }

        private bool CodiceEsistente(string codice, int? idEscluso) =>
            _db.Materiali.Any(m => m.Id != idEscluso
                && string.Equals(m.Codice, codice.Trim(), StringComparison.OrdinalIgnoreCase));

        private ServiceResponse<MaterialeDto> Salva(Materiale materiale, NuovoMaterialeDto dto, string messaggio)
        {
            dto.ApplicaA(materiale);
            materiale.RowVersion = _db.NuovaVersione();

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
