using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
using Electro.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize(Policy = "UserEnabled")]
    public class FatturazioneController : ControllerBase
    {
        private readonly IFatturazioneService fatturazione;

        public FatturazioneController(IFatturazioneService fatturazione)
        {
            this.fatturazione = fatturazione;
        }

        [HttpGet("profilo/fatturazione")]
        [Authorize(Roles = Ruolo.User)]
        public async Task<ActionResult<ServiceResponse<FatturazioneDto>>> GetMiei()
        {
            return this.Rispondi(await fatturazione.GetDati(User.IdUtente()));
        }

        [HttpPut("profilo/fatturazione")]
        [Authorize(Roles = Ruolo.User)]
        public async Task<ActionResult<ServiceResponse<FatturazioneDto>>> UpdateMiei(AggiornaFatturazioneDto dto)
        {
            return this.Rispondi(await fatturazione.UpdateDati(User.IdUtente(), dto));
        }

        [HttpGet("utenti/{id:int}/fatturazione")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<FatturazioneDto>>> GetDiUtente(int id)
        {
            return this.Rispondi(await fatturazione.GetDati(id));
        }
    }
}
