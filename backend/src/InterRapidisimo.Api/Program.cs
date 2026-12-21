using InterRapidisimo.Api.Configuracion;
using InterRapidisimo.Application;
using InterRapidisimo.Application.Puertos;
using InterRapidisimo.Infrastructure;
using InterRapidisimo.Infrastructure.Semilla;

var builder = WebApplication.CreateBuilder(args);

// ---------- Composición (raíz de dependencias) ----------
builder.Services.AddControllers();
builder.Services.AddProblemDetails(o =>
    o.CustomizeProblemDetails = c => c.ProblemDetails.Extensions["traceId"] = c.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<ManejadorGlobalExcepciones>();

builder.Services.AddApplication();                         // casos de uso (puertos de entrada)
builder.Services.AddInfrastructure(builder.Configuration); // adaptadores de salida (BD, hash, JWT)

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActualHttp>();

builder.Services.AddSeguridadJwt(builder.Configuration);
builder.Services.AddSwaggerConJwt();

const string PoliticaCors = "Frontend";
builder.Services.AddCors(o => o.AddPolicy(PoliticaCors, p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? ["http://localhost:4200"])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// ---------- Data Seeding idempotente (solo inserción) ----------
await app.Services.InicializarBaseDatosAsync();

// ---------- Pipeline HTTP ----------
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/swagger/v1/swagger.json", "Inter Rapidísimo v1");
    o.DocumentTitle = "Inter Rapidísimo – API";
});

app.UseCors(PoliticaCors);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).AllowAnonymous().ExcludeFromDescription();

app.Run();
