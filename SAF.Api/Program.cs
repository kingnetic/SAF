using SAF.Api.Extensions;
using SAF.Application;
using SAF.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// --- Configuración de Servicios (Dependency Injection) ---
builder.Services.AddPresentationServices();
builder.Services.AddAuthenticationConfiguration(builder.Configuration); // JWT Config
builder.Services.AddSwaggerConfiguration();
builder.Services.AddRateLimitingConfiguration();
builder.Services.AddCorsConfiguration();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

// --- Configuración del Pipeline (Middlewares) ---
app.UseCustomMiddlewares();      // Error Handling & Rate Limiting
app.UseSwaggerMiddleware();      // Swagger (solo devuelve en dev)
app.UseSecurityMiddlewares();    // Headers, CORS, HTTPS, HSTS

app.UseAuthentication();         // Middleware de Autenticación
app.UseAuthorization();

app.MapControllers();

app.Run();
