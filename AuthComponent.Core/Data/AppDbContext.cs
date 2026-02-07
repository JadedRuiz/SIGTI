using AuthComponent.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Core.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Plataformas> Plataformas { get; set; }
        public DbSet<PlataformasAuth> PlataformasAuth { get; set; }
        public DbSet<Cat_DobleFactor> Tipos2FA { get; set; }
        public DbSet<Bitacora> Bitacora { get; set; }
        public DbSet<Det_BitacoraSesion> Det_BitacoraSession { get; set; }
        public DbSet<Rel_Usuario_DobleFactor> UsuarioTipos2FA { get; set; }
        public DbSet<Configuracion> Configuraciones { get; set; }

        // --- Nuevas Tablas de Catálogo ---
        public DbSet<Cat_Lenguaje> Cat_Lenguajes { get; set; }
        public DbSet<Cat_Ambiente> Cat_Ambientes { get; set; }
        public DbSet<Cat_EstatusPlataforma> Cat_EstatusPlataformas { get; set; }

        // --- Nuevas Tablas de Relación ---
        public DbSet<Rel_Plataforma_Lenguaje> Rel_Plataforma_Lenguajes { get; set; }
        public DbSet<Rel_Plataforma_Ambiente> Rel_Plataforma_Ambientes { get; set; }

        // --- Tablas de Archivero ---
        public DbSet<Cat_Carpeta> Cat_Carpetas { get; set; }
        public DbSet<Cat_Archivo> Cat_Archivos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Relaciones existentes
            modelBuilder.Entity<Rel_Plataforma_PlataformaAuth>()
                .HasOne(rel => rel.Plataformas)
                .WithMany(p => p.RelacionesPlatsAuth)
                .HasForeignKey(rel => rel.PlataformaId);

            modelBuilder.Entity<Rel_Plataforma_PlataformaAuth>()
                .HasOne(rel => rel.PlataformaAuth)
                .WithMany(pa => pa.RelacionesPlataforma)
                .HasForeignKey(rel => rel.PlataformaAuthId);

            modelBuilder.Entity<Rel_Plataforma_PlataformaAuth>()
                .HasIndex(r => new { r.PlataformaId, r.PlataformaAuthId })
                .IsUnique();

            modelBuilder.Entity<Rel_Plataforma_Ambiente>(entity =>
            {
                entity.HasOne(d => d.Plataforma)
                    .WithMany(p => p.DetalleAmbientes)
                    .HasForeignKey(d => d.PlataformaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Ambiente)
                    .WithMany()
                    .HasForeignKey(d => d.AmbienteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.EstatusPlat)
                    .WithMany()
                    .HasForeignKey(d => d.EstatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Usuarios>()
                .HasIndex(u => new { u.Correo })
                .IsUnique();

            // 2. Configuración del Archivero (Relación Recursiva)
            modelBuilder.Entity<Cat_Carpeta>()
                .HasOne(c => c.Padre)
                .WithMany(c => c.Subcarpetas)
                .HasForeignKey(c => c.PadreId)
                .OnDelete(DeleteBehavior.Restrict); // Evitar borrado en cascada circular

            modelBuilder.Entity<Cat_Carpeta>()
                .HasOne(c => c.Plataforma)
                .WithMany(p => p.Carpetas)
                .HasForeignKey(c => c.PlataformaId);

            // 3. SEEDING DE DATOS (Catálogos)

            // Catálogo de Ambientes (Solicitados)
            modelBuilder.Entity<Cat_Ambiente>().HasData(
                new Cat_Ambiente { Id = 1, Nombre = "DEV", Descripcion = "Ambiente local o de desarrollo", HexColor = "#28a745" },
                new Cat_Ambiente { Id = 2, Nombre = "QA", Descripcion = "Ambiente de calidad y pruebas", HexColor = "#ffc107" },
                new Cat_Ambiente { Id = 3, Nombre = "PROD", Descripcion = "Ambiente final para usuarios", HexColor = "#dc3545" }
            );

            // Catálogo de Estatus de Plataforma
            modelBuilder.Entity<Cat_EstatusPlataforma>().HasData(
                new Cat_EstatusPlataforma { Id = 1, Nombre = "ACTIVA", HexColor = "#28a745" },
                new Cat_EstatusPlataforma { Id = 2, Nombre = "MANTENIMIENTO", HexColor = "#ffc107" },
                new Cat_EstatusPlataforma { Id = 3, Nombre = "DEPRECIADA", HexColor = "#6c757d" },
                new Cat_EstatusPlataforma { Id = 4, Nombre = "FUERA DE SERVICIO", HexColor = "#dc3545" }
            );

            // 4. Seeding de Datos Iniciales de Plataforma (Ya existentes en tu código)
            modelBuilder.Entity<Plataformas>().HasData(
                new Plataformas
                {
                    Id = 1,
                    Nombre = "Plataforma Administrativa",
                    Descripcion = "Plataforma administrativa para el control del Servicio de Autenticación de Yucatán",
                    Siglas = "PA",
                    Responsable = "Jaded Enrique Ruiz Pech",
                    CorreoResp = "jaded.ruiz@yucatan.gob.mx",
                    AppKey = "ADMIN-KEY-DEV-001",
                    Activa = true
                }
            );

            modelBuilder.Entity<PlataformasAuth>().HasData(
                new PlataformasAuth
                {
                    Id = 1,
                    Nombre = "Servicio Web de Autenticación de Yucatán",
                    Descripcion = "Servicio web para la autenticación interna",
                    Siglas = "WSAUTH",
                    Responsable = "Jaded Enrique Ruiz Pech",
                    CorreoResp = "jaded.ruiz@yucatan.gob.mx",
                    bInterna = true,
                    DtCreacion = new DateOnly(2026, 01, 01),
                    Activo = true
                }
            );

            modelBuilder.Entity<Rel_Plataforma_PlataformaAuth>().HasData(
                new Rel_Plataforma_PlataformaAuth
                {
                    Id = 1,
                    PlataformaId = 1,
                    PlataformaAuthId = 1,
                    Activa = true,
                    bDobleFactor = false,
                    Tipo = 0
                }
            );

            modelBuilder.Entity<Cat_DobleFactor>().HasData(
                new Cat_DobleFactor { Id = 1, Nombre = "CORREO ELECTRONICO", Descripcion = "Aúntentificación por código via correo electrónico", Activa = true },
                new Cat_DobleFactor { Id = 2, Nombre = "APP DE AUNTENTICACION", Descripcion = "Aúntentificación por aplicación (Google Authenticator, Microsoft Authenticator)", Activa = true },
                new Cat_DobleFactor { Id = 3, Nombre = "CODIGO DE RECUPERACION", Descripcion = "Aúntentificación por código de recuperación", Activa = true }
            );

            modelBuilder.Entity<Configuracion>().HasData(
                new Configuracion { Id = 1, Clave = "URL_SEGURIDAD", Valor = "https://dev-wsseguridad.yucatan.gob.mx" },
                new Configuracion { Id = 2, Clave = "USR_SEGURIDAD", Valor = "EAAAAAMDeLGkbx+GL60TzfwfyUjVhmOq1a+01ofUWhHxCcL6" },
                new Configuracion { Id = 3, Clave = "PWD_SEGURIDAD", Valor = "EAAAAI/XrleGxT0WMpSXBg4VwV1608EuwoChI8dXF+XZiQNa3Hu3UgvnVZkt19mVw52dXjTBFe5Ixq6UamTYYvZC0T5J+QjlOUCwp/KjMDziwvNO" },
                new Configuracion { Id = 4, Clave = "KEY_SEGURIDAD", Valor = "EAAAAB1fVfYKvdueLfNe6vnTwpx26AfV4S2Rqb2pMa3Rp7uDXSIqNWLxVvneFSnX47NnXg==" },
                new Configuracion { Id = 5, Clave = "TOKEN_SEGURIDAD", Valor = "" },
                new Configuracion { Id = 6, Clave = "URL_APP", Valor = "http://localhost:5173/" },
                new Configuracion { Id = 7, Clave = "CARPETA_RAIZ", Valor = "\\\\192.168.20.40\\Respaldo_25_189\\RUPAY"},
                new Configuracion { Id = 8, Clave = "USUARIO_RED", Valor="userapp"},
                new Configuracion { Id = 9, Clave = "PASSWORD_RED", Valor = "w9KcJHk29C" },
                new Configuracion { Id = 10, Clave = "SERVIDOR_ARCHIVOS", Valor = "\\192.168.20.40" }
            );
        }
    }
}