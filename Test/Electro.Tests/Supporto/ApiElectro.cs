using Electro.AuthJWT.Controllers;
using Electro.Core.Controllers;
using System.Reflection;
using Xunit;

namespace Electro.Tests.Supporto
{
    public class ApiElectro : IAsyncLifetime
    {
        public static readonly Assembly ProgrammaAuth = typeof(AuthController).Assembly;
        public static readonly Assembly ProgrammaCore = typeof(TicketController).Assembly;

        public ApiDiProva Auth { get; private set; } = null!;
        public ApiDiProva Core { get; private set; } = null!;

        public async Task InitializeAsync()
        {
            Auth = await ApiDiProva.Avvia(ProgrammaAuth);
            Core = await ApiDiProva.Avvia(ProgrammaCore);
        }

        public Task DisposeAsync() => Task.CompletedTask;
    }
}
