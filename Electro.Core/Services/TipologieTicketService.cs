using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electro.Core.Services
{
    public class TipologieTicketService : ITipologieTicketService
    {
        private readonly ElectroContext _context;

        public TipologieTicketService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<TipologiaTicketDto>>> GetTipologie(ClaimsPrincipal chiamante)
        {
            var tipologie = await _context.TicketAnagrafiche
                .AsNoTracking()
                .VisibiliA(chiamante)
                .OrderBy(t => t.Nome)
                .ThenBy(t => t.Id)
                .ToListAsync();

            return new ServiceResponse<List<TipologiaTicketDto>>
            {
                Data = tipologie.Select(TipologiaTicketDto.Da).ToList(),
                Message = tipologie.Count == 0 ? "Nessuna tipologia di richiesta trovata" : "Tipologie di richiesta trovate"
            };
        }

        public async Task<ServiceResponse<TipologiaTicketDto>> CreateTipologia(NuovaTipologiaTicketDto dto)
        {
            var tipologia = new TicketAnagrafica();
            dto.ApplicaA(tipologia);
            _context.TicketAnagrafiche.Add(tipologia);
            await _context.SaveChangesAsync();

            return new ServiceResponse<TipologiaTicketDto>
            {
                Data = TipologiaTicketDto.Da(tipologia),
                Message = "Tipologia di richiesta creata"
            };
        }

        public async Task<ServiceResponse<TipologiaTicketDto>> UpdateTipologia(int id, AggiornaTipologiaTicketDto dto)
        {
            var tipologia = await _context.TicketAnagrafiche.FirstOrDefaultAsync(t => t.Id == id);

            if (tipologia is null)
            {
                return new ServiceResponse<TipologiaTicketDto>
                {
                    Success = false,
                    Message = "Tipologia di richiesta non trovata"
                };
            }

            dto.ApplicaA(tipologia);
            await _context.SaveChangesAsync();

            return new ServiceResponse<TipologiaTicketDto>
            {
                Data = TipologiaTicketDto.Da(tipologia),
                Message = "Tipologia di richiesta aggiornata"
            };
        }
    }
}
