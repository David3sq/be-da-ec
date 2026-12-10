using Electro.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "UserEnabled")]
    public class GetInfoImpianti : ControllerBase
    {
        // Senza un attributo HTTP esplicito Swagger non riesce a generare il documento (errore 500).
        [HttpGet]
        public Task<IActionResult> GetInfoImpiantiAsync()
        {
            // Implement your logic to retrieve information about "impianti" here
            // For example, you might call a service or access a database
            // Return a sample response for demonstration purposes
            var sampleResponse = new
            {
                Impianti = new[]
                {
                    new { Id = 1, Name = "Impianto A", Status = "Active" },
                    new { Id = 2, Name = "Impianto B", Status = "Inactive" }
                }
            };
            return Task.FromResult<IActionResult>(Ok(sampleResponse));
        }

    }
}
