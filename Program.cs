using BlazorApp.Components;
using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Features.Personas.Data;
using SistemaEscolar.Features.Personas.Interfaces;
using SistemaEscolar.Features.Personas.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar Blazor.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Obtener la cadena de conexión.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión.");

// Conectar con SQL Server.
builder.Services.AddDbContextFactory<PersonaDbContext>(
    options => options.UseSqlServer(connectionString));

// Registrar el servicio de personas.
builder.Services.AddScoped<IPersonaService, PersonaService>();

var app = builder.Build();

// Configuración de producción.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

// Configurar el componente principal.
app.MapGet("/", () => Results.LocalRedirect("/personas"));
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Iniciar la aplicación.
app.Run();