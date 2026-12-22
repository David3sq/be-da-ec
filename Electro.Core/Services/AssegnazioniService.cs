using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Electro.Core.Services
{
    public class AssegnazioniService : IAssegnazioniService
    {
        private readonly ElectroContext _context;

        public AssegnazioniService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<OperatoreDto>>> Assegna(int ticketId, AssegnaTecnicoDto dto)
        {
            var ticket = await Trova(ticketId);

            if (ticket is null)
                return ServiceResponse<List<OperatoreDto>>.NonTrovato("Ticket non trovato");

            var tecnico = await _context.Utenti
                .Include(u => u.AnagraficaUtente)
                .FirstOrDefaultAsync(u => u.Id == dto.UtenteId);

            if (tecnico is null || !tecnico.ETecnicoAbilitato())
            {
                return ServiceResponse<List<OperatoreDto>>.NonValido(
                    new() { [nameof(dto.UtenteId)] = "Scegliere un tecnico abilitato." });
            }

            var operatore = new TicketOperatore { TicketId = ticket.Id, UtenteId = tecnico.Id, Utente = tecnico };

            return await Salva(ticket, ticket.Assegna(operatore), "Tecnico assegnato");
        }

        public async Task<ServiceResponse<List<OperatoreDto>>> Rimuovi(int ticketId, int utenteId)
        {
            var ticket = await Trova(ticketId);

            if (ticket is null)
                return ServiceResponse<List<OperatoreDto>>.NonTrovato("Ticket non trovato");

            var operatore = ticket.Operatori.FirstOrDefault(o => o.UtenteId == utenteId);

            if (operatore is null)
                return ServiceResponse<List<OperatoreDto>>.NonTrovato("Il tecnico non è assegnato a questo ticket");

            return await Salva(ticket, ticket.Rimuovi(operatore), "Tecnico rimosso");
        }

        public async Task<ServiceResponse<List<OperatoreDto>>> ImpostaResponsabile(int ticketId, AssegnaTecnicoDto dto)
        {
            var ticket = await Trova(ticketId);

            if (ticket is null)
                return ServiceResponse<List<OperatoreDto>>.NonTrovato("Ticket non trovato");

            var operatore = ticket.Operatori.FirstOrDefault(o => o.UtenteId == dto.UtenteId);

            if (operatore is null || !operatore.Utente.ETecnicoAbilitato())
            {
                return ServiceResponse<List<OperatoreDto>>.NonValido(
                    new() { [nameof(dto.UtenteId)] = "Il responsabile deve essere un tecnico abilitato e assegnato al ticket." });
            }

            return await Salva(ticket, ticket.ImpostaResponsabile(operatore), "Responsabile impostato");
        }

        private Task<Ticket?> Trova(int id) =>
            _context.Tickets
                .Include(t => t.Operatori)
                .ThenInclude(o => o.Utente)
                .ThenInclude(u => u.AnagraficaUtente)
                .FirstOrDefaultAsync(t => t.Id == id);

        private async Task<ServiceResponse<List<OperatoreDto>>> Salva(Ticket ticket, string? blocco, string messaggio)
        {
            if (blocco is not null)
                return ServiceResponse<List<OperatoreDto>>.InConflitto(blocco);

            _context.ControllaVersione(ticket);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex is DbUpdateConcurrencyException || ex.ViolaUnicita())
            {
                return ServiceResponse<List<OperatoreDto>>.InConflitto(RegoleTicket.Modificato);
            }

            return ServiceResponse<List<OperatoreDto>>.Riuscito(OperatoreDto.Da(ticket), messaggio);
        }
    }
}
