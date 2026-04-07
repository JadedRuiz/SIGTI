using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Infrastructure.ExternalServices;
using AuthComponent.Infrastructure.Persistence;
using AuthComponent.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuthComponent.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IAccesoRepository, AccesoRepository>();
            services.AddScoped<IPlataformasRepository, PlataformaRepository>();
            services.AddScoped<IMultifactorRepository, MultifactorRepository>();
            services.AddScoped<IBitacoraRepository, BitacoraRepository>();


            // ExternalServices
            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<ICryptoService, CryptoService>();
            services.AddScoped<IConfigService, ConfigService>();

            return services;
        }
    }
}
