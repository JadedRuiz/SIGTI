using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Catalogo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static AuthComponent.Shared.Constants.DiccionarioMensajes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AuthComponent.Core.Data.Configurations
{
    public class CatalogoConfiguracion :
        IEntityTypeConfiguration<Ambientes>,
        IEntityTypeConfiguration<Estatus>,
        IEntityTypeConfiguration<Dependencias>,
        IEntityTypeConfiguration<Departamentos>,
        IEntityTypeConfiguration<Tecnologias>,
        IEntityTypeConfiguration<Carpetas>,
        IEntityTypeConfiguration<Archivos>,
        IEntityTypeConfiguration<DobleFactor>,
        IEntityTypeConfiguration<Menus>,
        IEntityTypeConfiguration<Permisos>,
        IEntityTypeConfiguration<Componentes>
    {
        public void Configure(EntityTypeBuilder<Ambientes> builder)
        {
            builder.ToTable("Ambientes", "Catalogo");
            builder.HasData(
                new Ambientes { Id = 1, Nombre = "Desarrollo", Siglas = "DEV", HexColor = "#006400" },
                new Ambientes { Id = 2, Nombre = "Pruebas", Siglas = "QA", HexColor = "#ffc107" },
                new Ambientes { Id = 3, Nombre = "Producción", Siglas = "PROD", HexColor = "#dc3545" }
            );
        }
        public void Configure(EntityTypeBuilder<Estatus> builder)
        {
            builder.ToTable("Estatus", "Catalogo");
            builder.HasData(
                new Estatus { Id = 1, Nombre = "Activa", Tipo = "P", HexColor = "#006400" },
                new Estatus { Id = 2, Nombre = "Mantenimiento", Tipo = "P", HexColor = "#ffc107" },
                new Estatus { Id = 3, Nombre = "Depreciada", Tipo = "P", HexColor = "#6c757d" },
                new Estatus { Id = 4, Nombre = "Fuera de servicio", Tipo = "P", HexColor = "#dc3545" }
            );
        }
        public void Configure(EntityTypeBuilder<Dependencias> builder)
        {
            builder.ToTable("Dependencias", "Catalogo");
            builder.HasData(
                new Dependencias { Id = 1, Nombre = "Secretaría de Técnologías de la Información y Comunicaciones", Siglas = "STIC" }
            );
        }
        public void Configure(EntityTypeBuilder<Departamentos> builder)
        {
            builder.ToTable("Departamentos", "Catalogo");
            builder.HasOne(d => d.Dependencia)
                   .WithMany()
                   .HasForeignKey(d => d.DependenciaId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasData(
                new Departamentos { Id = 1, DependenciaId = 1, Nombre = "Dirección de desa. de plataformas | Departamento Web y Aplicaciones", Siglas = "DDP|DWA" }
             );
        }
        public void Configure(EntityTypeBuilder<Tecnologias> builder)
        {
            builder.ToTable("Tecnologias", "Catalogo");
            builder.HasData(
                new Tecnologias { Id = 1, Nombre = "ASP.NET Core", Tipo = "L", Version = "10", HexColor = "#007ACC", Activo = true },
                new Tecnologias { Id = 2, Nombre = "Windows Server", Tipo = "SV", Version = "2019", HexColor = "#68217A", Activo = true },
                new Tecnologias { Id = 3, Nombre = "SQL Server", Tipo = "BD", Version = "2019", HexColor = "#CC2927", Activo = true },
                new Tecnologias { Id = 4, Nombre = "PHP", Tipo = "L", Version = "8.2", HexColor = "#777BB4", Activo = true }
            );
        }
        public void Configure(EntityTypeBuilder<Carpetas> builder)
        {
            builder.ToTable("Carpetas", "Catalogo");
            builder.HasOne(c => c.Padre)
                  .WithMany(c => c.Subcarpetas)
                  .HasForeignKey(c => c.PadreId)
                  .OnDelete(DeleteBehavior.Restrict);
            builder.HasData(
                new Carpetas { Id = 1, Nombre = "Raiz", RutaRelativa = "/SIGIY", Publico = true },
                new Carpetas { Id = 2, Nombre = "Iconos", RutaRelativa = "/SIGIY/Iconos", PadreId = 1, Publico = true }
            );
        }
        public void Configure(EntityTypeBuilder<Archivos> builder)
        {
            builder.ToTable("Archivos", "Catalogo");
            builder.HasOne(a => a.Carpeta)
                 .WithMany(c => c.Archivos)
                 .HasForeignKey(a => a.CarpetaId)
                 .OnDelete(DeleteBehavior.Cascade);
            builder.HasData(
               new Archivos { Id = 1, Nombre = "icono-aspnetcore.png", RutaFisica = "/SIGIY/Iconos/icono-aspnetcore.png", TipoArchivo = "image/png", Tamaño = "15 Kb", CarpetaId = 2 },
               new Archivos { Id = 2, Nombre = "icono-windowsserver.png", RutaFisica = "/SIGIY/Iconos/icono-windowsserver.png", TipoArchivo = "image/png", Tamaño = "20 Kb", CarpetaId = 2 },
               new Archivos { Id = 3, Nombre = "icono-sqlserver.png", RutaFisica = "/SIGIY/Iconos/icono-sqlserver.png", TipoArchivo = "image/png", Tamaño = "18 Kb", CarpetaId = 2 },
               new Archivos { Id = 4, Nombre = "icono-php.png", RutaFisica = "/SIGIY/Iconos/icono-php.png", TipoArchivo = "image/png", Tamaño = "12 Kb", CarpetaId = 2 }
           );
        }
        public void Configure(EntityTypeBuilder<DobleFactor> builder)
        {
            builder.ToTable("DobleFactor", "Catalogo");
            builder.HasData(
                new DobleFactor { Id = 1, Nombre = "Auntenticación por correo electrónico", Clave = "2FA_CORREO", Descripcion = "Aúntentificación por código via correo electrónico", Activo = true },
                new DobleFactor { Id = 2, Nombre = "Auntenticación por app de doble factor", Clave = "2FA_OTP", Descripcion = "Aúntentificación por aplicación (Google Authenticator, Microsoft Authenticator)", Activo = true },
                new DobleFactor { Id = 3, Nombre = "Auntenticación por código de recuperación", Clave = "2FA_CODES", Descripcion = "Aúntentificación por código de recuperación", Activo = true }
            );
        }
        public void Configure(EntityTypeBuilder<Menus> builder)
        {
            builder.ToTable("Menus", "Catalogo");
            builder.HasOne(m => m.Plataforma)
                .WithMany()
                .HasForeignKey(m => m.IdPlataforma)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(m => m.Padre)
                .WithMany(m => m.Submenus)
                .HasForeignKey(m => m.IdPadre)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasData(
                new Menus { Id = 1, Titulo = "Plataformas", Tag = "PlataformasPage", Icono = "\uE7F4", IdPlataforma = 1 },
                new Menus { Id = 2, Titulo = "Archivos", Tag = "ArchivosPage", Icono = "\uEC50", IdPlataforma = 1 },
                new Menus { Id = 3, Titulo = "Cátalogos", Tag = "CatalogosPage", Icono = "\uE8F1", IdPlataforma = 1 },
                // Plataformas
                new Menus
                {
                    Id = 4,
                    Titulo = "Plataformas Internas",
                    Tag = "PlataformasIntPage",
                    Descripcion = "Muestra la información principal de todas las plataformas internas dadas de alta.",
                    IdPlataforma = 1,
                    IdPadre = 1,
                    Imagen = "ms-appx:///Assets/Icons/plataforma_int_ico.png"
                },
                new Menus
                {
                    Id = 5,
                    Titulo = "Plataformas de Auntenticación",
                    Tag = "PlataformasAuthPage",
                    Descripcion = "Muestra la información principal de todas las plataformas de auntenticación dadas de alta.",
                    IdPlataforma = 1,
                    IdPadre = 1,
                    Imagen = "ms-appx:///Assets/Icons/plataforma_auth_ico.png"
                },
                // Catalogos
                new Menus
                {
                    Id = 6,
                    Titulo = "Ambientes",
                    Tag = "AmbientesPage",
                    Descripcion = "Muestra el catálogo completo de los ambientes de desarrollo",
                    IdPlataforma = 1,
                    IdPadre = 3,
                    Imagen = "ms-appx:///Assets/Icons/catalogo_ambiente.png"
                },
                new Menus
                {
                    Id = 7,
                    Titulo = "Dependencias",
                    Tag = "DependenciasPage",
                    Descripcion = "Muestra el catálogo completo de las dependencias del sistema",
                    IdPlataforma = 1,
                    IdPadre = 3,
                    Imagen = "ms-appx:///Assets/Icons/catalogo_dependencias.png"
                },
                new Menus
                {
                    Id = 8,
                    Titulo = "Estatus",
                    Tag = "EstatusPage",
                    Descripcion = "Muestra el catálogo completo de los estatus del sistema",
                    IdPlataforma = 1,
                    IdPadre = 3,
                    Imagen = "ms-appx:///Assets/Icons/catalogo_estatus.png"
                },
                new Menus
                {
                    Id = 9,
                    Titulo = "Doble Factor",
                    Tag = "DobleFactorPage",
                    Descripcion = "Muestra el catálogo completo de los metodos de doble factor disponibles en el sistema",
                    IdPlataforma = 1,
                    IdPadre = 3,
                    Imagen = "ms-appx:///Assets/Icons/catalogo_doblefactor.png"
                },
                new Menus
                {
                    Id = 10,
                    Titulo = "Tecnologías",
                    Tag = "TecnologiasPage",
                    Descripcion = "Muestra el catálogo completo de las tecnologías de desarrollo",
                    IdPlataforma = 1,
                    IdPadre = 3,
                    Imagen = "ms-appx:///Assets/Icons/catalogo_tecnologias.png"
                }
            );
        }
        public void Configure(EntityTypeBuilder<Permisos> builder)
        {
            builder.ToTable("Permisos", "Catalogo");
            builder.HasOne(p => p.Plataforma)
                .WithMany()
                .HasForeignKey(p => p.IdPlataforma)
                .OnDelete(DeleteBehavior.Restrict);
        }
        public void Configure(EntityTypeBuilder<Componentes> builder)
        {
            builder.ToTable("Componentes", "Catalogo");
            builder.HasIndex(c => c.Clave).IsUnique();

            builder.HasData(
                new Componentes { Id = 1, Nombre = "Componente de inicio de sesión", Descripcion = "Widget incrustable para homologar el estilo de inicio de sesion", Clave = "widget-login", Tipo = "widget", Activo = true, CreadoEn = DateTime.Parse("2026-03-30 13:16:55.7133333") },
                new Componentes { Id = 2, Nombre = "Redireccion de inicio de sesion", Descripcion = "Redireccion a la página de inicio de sesión de auth.yucatan.gob.mx", Clave = "auth-login", Tipo = "redirect", Activo = true, CreadoEn = DateTime.Parse("2026-03-30 13:16:55.7133333") },
                new Componentes { Id = 3, Nombre = "Redireccion de multifactor", Descripcion = "Redireccion a la página de multifactor de auth.yucatan.gob.mx", Clave = "auth-multifactor", Tipo = "redirect", Activo = true, CreadoEn = DateTime.Parse("2026-03-30 13:16:55.7133333") }
            );
        }
    }
}