using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using System.Security.Claims;

namespace Electro.Mock.Services
{
    public class MockTipologieTicketService : ITipologieTicketService
    {
        private readonly MockDataStore _db;

        public MockTipologieTicketService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<List<TipologiaTicketDto>>> GetTipologie(ClaimsPrincipal chiamante)
        {
            lock (_db.Sync)
            {
                var tipologie = _db.TicketAnagrafiche.AsQueryable()
                    .VisibiliA(chiamante)
                    .AsEnumerable()
                    .OrderBy(t => t.Nome, StringComparer.InvariantCultureIgnoreCase)
                    .ThenBy(t => t.Id)
                    .Select(TipologiaTicketDto.Da)
                    .ToList();

                return Task.FromResult(new ServiceResponse<List<TipologiaTicketDto>>
                {
                    Data = tipologie,
                    Message = tipologie.Count == 0 ? "Nessuna tipologia di richiesta trovata" : "Tipologie di richiesta trovate"
                });
            }
        }

        public Task<ServiceResponse<TipologiaTicketDto>> CreateTipologia(NuovaTipologiaTicketDto dto)
        {
            lock (_db.Sync)
            {
                var tipologia = new TicketAnagrafica
                {
                    Id = _db.TicketAnagrafiche.Count == 0 ? 1 : _db.TicketAnagrafiche.Max(t => t.Id) + 1
                };
                dto.ApplicaA(tipologia);
                _db.TicketAnagrafiche.Add(tipologia);

                return Task.FromResult(new ServiceResponse<TipologiaTicketDto>
                {
                    Data = TipologiaTicketDto.Da(tipologia),
                    Message = "Tipologia di richiesta creata"
                });
            }
        }

        public Task<ServiceResponse<TipologiaTicketDto>> UpdateTipologia(int id, AggiornaTipologiaTicketDto dto)
        {
            lock (_db.Sync)
            {
                var tipologia = _db.TicketAnagrafiche.FirstOrDefault(t => t.Id == id);

                if (tipologia is null)
                {
                    return Task.FromResult(new ServiceResponse<TipologiaTicketDto>
                    {
                        Success = false,
                        Message = "Tipologia di richiesta non trovata"
                    });
                }

                dto.ApplicaA(tipologia);

                return Task.FromResult(new ServiceResponse<TipologiaTicketDto>
                {
                    Data = TipologiaTicketDto.Da(tipologia),
                    Message = "Tipologia di richiesta aggiornata"
                });
            }
        }
    }
}
