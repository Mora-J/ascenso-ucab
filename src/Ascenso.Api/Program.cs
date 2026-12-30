using System.Text;
using System.Text.Json;
using Ascenso.Api.Configuration;
using Ascenso.Api.Middleware;
using Ascenso.Api.Services;
using Ascenso.Application;
using Ascenso.Application.Abstractions;
using Ascenso.Domain.Common;
using Ascenso.Infrastructure;
using Ascenso.Infrastructure.Adapters.Auth;
using Ascenso.Infrastructure.Persistence;
using Ascenso.Infrastructure.Persistence.Seeds;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

DotEnvLoader.LoadFromRepositoryRoot();

var builder = WebApplication.CreateBuilder(args);

StartupValidation.EnsureRequiredConfiguration(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, HttpContextCurrentUserService>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => string.IsNullOrWhiteSpace(kvp.Key)
                        ? "general"
                        : char.ToLowerInvariant(kvp.Key[0]) + kvp.Key[1..],
                    kvp => kvp.Value!.Errors
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "El valor proporcionado no tiene un formato válido."
                            : e.ErrorMessage)
                        .ToArray());

            var problem = new ValidationProblemDetails(errors)
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                Title = "Error de validación",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Los datos enviados contienen errores de validación.",
                Instance = context.HttpContext.Request.Path.Value ?? "/"
            };
            problem.Extensions["code"] = ErrorCodes.ValidacionEntrada;
            problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

            return new BadRequestObjectResult(problem)
            {
                ContentTypes = { "application/problem+json" }
            };
        };
    });

var corsRaw = builder.Configuration["Cors:AllowedOrigins"] ?? "http://localhost:3000";
var allowedOrigins = corsRaw
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AscensoWebPolicy", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
            .WithHeaders("Authorization", "Content-Type");
    });
});

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? new JwtOptions();

var problemJsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json; charset=utf-8";

                var problem = ProblemDetailsExceptionMiddleware.CreateProblemDetails(
                    StatusCodes.Status401Unauthorized,
                    "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                    "No autenticado",
                    "Se requiere un token JWT válido para acceder a este recurso.",
                    ErrorCodes.CredencialesInvalidas,
                    context.Request.Path.Value ?? "/",
                    context.HttpContext.TraceIdentifier);

                await context.Response.WriteAsync(JsonSerializer.Serialize(problem, problemJsonOptions));
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/problem+json; charset=utf-8";

                var problem = ProblemDetailsExceptionMiddleware.CreateProblemDetails(
                    StatusCodes.Status403Forbidden,
                    "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                    "Acceso denegado",
                    "No tiene permisos suficientes para acceder a este recurso.",
                    ErrorCodes.AccesoDenegado,
                    context.Request.Path.Value ?? "/",
                    context.HttpContext.TraceIdentifier);

                await context.Response.WriteAsync(JsonSerializer.Serialize(problem, problemJsonOptions));
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ASCENSO API — Nivel A",
        Version = "v1",
        Description = "API REST Clean/Hexagonal para la Plataforma de Becas y Ayudas Estudiantiles — Fundación Ascenso (UCAB)."
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Ingrese el token JWT en formato: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = JwtBearerDefaults.AuthenticationScheme
        }
    };

    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

// CORS debe ir ANTES del middleware de ProblemDetails para que las respuestas 4xx/5xx
// problem+json lleven Access-Control-Allow-Origin y el navegador pueda leer el detalle.
app.UseCors("AscensoWebPolicy");
app.UseMiddleware<ProblemDetailsExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ASCENSO API v1");
    });

    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program
{
}
