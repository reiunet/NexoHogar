using Core.Application.Interfaces;
using Core.Application.Services;
using Infrastructure.Repositories;
using Core.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);
// Inyección de dependencias
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();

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

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
