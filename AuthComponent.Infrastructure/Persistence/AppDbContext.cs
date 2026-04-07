using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Informacion;
using AuthComponent.Shared.Models.Log;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AuthComponent.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        #region Seguridad
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<UsuarioSesion> UsuarioSesion { get; set; }
        public DbSet <Accesos> Accesos { get; set; }
        public DbSet<Sesiones> Sesiones { get; set; }
        public DbSet<Bitacora> Bitacora { get; set; }
        public DbSet<Det_BitacoraSesion> Det_BitacoraSession { get; set; }
        #endregion

        #region Informacion
        public DbSet<ArchivoAcceso> ArchivoAcceso { get; set; }
        public DbSet<Plataformas> Plataformas { get; set; }
        public DbSet<PlataformasAuth> PlataformasAuth { get; set; }
        public DbSet<Configuracion> Configuraciones { get; set; }
        #endregion

        #region Catalogos
        public DbSet<Tecnologias> Cat_Tecnologias { get; set; }
        public DbSet<Ambientes> Cat_Ambientes { get; set; }
        public DbSet<Dependencias> Cat_Dependencias { get; set; }
        public DbSet<Estatus> Cat_Estatus { get; set; }
        public DbSet<DobleFactor> Cat_DobleFactor { get; set; }
        public DbSet<Carpetas> Cat_Carpetas { get; set; }
        public DbSet<Archivos> Cat_Archivos { get; set; }
        public DbSet<Menus> Cat_Menus { get; set; }
        public DbSet<Permisos> Cat_Permisos { get; set; }
        public DbSet<Componentes> Cat_Componentes { get; set; }
        #endregion

        #region Relaciones
        public DbSet<Plataforma_Tecnologia> Rel_Plataforma_Lenguajes { get; set; }
        public DbSet<Plataforma_Ambiente> Rel_Plataforma_Ambientes { get; set; }
        public DbSet<Usuario_DobleFactor> UsuarioTipos2FA { get; set; }
        public DbSet<AccesoComponente> AccesoComponentes { get; set; }
        #endregion

        #region Logs
        public DbSet<AccesosLog> AccesosLogs { get; set; }
        public DbSet<SessionLog> SessionLogs { get; set; }
        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.HasDefaultSchema("Informacion");

        }
    }
}