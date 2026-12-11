using Presentation.API.Middleware;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Core.Application.Interfaces;
using Infrastructure.Repositories;
using Core.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios al contenedor
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// DbContext
builder.Services.AddDbContext<NexoHogarDbContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios (Inyección de Dependencias)
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ITecnicoRepository, TecnicoRepository>();
builder.Services.AddScoped<IContratoRepository, ContratoRepository>();
builder.Services.AddScoped<ICuadrillaRepository, CuadrillaRepository>();
builder.Services.AddScoped<IOrdenServicioRepository, OrdenServicioRepository>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
builder.Services.AddScoped<IHerramientaRepository, HerramientaRepository>();
builder.Services.AddScoped<IConsumoOrdenRepository, ConsumoOrdenRepository>();

// Servicios de Lógica de Negocio
builder.Services.AddScoped<KpiService>();
builder.Services.AddScoped<OrdenServicioValidator>();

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