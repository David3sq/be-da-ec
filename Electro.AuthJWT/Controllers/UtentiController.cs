using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
using Electro.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.AuthJWT.Controllers
{
    [ApiController]
    [Route("api/utenti")]
    [Authorize(Policy = "UserEnabled")]
    public class UtentiController : ControllerBase
    {
        private readonly IUtentiService utenti;

        public UtentiController(IUtentiService utenti)
        {
            this.utenti = utenti;
        }

        [HttpGet]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<PaginaDto<UtenteInfoDto>>>> GetElenco([FromQuery] FiltroUtentiDto filtro)
        {
            return this.Rispondi(await utenti.GetElenco(filtro));
        }

        [HttpPut("{id:int}/ruolo")]
        [Authorize(Policy = "Owner")]
        public async Task<ActionResult<ServiceResponse<UtenteInfoDto>>> CambiaRuolo(int id, CambiaRuoloDto dto)
        {
            return this.Rispondi(await utenti.CambiaRuolo(User.IdUtente(), id, dto));
        }
    }
}
