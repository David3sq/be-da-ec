using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/tipi-impianto")]
    [Authorize(Policy = "UserEnabled")]
    public class TipiImpiantoController : ControllerBase
    {
        private readonly ITipiImpiantoService tipiImpianto;

        public TipiImpiantoController(ITipiImpiantoService tipiImpianto)
        {
            this.tipiImpianto = tipiImpianto;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<TipoImpiantoDto>>>> GetTipi()
        {
            return Ok(await tipiImpianto.GetTipi(User));
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TipoImpiantoDto>>> CreateTipo(NuovoTipoImpiantoDto dto)
        {
            return Ok(await tipiImpianto.CreateTipo(dto));
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<TipoImpiantoDto>>> UpdateTipo(int id, AggiornaTipoImpiantoDto dto)
        {
            var response = await tipiImpianto.UpdateTipo(id, dto);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
    }
}
