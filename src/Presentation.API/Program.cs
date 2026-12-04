using Core.Application.Interfaces;
using Core.Application.Services;
using Infrastructure.Repositories;
using Core.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);
// Inyección de dependencias
// Inyección de dependencias

// Scoped: una instancia por petición HTTP
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<ScopedOperation>();

// Transient: una instancia cada vez que se solicita
builder.Services.AddTransient<TransientOperation>();

// Singleton: una única instancia durante la vida de la aplicación
builder.Services.AddSingleton<SingletonOperation>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseMiddleware<Presentation.API.Middleware.ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");


// Endpoint de prueba: error 404
app.MapGet("/prueba-error/404", () =>
{
    throw new KeyNotFoundException("Contrato no encontrado.");
});

// Endpoint de prueba: error 400
app.MapGet("/prueba-error/400", () =>
{
    throw new InvalidOperationException("La operación solicitada no es válida.");
});

// Endpoint de prueba: error 500
app.MapGet("/prueba-error/500", () =>
{
    throw new Exception("Error interno de prueba.");
});

app.MapGet("/prueba-di", (IClienteService clienteService) =>
{
    var cliente = new Cliente
    {
        Nombre = "Cliente de prueba",
        DocumentoIdentidad = "12345678",
        Email = "prueba@nexohogar.com",
        Telefono = "600123456",
        Direccion = "Huelva"
    };

    clienteService.Agregar(cliente);

    return Results.Ok(clienteService.ObtenerTodos());
});

app.MapGet("/prueba-ciclos-vida", (
    TransientOperation transient1,
    TransientOperation transient2,
    ScopedOperation scoped1,
    ScopedOperation scoped2,
    SingletonOperation singleton1,
    SingletonOperation singleton2) =>
{
    return Results.Ok(new
    {
        Transient = new
        {
            Instancia1 = transient1.OperationId,
            Instancia2 = transient2.OperationId,
            SonIguales = transient1.OperationId == transient2.OperationId
        },

        Scoped = new
        {
            Instancia1 = scoped1.OperationId,
            Instancia2 = scoped2.OperationId,
            SonIguales = scoped1.OperationId == scoped2.OperationId
        },

        Singleton = new
        {
            Instancia1 = singleton1.OperationId,
            Instancia2 = singleton2.OperationId,
            SonIguales = singleton1.OperationId == singleton2.OperationId
        }
    });
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        status = "OK",
        project = "NexoHogar"
    });
});

app.Run();



record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
