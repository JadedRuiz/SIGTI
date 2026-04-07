using AuthComponent.Core.Data;
using AuthComponent.Core.Services;
using Microsoft.EntityFrameworkCore;
using AuthComponent.Core.Interfaces.Services;

var builder = WebApplication.CreateBuilder(args);

// A) Servicios del Framework y API
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor(); // Necesario para leer IP y Headers en SeguridadService

// B) Capa de Datos (Entity Framework)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($">>> ConnectionString: {connStr}");

// C) Definicion de Interfaz con Service
builder.Services.AddScoped<IFileAccessService, FileAccessService>();

// D) Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();
