using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using System.Security.Claims;

namespace Electro.Mock.Services
{
    public class MockOperazioniService : IOperazioniService
    {
        private readonly MockDataStore _db;

        public MockOperazioniService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<OperazioneDto>> CreateOperazione(ClaimsPrincipal chiamante, int ticketId, NuovaOperazioneDto dto)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(t => t.Id == ticketId);

                if (ticket is null)
                {
                    return Task.FromResult(_db.Tickets.Any(t => t.Id == ticketId)
                        ? ServiceResponse<OperazioneDto>.NonPermesso("Non hai accesso a questo ticket")
                        : ServiceResponse<OperazioneDto>.NonTrovato("Ticket non trovato"));
                }

                if (ticket.BloccoLavorazione() is { } blocco)
                    return Task.FromResult(ServiceResponse<OperazioneDto>.InConflitto(blocco));

                var operazione = new Operazione
                {
                    Id = _db.Operazioni.Count == 0 ? 1 : _db.Operazioni.Max(o => o.Id) + 1,
                    TicketId = ticket.Id,
                    Ticket = ticket
                };
                dto.ApplicaA(operazione);
                ticket.Operazioni.Add(operazione);
                ticket.RowVersion = _db.NuovaVersione();
                _db.Operazioni.Add(operazione);

                return Task.FromResult(Salva(operazione, "Operazione registrata"));
            }
        }

        public Task<ServiceResponse<OperazioneDto>> UpdateOperazione(ClaimsPrincipal chiamante, int id, AggiornaOperazioneDto dto)
        {
            lock (_db.Sync)
            {
                var operazione = Trova(chiamante, id);

                if (operazione is null)
                    return Task.FromResult(NonDisponibile(id));

                if (operazione.BloccoModifica(dto.RowVersion) is { } blocco)
                    return Task.FromResult(ServiceResponse<OperazioneDto>.InConflitto(blocco));

                dto.ApplicaA(operazione);

                return Task.FromResult(Salva(operazione, "Operazione aggiornata"));
            }
        }

        public Task<ServiceResponse<OperazioneDto>> CompletaOperazione(ClaimsPrincipal chiamante, int id, CompletaOperazioneDto dto)
        {
            lock (_db.Sync)
            {
                var operazione = Trova(chiamante, id);

                if (operazione is null)
                    return Task.FromResult(NonDisponibile(id));

                var impianto = operazione.Ticket.Impianto;
                var statoPrecedente = impianto.Stato;

                if (operazione.Completa(dto.CostoManodopera.GetValueOrDefault()) is { } blocco)
                    return Task.FromResult(ServiceResponse<OperazioneDto>.InConflitto(blocco));

                if (impianto.Stato != statoPrecedente)
                    impianto.RowVersion = _db.NuovaVersione();

                return Task.FromResult(Salva(operazione, "Operazione completata"));
            }
        }

        private Operazione? Trova(ClaimsPrincipal chiamante, int id) =>
            _db.Operazioni.AsQueryable()
                .VisibiliA(chiamante)
                .FirstOrDefault(o => o.Id == id);

        private ServiceResponse<OperazioneDto> NonDisponibile(int id) =>
            _db.Operazioni.Any(o => o.Id == id)
                ? ServiceResponse<OperazioneDto>.NonPermesso("Non hai accesso a questa operazione")
                : ServiceResponse<OperazioneDto>.NonTrovato("Operazione non trovata");

        private ServiceResponse<OperazioneDto> Salva(Operazione operazione, string messaggio)
        {
            operazione.RowVersion = _db.NuovaVersione();

            return ServiceResponse<OperazioneDto>.Riuscito(OperazioneDto.Da(operazione), messaggio);
        }
    }
}
