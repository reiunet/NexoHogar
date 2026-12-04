using Presentation.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Servicios al contenedor
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<Core.Application.Interfaces.IClienteRepository, Core.Application.Services.ClienteService>();

var app = builder.Build();

// Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// MIDDLEWARE
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Endpoints
app.MapGet("/health", () => Results.Ok(new { status = "OK", project = "NexoHogar" }));

app.Run();