using AuthComponent.Admin.Core.Guard;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;

namespace AuthComponent.Admin.Core.Services
{
    public static class ServiceExtension
    {
        public static void AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            var baseUrl = new Uri(configuration["ApiSettings:BaseUrl"] ?? "");

            void ConfigureClient(HttpClient client) => client.BaseAddress = baseUrl;

            // Registramos los servicios
            services.AddHttpClient<IAuthService, AuthService>(ConfigureClient).AddHttpMessageHandler<AuthHandler>();
            services.AddHttpClient<IUserService, UserService>(ConfigureClient).AddHttpMessageHandler<AuthHandler>();
            services.AddHttpClient<IPlataformaService, PlataformaService>(ConfigureClient).AddHttpMessageHandler<AuthHandler>();
            services.AddHttpClient<ICatalogoService, CatalogoService>(ConfigureClient).AddHttpMessageHandler<AuthHandler>();
            services.AddHttpClient<ICatalogoService, CatalogoService>(ConfigureClient).AddHttpMessageHandler<AuthHandler>();
            services.AddHttpClient<IFileExplorerService, FileExplorerService>(ConfigureClient).AddHttpMessageHandler<AuthHandler>();


            services.AddTransient<PlataformaIntViewModel>();
        }
    }
}
