using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces.Repositorios;
using TaskManager.Application.Interfaces.Servicios;
using TaskManager.Application.Servicios;
using TaskManager.Infrastructure.Persistencia;
using TaskManager.Infrastructure.Persistencia.Inicializacion;
using TaskManager.Infrastructure.Repositorios;

var constructor = WebApplication.CreateBuilder(args);

// Controladores y generación del documento OpenAPI.
constructor.Services.AddControllers();
constructor.Services.AddOpenApi();

var cadenaConexion = constructor.Configuration
    .GetConnectionString("BaseDatos")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'BaseDatos'.");

// Entity Framework y SQL Server.
constructor.Services.AddDbContext<GestionTareasDbContext>(opciones =>
{
    opciones.UseSqlServer(
        cadenaConexion,
        opcionesSqlServer =>
        {
            // Reintenta la conexión si SQL Server todavía está iniciando en Docker.
            opcionesSqlServer.EnableRetryOnFailure();
        });

    opciones.UseSeeding((contexto, _) =>
    {
        DatosIniciales.Sembrar(contexto);
    });

    opciones.UseAsyncSeeding(async (
        contexto,
        _,
        cancellationToken) =>
    {
        await DatosIniciales.SembrarAsync(
            contexto,
            cancellationToken);
    });
});

// Repositorios.
constructor.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
constructor.Services.AddScoped<ITareaRepositorio, TareaRepositorio>();

// Servicios.
constructor.Services.AddScoped<IUsuarioServicio, UsuarioServicio>();
constructor.Services.AddScoped<ITareaServicio, TareaServicio>();

var aplicacion = constructor.Build();

// Aplica las migraciones pendientes y luego inserta los datos iniciales.
await using (var alcance = aplicacion.Services.CreateAsyncScope())
{
    var contexto = alcance.ServiceProvider
        .GetRequiredService<GestionTareasDbContext>();

    await contexto.Database.MigrateAsync();
}

// Documento OpenAPI utilizado por Swagger UI.
aplicacion.MapOpenApi("/api-docs/{documentName}.json");

// Swagger UI disponible en /api-docs.
aplicacion.UseSwaggerUI(opciones =>
{
    opciones.SwaggerEndpoint(
        "/api-docs/v1.json",
        "API de Gestión de Tareas v1");

    opciones.RoutePrefix = "api-docs";
    opciones.DocumentTitle = "API de Gestión de Tareas";
});

aplicacion.MapControllers();

aplicacion.Run();