using Electro.Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Electro.Infrastructure.Extensions
{
    public static class RisposteExtensions
    {
        public static ActionResult Rispondi<T>(this ControllerBase controller, ServiceResponse<T> response)
        {
            if (response.Errori.Count > 0)
            {
                foreach (var (campo, messaggio) in response.Errori)
                    controller.ModelState.AddModelError(campo, messaggio);

                return controller.ValidationProblem(controller.ModelState);
            }

            if (response.Vietato)
                return controller.StatusCode(StatusCodes.Status403Forbidden, response);

            if (response.Conflitto)
                return controller.Conflict(response);

            if (response.Indisponibile)
                return controller.StatusCode(StatusCodes.Status503ServiceUnavailable, response);

            if (!response.Success)
                return controller.NotFound(response);

            return controller.Ok(response);
        }
    }
}
