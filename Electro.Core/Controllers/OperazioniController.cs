using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/operazioni")]
    [Authorize(Policy = "UserEnabled")]
    [Authorize(Policy = "Technician")]
    public class OperazioniController : ControllerBase
    {
        private readonly IOperazioniService operazioni;

        public OperazioniController(IOperazioniService operazioni)
        {
            this.operazioni = operazioni;
        }

        [HttpPost("/api/ticket/{ticketId:int}/operazioni")]
        public async Task<ActionResult<ServiceResponse<OperazioneDto>>> CreateOperazione(int ticketId, NuovaOperazioneDto dto)
        {
            return this.Rispondi(await operazioni.CreateOperazione(User, ticketId, dto));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ServiceResponse<OperazioneDto>>> UpdateOperazione(int id, AggiornaOperazioneDto dto)
        {
            return this.Rispondi(await operazioni.UpdateOperazione(User, id, dto));
        }

        [HttpPost("{id:int}/completa")]
        public async Task<ActionResult<ServiceResponse<OperazioneDto>>> CompletaOperazione(int id, CompletaOperazioneDto dto)
        {
            return this.Rispondi(await operazioni.CompletaOperazione(User, id, dto));
        }

        [HttpGet("{id:int}/materiali")]
        public async Task<ActionResult<ServiceResponse<List<MaterialeUtilizzatoDto>>>> GetMateriali(int id)
        {
            return this.Rispondi(await operazioni.GetMateriali(User, id));
        }

        [HttpPost("{id:int}/materiali")]
        public async Task<ActionResult<ServiceResponse<OperazioneDto>>> AggiungiMateriale(int id, NuovoMaterialeUtilizzatoDto dto)
        {
            return this.Rispondi(await operazioni.AggiungiMateriale(User, id, dto));
        }

        [HttpDelete("{id:int}/materiali/{rigaId:int}")]
        public async Task<ActionResult<ServiceResponse<OperazioneDto>>> RimuoviMateriale(int id, int rigaId)
        {
            return this.Rispondi(await operazioni.RimuoviMateriale(User, id, rigaId));
        }
    }
}
