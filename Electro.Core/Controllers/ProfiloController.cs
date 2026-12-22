using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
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
            return this.Rispondi(await profilo.GetProfilo(User.IdUtente()));
        }

        [HttpPut]
        public async Task<ActionResult<ServiceResponse<ProfiloDto>>> UpdateProfilo(AggiornaProfiloDto dto)
        {
            return this.Rispondi(await profilo.UpdateProfilo(User.IdUtente(), dto));
        }
    }
}
