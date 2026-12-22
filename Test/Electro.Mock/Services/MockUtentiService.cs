using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Mock.Data;

namespace Electro.Mock.Services
{
    public class MockUtentiService : IUtentiService
    {
        private readonly MockDataStore _db;

        public MockUtentiService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<PaginaDto<UtenteInfoDto>>> GetElenco(FiltroUtentiDto filtro)
        {
            lock (_db.Sync)
            {
                var query = filtro.Applica(_db.Utenti.AsQueryable());
                var pagina = filtro.Pagina ?? 1;
                var totale = query.Count();

                return Task.FromResult(ServiceResponse<PaginaDto<UtenteInfoDto>>.Riuscito(
                    new PaginaDto<UtenteInfoDto>
                    {
                        Elementi = query.Pagina(pagina).Select(UtenteInfoDto.Proiezione).ToList(),
                        Pagina = pagina,
                        Totale = totale
                    },
                    totale == 0 ? "Nessun utente trovato" : "Utenti trovati"));
            }
        }

        public Task<ServiceResponse<UtenteInfoDto>> CambiaRuolo(int chiamanteId, int id, CambiaRuoloDto dto)
        {
            lock (_db.Sync)
            {
                if (!EOwner(chiamanteId))
                    return Task.FromResult(ServiceResponse<UtenteInfoDto>.NonPermesso("Solo un Owner può cambiare i ruoli"));

                var utente = _db.Utenti.FirstOrDefault(u => u.Id == id);

                if (utente is null)
                    return Task.FromResult(ServiceResponse<UtenteInfoDto>.NonTrovato("Utente non trovato"));

                return Task.FromResult(Salva(utente, utente.CambiaRuolo(dto.Ruolo ?? string.Empty, chiamanteId), "Ruolo aggiornato"));
            }
        }

        private bool EOwner(int chiamanteId) =>
            _db.Utenti.FirstOrDefault(u => u.Id == chiamanteId) is { } chiamante && chiamante.EOwnerAbilitato();

        private ServiceResponse<UtenteInfoDto> Salva(Utente utente, string? blocco, string messaggio)
        {
            if (blocco is not null)
                return ServiceResponse<UtenteInfoDto>.InConflitto(blocco);

            return ServiceResponse<UtenteInfoDto>.Riuscito(
                _db.Utenti.AsQueryable().Where(u => u.Id == utente.Id).Select(UtenteInfoDto.Proiezione).First(),
                messaggio);
        }
    }
}
