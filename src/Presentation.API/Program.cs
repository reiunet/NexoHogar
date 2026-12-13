using Presentation.API.Middleware;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Core.Application.Interfaces;
using Infrastructure.Repositories;
using Core.Application.Services;
using Infrastructure.Security;
using Core.Application.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Core.Application.Validators.Material;
using Core.Application.Validators.Herramienta;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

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


// Seguridad - Fase 3
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<UsuarioSeeder>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddValidatorsFromAssemblyContaining<CrearMaterialValidator>();
builder.Services.AddFluentValidationAutoValidation();

var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "No se encontró la configuración JWT.");

var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,

            IssuerSigningKey = new SymmetricSecurityKey(key),

            ClockSkew = TimeSpan.Zero
        };

        //Manejo de errores 401 y 403 en formato RFC 7807
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/problem+json";

                var problemDetails = new
                {
                    type = "https://httpstatuses.com/401",
                    title = "No Autorizado",
                    status = 401,
                    detail = "Debe iniciar sesión para acceder a este recurso.",
                    instance = context.Request.Path.Value,
                    traceId = context.HttpContext.TraceIdentifier
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = 403;
                context.Response.ContentType = "application/problem+json";

                var problemDetails = new
                {
                    type = "https://httpstatuses.com/403",
                    title = "Prohibido",
                    status = 403,
                    detail = "No tiene los permisos necesarios para realizar esta acción.",
                    instance = context.Request.Path.Value,
                    traceId = context.HttpContext.TraceIdentifier
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        };
    });

builder.Services.AddCors(options => {
    options.AddPolicy("AllowReact", builder => {
        builder.WithOrigins("http://localhost:5173")
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider
        .GetRequiredService<UsuarioSeeder>();

    await seeder.SeedAsync();
}

// Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// MIDDLEWARE

// MIDDLEWARE
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseCors("AllowReact");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


// Endpoints
app.MapGet("/health", () => Results.Ok(new { status = "OK", project = "NexoHogar" }));

app.Run();