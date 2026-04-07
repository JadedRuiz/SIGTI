using AuthComponent.Core;
using AuthComponent.Core.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==================================================================
// 1. CONFIGURACIÓN INICIAL Y VARIABLES
// ==================================================================

// Dominios permitidos (CORS)
var allowedOrigins = new[]
{
    "http://localhost:5173",
    "http://localhost:5174",
    "http://127.0.0.1:5500",
    "https://auth.yucatan.gob.mx"
};

// Recuperar la Clave Secreta del appsettings.json
var jwtKey = builder.Configuration["Configuracion:Key"] ?? "ClaveSuperSecretaDeDesarrollo123456789";

// ==================================================================
// 2. INYECCIÓN DE SERVICIOS (CONTENEDOR)
// ==================================================================

// A) Servicios del Framework y API
builder.Services.AddControllers();
builder.Services.AddOpenApi(); // Para Scalar/Swagger
builder.Services.AddHttpContextAccessor(); // Necesario para leer IP y Headers en SeguridadService

// B) Capa de Datos (Entity Framework)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($">>> ConnectionString: {connStr}");

// C) Servicios de Lógica de Negocio (Core)
// Aquí se registran IAuthService, ISeguridadService, etc.
builder.Services.AddCoreServices();

// D) Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWidgets", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// E) SEGURIDAD: Configuración de JWT (Autenticación)
// Esto enseña a la API a leer y validar el Token Bearer
builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // True en producción
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

        ValidateIssuer = true,
        ValidIssuer = "AuthComponent",

        ValidateAudience = true,
        ValidAudience = "YucatanGob",

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// ==================================================================
// 3. CONSTRUCCIÓN DE LA APP
// ==================================================================
var app = builder.Build();

// ==================================================================
// 4. PIPELINE DE MIDDLEWARES (ORDEN IMPORTANTE)
// ==================================================================

// A) Entorno de Desarrollo (Documentación)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// B) Redirección y Archivos Estáticos
app.UseHttpsRedirection();

// C) CORS
app.UseCors("AllowWidgets");

// D) SEGURIDAD
app.UseAuthentication();
app.UseAuthorization();

// E) Mapeo de Endpoints
app.MapControllers();

// F) Ejecución
app.Run();