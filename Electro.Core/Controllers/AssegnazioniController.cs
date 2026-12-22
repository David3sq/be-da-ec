using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/ticket/{id:int}")]
    [Authorize(Policy = "UserEnabled")]
    [Authorize(Policy = "Admin")]
    public class AssegnazioniController : ControllerBase
    {
        private readonly IAssegnazioniService assegnazioni;

        public AssegnazioniController(IAssegnazioniService assegnazioni)
        {
            this.assegnazioni = assegnazioni;
        }

        [HttpPost("operatori")]
        public async Task<ActionResult<ServiceResponse<List<OperatoreDto>>>> Assegna(int id, AssegnaTecnicoDto dto)
        {
            return this.Rispondi(await assegnazioni.Assegna(id, dto));
        }

        [HttpDelete("operatori/{utenteId:int}")]
        public async Task<ActionResult<ServiceResponse<List<OperatoreDto>>>> Rimuovi(int id, int utenteId)
        {
            return this.Rispondi(await assegnazioni.Rimuovi(id, utenteId));
        }

        [HttpPut("responsabile")]
        public async Task<ActionResult<ServiceResponse<List<OperatoreDto>>>> ImpostaResponsabile(int id, AssegnaTecnicoDto dto)
        {
            return this.Rispondi(await assegnazioni.ImpostaResponsabile(id, dto));
        }
    }
}
