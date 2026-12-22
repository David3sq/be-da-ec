using Electro.Domain.Entities;
using Electro.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;

namespace Electro.Tests.Supporto
{
    public class ApiDiProva
    {
        private const string ImpostazioneChiave = "AppSettings:Token";

        private static readonly TimeSpan AttesaMassima = TimeSpan.FromSeconds(30);
        private static readonly string ChiaveCasuale = Convert.ToHexString(RandomNumberGenerator.GetBytes(64));

        private readonly HttpClient _http;

        private ApiDiProva(HttpClient http)
        {
            _http = http;
        }

        public static async Task<ApiDiProva> Avvia(Assembly programma)
        {
            var indirizzo = $"http://127.0.0.1:{PortaLibera()}";
            string[] argomenti =
            [
                $"--applicationName={programma.GetName().Name}",
                $"--contentRoot={AppContext.BaseDirectory}",
                "--environment=Test",
                $"--urls={indirizzo}",
                "--Mock=true",
                $"--{ImpostazioneChiave}={ChiaveCasuale}",
                "--Logging:LogLevel:Default=Error"
            ];
            var esecuzione = Task.Factory.StartNew(
                () => programma.EntryPoint!.Invoke(null, [argomenti]),
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default);
            var http = new HttpClient { BaseAddress = new Uri(indirizzo) };

            await AttendiAvvio(http, esecuzione);

            return new ApiDiProva(http);
        }

        public static string Token(int id, string ruolo, bool abilitato = true, string? chiave = null)
        {
            var configurazione = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { [ImpostazioneChiave] = chiave ?? ChiaveCasuale })
                .Build();

            return JwtTokenGenerator.CreateToken(
                new Utente { Id = id, Email = $"{ruolo}@example.com", Role = ruolo, IsEnabled = abilitato },
                configurazione);
        }

        public async Task<HttpResponseMessage> Chiama(string metodo, string via, string? token, object? corpo = null)
        {
            var richiesta = new HttpRequestMessage(new HttpMethod(metodo), via);

            if (metodo is "POST" or "PUT")
                richiesta.Content = JsonContent.Create(corpo ?? new { });

            if (token is not null)
                richiesta.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await _http.SendAsync(richiesta);
        }

        private static async Task AttendiAvvio(HttpClient http, Task esecuzione)
        {
            var limite = DateTime.UtcNow + AttesaMassima;

            while (DateTime.UtcNow < limite)
            {
                if (esecuzione.IsCompleted)
                    await esecuzione;

                try
                {
                    using var risposta = await http.GetAsync("/");
                    return;
                }
                catch (HttpRequestException)
                {
                    await Task.Delay(50);
                }
            }

            throw new TimeoutException("L'API di prova non è partita in tempo.");
        }

        private static int PortaLibera()
        {
            using var ascolto = new TcpListener(IPAddress.Loopback, 0);
            ascolto.Start();

            return ((IPEndPoint)ascolto.LocalEndpoint).Port;
        }
    }
}
