using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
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

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceResponse<ImpiantoDto>>> GetDettaglio(int id)
        {
            return this.Rispondi(await impianti.GetDettaglio(User, id));
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<ImpiantoDto>>> CreateImpianto(NuovoImpiantoDto dto)
        {
            return this.Rispondi(await impianti.CreateImpianto(dto));
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<ImpiantoDto>>> UpdateImpianto(int id, AggiornaImpiantoDto dto)
        {
            return this.Rispondi(await impianti.UpdateImpianto(id, dto));
        }

        [HttpPost("{id:int}/dismetti")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<ImpiantoDto>>> Dismetti(int id, VersioneDto dto)
        {
            return this.Rispondi(await impianti.Dismetti(id, dto));
        }
    }
}
