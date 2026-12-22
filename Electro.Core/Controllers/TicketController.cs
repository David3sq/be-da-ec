using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
using Electro.Domain.Shared;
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
            return Ok(await ticket.GetElenco(User, filtro));
        }

        [HttpPost]
        [Authorize(Roles = $"{Ruolo.User},{Ruolo.Admin},{Ruolo.Owner}")]
        public async Task<ActionResult<ServiceResponse<TicketElencoDto>>> Apri(NuovoTicketDto dto)
        {
            return this.Rispondi(await ticket.Apri(User, dto));
        }
    }
}
