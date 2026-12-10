using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Electro.AuthJWT.Services;
using Electro.Domain.Interfaces;
using Electro.Infrastructure.Extensions;
using Electro.Mock.Data;
using Electro.Mock.Services;

// Nome della policy CORS usata solo in sviluppo.
const string DevCorsPolicy = "ElectroDevCors";

var builder = WebApplication.CreateBuilder(args);

// Configurazione dei servizi nel container.

// Registrazione del contesto DB con SQL Server
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

// Flag "Mock" (appsettings): se true i servizi rispondono con i dati finti di Test/Electro.Mock.
// Il contesto DB resta registrato ma non viene mai usato, quindi SQL Server non serve.
var useMock = builder.Configuration.GetValue<bool>("Mock");

if (useMock)
{
    builder.Services.AddSingleton<MockDataStore>();
    builder.Services.AddScoped<IAuthService, MockAuthService>();
}
else
{
    builder.Services.AddScoped<IAuthService, AuthService>();
}

builder.Services.AddAutoMapper(typeof(Program));

// CORS: serve solo al client Flutter Web. E' solo a scopo di testing in sviluppo, non va usato in produzione.
builder.Services.AddCors(options =>
{
    options.AddPolicy(DevCorsPolicy, policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Electro API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Formato token: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configura l'autenticazione JWT
builder.Services.JwtConfiguration(builder.Configuration);

// Iniezione delle policy di autorizzazione tramite le estensioni definite in InfrastructureExtensions
builder.Services.AddPolicy(builder.Configuration);

var app = builder.Build();

if (useMock)
{
    app.Logger.LogWarning("Modalita' MOCK attiva: i dati arrivano da Electro.Mock, il database non viene usato.");
}

// Configurazione della pipeline HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Prima di UseAuthentication: la preflight OPTIONS arriva senza header
// Authorization e verrebbe respinta dall'autenticazione.
if (app.Environment.IsDevelopment())
{
    app.UseCors(DevCorsPolicy);
}

// Abilita i middleware di autenticazione e autorizzazione.
app.UseAuthentication();
app.UseAuthorization();

// Mappa i controller per gestire le richieste.
app.MapControllers();

app.Run();
