using AuthComponent.Core;
using AuthComponent.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==================================================================
// 1. VARIABLES DE CONFIGURACIÓN
// ==================================================================
var jwtKey = builder.Configuration["Configuracion:Key"]
    ?? throw new InvalidOperationException("JWT Key no configurada.");

var allowedOrigins = new[]
{
    "http://localhost:5173",
    "http://localhost:5174",
    "http://127.0.0.1:5500",
    "https://auth.yucatan.gob.mx"
};

// ==================================================================
// 2. SERVICIOS
// ==================================================================
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();

builder.Services.AddCoreServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWidgets", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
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
// 3. PIPELINE
// ==================================================================
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("AllowWidgets");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();