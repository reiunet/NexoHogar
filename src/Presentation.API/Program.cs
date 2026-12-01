using Presentation.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicios al contenedor
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 2. Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // <-- Mapea OpenAPI
}

// MIDDLEWARE
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// 4. Endpoint opcional
app.MapGet("/health", () => Results.Ok(new { status = "OK", project = "NexoHogar" }));

app.Run();