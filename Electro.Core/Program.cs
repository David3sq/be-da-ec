using Electro.Core.Services;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Extensions;
using Electro.Mock.Data;
using Electro.Mock.Services;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;

// Nome della policy CORS usata solo in sviluppo.
const string DevCorsPolicy = "ElectroDevCors";

var builder = WebApplication.CreateBuilder(args);

// Configurazione dei servizi nel container.

// Registrazione del contesto DB (ElectroContext) con SQL Server.
// La connection string arriva da ConnectionStrings:DefaultConnection.
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Servizi applicativi di Electro.Core.
// Flag "Mock" (appsettings): se true i servizi rispondono con i dati finti di Test/Electro.Mock.
// Il contesto DB resta registrato ma non viene mai usato, quindi SQL Server non serve.
var useMock = builder.Configuration.GetValue<bool>("Mock");

if (useMock)
{
    builder.Services.AddSingleton<MockDataStore>();
    builder.Services.AddScoped<IProfiloService, MockProfiloService>();
    builder.Services.AddScoped<IFatturazioneService, MockFatturazioneService>();
    builder.Services.AddScoped<IPagamentiOnlineService, MockPagamentiOnlineService>();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<IMaterialiService, MockMaterialiService>();
    builder.Services.AddScoped<ITicketService, MockTicketService>();
    builder.Services.AddScoped<IImpiantiService, MockImpiantiService>();
    builder.Services.AddScoped<ITipiImpiantoService, MockTipiImpiantoService>();
    builder.Services.AddScoped<ITipologieTicketService, MockTipologieTicketService>();
    builder.Services.AddScoped<IAssegnazioniService, MockAssegnazioniService>();
    builder.Services.AddScoped<IOperazioniService, MockOperazioniService>();
}
else
{
    builder.Services.AddSingleton(CoordinateBancarie.Da(builder.Configuration["Bonifico:Intestatario"], builder.Configuration["Bonifico:Iban"]));
    builder.Services.AddScoped<IProfiloService, ProfiloService>();
    builder.Services.AddScoped<IFatturazioneService, FatturazioneService>();
    builder.Services.AddScoped<IPagamentiOnlineService, PagamentiOnlineService>();
    builder.Services.AddHttpClient<IProviderPagamenti, StripePagamenti>();
    builder.Services.AddScoped<IMaterialiService, MaterialiService>();
    builder.Services.AddScoped<ITicketService, TicketService>();
    builder.Services.AddScoped<IImpiantiService, ImpiantiService>();
    builder.Services.AddScoped<ITipiImpiantoService, TipiImpiantoService>();
    builder.Services.AddScoped<ITipologieTicketService, TipologieTicketService>();
    builder.Services.AddScoped<IAssegnazioniService, AssegnazioniService>();
    builder.Services.AddScoped<IOperazioniService, OperazioniService>();
}

// CORS: serve solo al client Flutter Web. Su desktop e su emulatore Android
// non c'e' un browser di mezzo, quindi non c'e' nessuna preflight da superare.
// In produzione elencare le origini note con .WithOrigins(...).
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
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Electro Core API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Formato token: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// Validazione del token JWT emesso da Electro.AuthJWT.
// La chiave (AppSettings:Token) deve essere identica a quella di Electro.AuthJWT,
// altrimenti la firma non viene riconosciuta e ogni richiesta torna 401.
builder.Services.JwtConfiguration(builder.Configuration);

// Iniezione delle policy di autorizzazione definite in InfrastructureExtensions.
builder.Services.AddPolicy(builder.Configuration);

var app = builder.Build();

if (useMock)
{
    app.Logger.LogWarning("Modalita' MOCK attiva: i dati arrivano da Electro.Mock, il database non viene usato.");

    app.MapGet(MockPagamentiOnlineService.Pagina + "/{ticketId:int}", (int ticketId, MockDataStore db) => MockPagamentiOnlineService.Paga(db, ticketId))
        .ExcludeFromDescription();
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
