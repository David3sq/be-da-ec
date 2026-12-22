using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/impianti")]
    [Authorize(Policy = "UserEnabled")]
    public class ImpiantiController : ControllerBase
    {
        private readonly IImpiantiService impianti;

        public ImpiantiController(IImpiantiService impianti)
        {
            this.impianti = impianti;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<ImpiantoElencoDto>>>> GetElenco([FromQuery] FiltroImpiantiDto filtro)
        {
            return Ok(await impianti.GetElenco(User, filtro));
        }
    }
}
