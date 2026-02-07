using AuthComponent.Core.Interfaces;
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
            services.AddScoped<IPlataformaService, PlataformasService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICatologoService, CatalogoService>();

            return services;
        }
    }
}
