using Presentation.API.Middleware;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Servicios al contenedor
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<Core.Application.Interfaces.IClienteRepository, Infrastructure.Repositories.ClienteRepository>();
builder.Services.AddScoped<Core.Application.Interfaces.ITecnicoRepository, Infrastructure.Repositories.TecnicoRepository>();
builder.Services.AddDbContext<NexoHogarDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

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