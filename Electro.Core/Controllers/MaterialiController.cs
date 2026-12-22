using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/materiali")]
    [Authorize(Policy = "UserEnabled")]
    [Authorize(Policy = "Technician")]
    public class MaterialiController : ControllerBase
    {
        private readonly IMaterialiService materiali;

        public MaterialiController(IMaterialiService materiali)
        {
            this.materiali = materiali;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<MaterialeDto>>>> GetMateriali(string? cerca, bool? attivi)
        {
            return Ok(await materiali.GetMateriali(cerca, attivi ?? true));
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<MaterialeDto>>> CreateMateriale(NuovoMaterialeDto dto)
        {
            var response = await materiali.CreateMateriale(dto);

            if (response.Conflitto)
                return Conflict(response);

            return Ok(response);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<MaterialeDto>>> UpdateMateriale(int id, AggiornaMaterialeDto dto)
        {
            var response = await materiali.UpdateMateriale(id, dto);

            if (response.Conflitto)
                return Conflict(response);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
    }
}
