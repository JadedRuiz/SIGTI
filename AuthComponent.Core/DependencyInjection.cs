using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AuthComponent.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ISeguridadService, SeguridadService>();
            //services.AddScoped<IPlataformaService, PlataformasService>();
            services.AddScoped<IUserService, UserService>();
            //services.AddScoped<ICatologoService, CatalogoService>();
            //services.AddScoped<IArchivoService, ArchivoService>();
            services.AddScoped<IAccesoService, AccesoService>();
            services.AddScoped<IMultiFactorService, MultiFactorService>();
            services.AddMemoryCache();
            services.AddScoped<IThrottleService, ThrottleService>();

            return services;
        }
    }
}
