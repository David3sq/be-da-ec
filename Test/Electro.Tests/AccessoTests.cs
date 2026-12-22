using Electro.Mock.Data;
using Electro.Tests.Supporto;
using System.Net;
using Xunit;

namespace Electro.Tests
{
    public class AccessoTests : IClassFixture<ApiElectro>
    {
        private readonly ApiElectro _api;

        public AccessoTests(ApiElectro api)
        {
            _api = api;
        }

        [Theory]
        [InlineData("mario.rossi@example.com", HttpStatusCode.OK)]
        [InlineData(" Mario.Rossi@Example.com ", HttpStatusCode.OK)]
        [InlineData("mario.rossi", HttpStatusCode.BadRequest)]
        [InlineData("", HttpStatusCode.BadRequest)]
        public async Task SiEntraConLEmail(string email, HttpStatusCode atteso) =>
            Assert.Equal(atteso, await Invia("login", email, MockSeed.PasswordComune));

        [Theory]
        [InlineData("")]
        [InlineData("mario")]
        [InlineData("mario@example")]
        [InlineData("mario rossi@example.com")]
        public async Task UnEmailNonValidaNonSiRegistra(string email) =>
            Assert.Equal(HttpStatusCode.BadRequest, await Invia("register", email, MockSeed.PasswordComune));

        [Fact]
        public async Task UnEmailSiRegistraUnaVoltaSola()
        {
            Assert.Equal(HttpStatusCode.OK, await Invia("register", "nuova@example.com", MockSeed.PasswordComune));
            Assert.Equal(HttpStatusCode.BadRequest, await Invia("register", "Nuova@Example.com", MockSeed.PasswordComune));
        }

        private async Task<HttpStatusCode> Invia(string azione, string email, string password)
        {
            using var risposta = await _api.Auth.Chiama("POST", $"/api/auth/{azione}", null, new { email, password });

            return risposta.StatusCode;
        }
    }
}
