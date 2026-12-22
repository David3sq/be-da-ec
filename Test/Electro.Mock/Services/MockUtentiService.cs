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

        public Task<ServiceResponse<UtenteInfoDto>> GetUtente(int id)
        {
            lock (_db.Sync)
            {
                return Task.FromResult(_db.Utenti.Exists(u => u.Id == id)
                    ? Dettaglio(id, "Utente trovato")
                    : ServiceResponse<UtenteInfoDto>.NonTrovato("Utente non trovato"));
            }
        }

        public Task<ServiceResponse<UtenteInfoDto>> CambiaRuolo(int chiamanteId, int id, CambiaRuoloDto dto) =>
            Aggiorna(chiamanteId, id, utente => utente.CambiaRuolo(dto.Ruolo ?? string.Empty, chiamanteId), "Ruolo aggiornato");

        public Task<ServiceResponse<UtenteInfoDto>> ImpostaAbilitazione(int chiamanteId, int id, bool abilitato) =>
            Aggiorna(chiamanteId, id, utente => utente.ImpostaAbilitazione(abilitato, chiamanteId), abilitato ? "Utente abilitato" : "Utente disabilitato");

        public Task<ServiceResponse<int>> Elimina(int chiamanteId, int id)
        {
            lock (_db.Sync)
            {
                if (!EOwner(chiamanteId))
                    return Task.FromResult(ServiceResponse<int>.NonPermesso(RegoleUtente.SoloOwner));

                var utente = _db.Utenti.FirstOrDefault(u => u.Id == id);

                if (utente is null)
                    return Task.FromResult(ServiceResponse<int>.NonTrovato("Utente non trovato"));

                var legami = _db.Utenti.AsQueryable().Where(u => u.Id == id).Select(LegamiUtente.Da).First();

                if (legami.BloccoEliminazione(chiamanteId) is { } blocco)
                    return Task.FromResult(ServiceResponse<int>.InConflitto(blocco));

                _db.Utenti.Remove(utente);
                _db.AnagraficheUtenti.RemoveAll(a => a.UtenteId == id);
                _db.DatiPagamentoUtenti.RemoveAll(d => d.UtenteId == id);
                _db.Password.Remove(id);

                return Task.FromResult(ServiceResponse<int>.Riuscito(id, "Account cancellato"));
            }
        }

        private bool EOwner(int chiamanteId) =>
            _db.Utenti.FirstOrDefault(u => u.Id == chiamanteId) is { } chiamante && chiamante.EOwnerAbilitato();

        private Task<ServiceResponse<UtenteInfoDto>> Aggiorna(int chiamanteId, int id, Func<Utente, string?> regola, string messaggio)
        {
            lock (_db.Sync)
            {
                if (!EOwner(chiamanteId))
                    return Task.FromResult(ServiceResponse<UtenteInfoDto>.NonPermesso(RegoleUtente.SoloOwner));

                var utente = _db.Utenti.FirstOrDefault(u => u.Id == id);

                if (utente is null)
                    return Task.FromResult(ServiceResponse<UtenteInfoDto>.NonTrovato("Utente non trovato"));

                return Task.FromResult(regola(utente) is { } blocco
                    ? ServiceResponse<UtenteInfoDto>.InConflitto(blocco)
                    : Dettaglio(id, messaggio));
            }
        }

        private ServiceResponse<UtenteInfoDto> Dettaglio(int id, string messaggio) =>
            ServiceResponse<UtenteInfoDto>.Riuscito(
                _db.Utenti.AsQueryable().Where(u => u.Id == id).Select(UtenteInfoDto.Proiezione).First(),
                messaggio);
    }
}
