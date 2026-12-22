using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Mock.Data;

namespace Electro.Mock.Services
{
    public class MockAssegnazioniService : IAssegnazioniService
    {
        private readonly MockDataStore _db;

        public MockAssegnazioniService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<List<OperatoreDto>>> Assegna(int ticketId, AssegnaTecnicoDto dto)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.FirstOrDefault(t => t.Id == ticketId);

                if (ticket is null)
                    return Task.FromResult(ServiceResponse<List<OperatoreDto>>.NonTrovato("Ticket non trovato"));

                var tecnico = _db.Utenti.FirstOrDefault(u => u.Id == dto.UtenteId);

                if (tecnico is null || !tecnico.ETecnicoAbilitato())
                {
                    return Task.FromResult(ServiceResponse<List<OperatoreDto>>.NonValido(
                        new() { [nameof(dto.UtenteId)] = "Scegliere un tecnico abilitato." }));
                }

                var operatore = new TicketOperatore { TicketId = ticket.Id, Ticket = ticket, UtenteId = tecnico.Id, Utente = tecnico };

                return Task.FromResult(Salva(ticket, ticket.Assegna(operatore), "Tecnico assegnato"));
            }
        }

        public Task<ServiceResponse<List<OperatoreDto>>> Rimuovi(int ticketId, int utenteId)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.FirstOrDefault(t => t.Id == ticketId);

                if (ticket is null)
                    return Task.FromResult(ServiceResponse<List<OperatoreDto>>.NonTrovato("Ticket non trovato"));

                var operatore = ticket.Operatori.FirstOrDefault(o => o.UtenteId == utenteId);

                if (operatore is null)
                    return Task.FromResult(ServiceResponse<List<OperatoreDto>>.NonTrovato("Il tecnico non è assegnato a questo ticket"));

                return Task.FromResult(Salva(ticket, ticket.Rimuovi(operatore), "Tecnico rimosso"));
            }
        }

        public Task<ServiceResponse<List<OperatoreDto>>> ImpostaResponsabile(int ticketId, AssegnaTecnicoDto dto)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.FirstOrDefault(t => t.Id == ticketId);

                if (ticket is null)
                    return Task.FromResult(ServiceResponse<List<OperatoreDto>>.NonTrovato("Ticket non trovato"));

                var operatore = ticket.Operatori.FirstOrDefault(o => o.UtenteId == dto.UtenteId);

                if (operatore is null || !operatore.Utente.ETecnicoAbilitato())
                {
                    return Task.FromResult(ServiceResponse<List<OperatoreDto>>.NonValido(
                        new() { [nameof(dto.UtenteId)] = "Il responsabile deve essere un tecnico abilitato e assegnato al ticket." }));
                }

                return Task.FromResult(Salva(ticket, ticket.ImpostaResponsabile(operatore), "Responsabile impostato"));
            }
        }

        private ServiceResponse<List<OperatoreDto>> Salva(Ticket ticket, string? blocco, string messaggio)
        {
            if (blocco is not null)
                return ServiceResponse<List<OperatoreDto>>.InConflitto(blocco);

            foreach (var vecchio in _db.TicketOperatori.Where(o => o.TicketId == ticket.Id))
                vecchio.Utente.TicketAssegnati.Remove(vecchio);

            foreach (var attuale in ticket.Operatori)
                attuale.Utente.TicketAssegnati.Add(attuale);

            _db.TicketOperatori.RemoveAll(o => o.TicketId == ticket.Id);
            _db.TicketOperatori.AddRange(ticket.Operatori);
            ticket.RowVersion = _db.NuovaVersione();

            return ServiceResponse<List<OperatoreDto>>.Riuscito(OperatoreDto.Da(ticket), messaggio);
        }
    }
}
