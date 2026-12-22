using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
using Electro.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/ticket")]
    [Authorize(Policy = "UserEnabled")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService ticket;

        public TicketController(ITicketService ticket)
        {
            this.ticket = ticket;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<PaginaDto<TicketElencoDto>>>> GetElenco([FromQuery] FiltroTicketDto filtro)
        {
            return this.Rispondi(await ticket.GetElenco(User, filtro));
        }

        [HttpPost]
        [Authorize(Roles = $"{Ruolo.User},{Ruolo.Admin},{Ruolo.Owner}")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> Apri(NuovoTicketDto dto)
        {
            return this.Rispondi(await ticket.Apri(User, dto));
        }

        [HttpGet("da-approvare")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<List<TicketElencoDto>>>> GetDaApprovare()
        {
            return Ok(await ticket.GetDaApprovare());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceResponse<TicketDto>>> GetDettaglio(int id)
        {
            return this.Rispondi(await ticket.GetDettaglio(User, id));
        }

        [HttpGet("{id:int}/costi")]
        public async Task<ActionResult<ServiceResponse<CostiTicketDto>>> GetCosti(int id)
        {
            return this.Rispondi(await ticket.GetCosti(User, id));
        }

        [HttpGet("{id:int}/bonifico")]
        [Authorize(Roles = $"{Ruolo.User},{Ruolo.Admin},{Ruolo.Owner}")]
        public async Task<ActionResult<ServiceResponse<BonificoDto>>> GetBonifico(int id)
        {
            return this.Rispondi(await ticket.GetBonifico(User, id));
        }

        [HttpPost("{id:int}/approva")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> Approva(int id, VersioneDto dto)
        {
            return this.Rispondi(await ticket.Approva(id, dto));
        }

        [HttpPost("{id:int}/rifiuta")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> Rifiuta(int id, RifiutaTicketDto dto)
        {
            return this.Rispondi(await ticket.Rifiuta(id, dto));
        }

        [HttpPost("{id:int}/annulla")]
        [Authorize(Roles = $"{Ruolo.User},{Ruolo.Admin},{Ruolo.Owner}")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> Annulla(int id, VersioneDto dto)
        {
            return this.Rispondi(await ticket.Annulla(User, id, dto));
        }

        [HttpPost("{id:int}/chiudi")]
        [Authorize(Policy = "Technician")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> Chiudi(int id, VersioneDto dto)
        {
            return this.Rispondi(await ticket.Chiudi(User, id, dto));
        }

        [HttpPost("{id:int}/conferma-importo")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> ConfermaImporto(int id, ConfermaImportoDto dto)
        {
            return this.Rispondi(await ticket.ConfermaImporto(id, dto));
        }

        [HttpPost("{id:int}/pagamenti")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> RegistraPagamento(int id, NuovoPagamentoDto dto)
        {
            return this.Rispondi(await ticket.RegistraPagamento(User.IdUtente(), id, dto));
        }
    }
}
