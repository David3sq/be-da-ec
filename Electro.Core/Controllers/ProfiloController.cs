using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/profilo")]
    [Authorize(Policy = "UserEnabled")]
    public class ProfiloController : ControllerBase
    {
        private readonly IProfiloService profilo;

        public ProfiloController(IProfiloService profilo)
        {
            this.profilo = profilo;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<ProfiloDto>>> GetProfilo()
        {
            var response = await profilo.GetProfilo(User.IdUtente());

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult<ServiceResponse<ProfiloDto>>> UpdateProfilo(AggiornaProfiloDto dto)
        {
            var response = await profilo.UpdateProfilo(User.IdUtente(), dto);

            if (response.Conflitto)
                return Conflict(response);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
    }
}
