using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize(Policy = "UserEnabled")]
    public class PagamentiController : ControllerBase
    {
        private const int DimensioneMassima = 1024 * 1024;

        private readonly IPagamentiOnlineService pagamenti;

        public PagamentiController(IPagamentiOnlineService pagamenti)
        {
            this.pagamenti = pagamenti;
        }

        [HttpPost("ticket/{id:int}/pagamento-online")]
        [Authorize(Roles = Ruolo.User)]
        public async Task<ActionResult<ServiceResponse<PagamentoOnlineDto>>> Avvia(int id)
        {
            return this.Rispondi(await pagamenti.Avvia(User, id));
        }

        [HttpPost("pagamenti/webhook")]
        [AllowAnonymous]
        [RequestSizeLimit(DimensioneMassima)]
        public async Task<ActionResult<ServiceResponse<string>>> Conferma([FromHeader(Name = "Stripe-Signature")] string? firma)
        {
            using var lettore = new StreamReader(Request.Body);

            return this.Rispondi(await pagamenti.Conferma(await lettore.ReadToEndAsync(), firma));
        }
    }
}
