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

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceResponse<ImpiantoDto>>> GetDettaglio(int id)
        {
            var response = await impianti.GetDettaglio(User, id);

            if (response.Vietato)
                return StatusCode(StatusCodes.Status403Forbidden, response);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<ImpiantoDto>>> CreateImpianto(NuovoImpiantoDto dto)
        {
            var response = await impianti.CreateImpianto(dto);

            if (response.Errori.Count > 0)
                return NonValido(response.Errori);

            return Ok(response);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<ImpiantoDto>>> UpdateImpianto(int id, AggiornaImpiantoDto dto)
        {
            var response = await impianti.UpdateImpianto(id, dto);

            if (response.Errori.Count > 0)
                return NonValido(response.Errori);

            if (response.Conflitto)
                return Conflict(response);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        private ActionResult NonValido(Dictionary<string, string> errori)
        {
            foreach (var (campo, messaggio) in errori)
                ModelState.AddModelError(campo, messaggio);

            return ValidationProblem(ModelState);
        }
    }
}
