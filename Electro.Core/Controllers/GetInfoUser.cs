using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "UserEnabled")]
    public class GetInfoUser : ControllerBase
    {
        // Interfaccia: in base al flag "Mock" arriva il servizio reale o quello mock.
        private readonly IInfoUserServices info;

        public GetInfoUser(IInfoUserServices info)
        {
            this.info = info;
        }

        // Info di un utente qualsiasi: policy "Admin" definita in InfrastructureExtensions.
        [HttpGet("{id:int}")]
        [Authorize(Policy = "Admin")]
        public async Task<ActionResult<ServiceResponse<UtenteInfoDto?>>> ById(int id)
        {
            var response = await info.GetInfo(id);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [HttpGet("GetInfoDisabletUser")]
        [Authorize(Policy = "User")]
        public async Task<ActionResult<ServiceResponse<List<UtenteInfoDto?>>>> GetInfoDisabletUser()
        {
            var response = await info.GetInfoDisabledUser();
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }
    }
}
