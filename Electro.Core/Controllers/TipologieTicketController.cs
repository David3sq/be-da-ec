using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/tipologie-ticket")]
    [Authorize(Policy = "UserEnabled")]
    public class TipologieTicketController : ControllerBase
    {
        private readonly ITipologieTicketService tipologieTicket;

        public TipologieTicketController(ITipologieTicketService tipologieTicket)
        {
            this.tipologieTicket = tipologieTicket;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<TipologiaTicketDto>>>> GetTipologie()
        {
            return Ok(await tipologieTicket.GetTipologie(User));
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TipologiaTicketDto>>> CreateTipologia(NuovaTipologiaTicketDto dto)
        {
            return Ok(await tipologieTicket.CreateTipologia(dto));
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TipologiaTicketDto>>> UpdateTipologia(int id, AggiornaTipologiaTicketDto dto)
        {
            var response = await tipologieTicket.UpdateTipologia(id, dto);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
    }
}
