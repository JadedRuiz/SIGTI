
using AuthComponent.Shared.Models.Informacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthComponent.Core.Data.Configurations
{
    public class InformacionConfiguracion :
        IEntityTypeConfiguration<ArchivoAcceso>,
        IEntityTypeConfiguration<Configuracion>,
        IEntityTypeConfiguration<Plataformas>,
        IEntityTypeConfiguration<PlataformasAuth>,
        IEntityTypeConfiguration<Servidores>
    {
        public void Configure(EntityTypeBuilder<ArchivoAcceso> builder)
        {
            builder.ToTable("ArchivoAcceso", "Informacion");
        }
        public void Configure(EntityTypeBuilder<Configuracion> builder)
        {
            builder.ToTable("Configuracion", "Informacion");
            builder.HasData(
                new Configuracion { Id = 1, Clave = "URL_SEGURIDAD", Valor = "https://dev-wsseguridad.yucatan.gob.mx" },
                new Configuracion { Id = 2, Clave = "USR_SEGURIDAD", Valor = "EAAAAAMDeLGkbx+GL60TzfwfyUjVhmOq1a+01ofUWhHxCcL6" },
                new Configuracion { Id = 3, Clave = "PWD_SEGURIDAD", Valor = "EAAAAI/XrleGxT0WMpSXBg4VwV1608EuwoChI8dXF+XZiQNa3Hu3UgvnVZkt19mVw52dXjTBFe5Ixq6UamTYYvZC0T5J+QjlOUCwp/KjMDziwvNO" },
                new Configuracion { Id = 4, Clave = "KEY_SEGURIDAD", Valor = "EAAAAB1fVfYKvdueLfNe6vnTwpx26AfV4S2Rqb2pMa3Rp7uDXSIqNWLxVvneFSnX47NnXg==" },
                new Configuracion { Id = 5, Clave = "TOKEN_SEGURIDAD", Valor = "" },
                new Configuracion { Id = 6, Clave = "URL_APP", Valor = "http://localhost:5173/" },
                new Configuracion { Id = 7, Clave = "CARPETA_RAIZ", Valor = "\\\\192.168.24.79\\srv-webappyuc-02\\Pruebas_POSD" },
                new Configuracion { Id = 8, Clave = "USUARIO_RED", Valor = "usrdev" },
                new Configuracion { Id = 9, Clave = "PASSWORD_RED", Valor = "Pd3m0wivYd3q7G?" },
                new Configuracion { Id = 10, Clave = "SERVIDOR_ARCHIVOS", Valor = "\\\\192.168.24.79" },
                new Configuracion { Id = 11, Clave = "SEMILLA_FIRMA", Valor = "SecretKeyDelServicioWebDeAuntenticacionDelGobiernoDelEstadoDeYucatan" },
                new Configuracion { Id = 12, Clave = "VERSION_APP", Valor = "v1"},
                new Configuracion { Id = 13, Clave = "JWT_SECRET", Valor = "+Gr6W/52JI48ckJrIsFCJIlgTkNMIHaafrMM6UFdhkGcur3AtqV8whGpWdI4YOPi8L4Nl0STYLo4jXbiQXaImw==" }
            );
        }
        public void Configure(EntityTypeBuilder<Plataformas> builder)
        {
            builder.ToTable("Plataformas", "Informacion");
            builder.HasOne(p => p.Departamento)
                .WithMany()
                .HasForeignKey(p => p.DepartamentoId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.EnlaceDependencia)
                .WithMany()
                .HasForeignKey(p => p.EnlaceDependenciaId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasData(
                new Plataformas
                {
                    Id = 1,
                    DepartamentoId = 1,
                    Nombre = "Portal de Servicios Digitales",
                    Descripcion = "Plataforma administrativa para el control interno del departamento",
                    Siglas = "POSD",
                    FechaLiberacion = new DateOnly(2026, 1, 1),
                    Responsable = "Jaded Enrique Ruiz Pech",
                    CorreoResp = "jaded.ruiz@yucatan.gob.mx",
                    Ambito = "I",
                    Accesibilidad = "G",
                    Tipo = "APE",   // Aplicación de Escritorio
                    AppKey = "ADMIN-KEY-DEV-001"
                }
            );
        }
        public void Configure(EntityTypeBuilder<PlataformasAuth> builder)
        {
            builder.ToTable("PlataformasAuth", "Informacion");
            builder.HasData(
                new PlataformasAuth
                {
                    Id = 1,
                    Nombre = "Servicio Web de Autenticación de Yucatán",
                    Descripcion = "Servicio web para la autenticación interna",
                    Siglas = "WSAUTH",
                    Responsable = "Jaded Enrique Ruiz Pech",
                    CorreoResp = "jaded.ruiz@yucatan.gob.mx",
                    bInterna = true,
                    Activo = true
                }
            );
        }
        public void Configure(EntityTypeBuilder<Servidores> builder)
        {
            builder.ToTable("Servidores", "Informacion");
            builder.HasOne(s => s.Ambiente)
                .WithMany()
                .HasForeignKey(s => s.AmbienteId)
                .OnDelete(DeleteBehavior.Restrict); ;
            builder.HasOne(s => s.Tecnologia)
                .WithMany(t => t.Servidores)
                .HasForeignKey(s => s.TecnologiaId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(s => s.Estatus)
                .WithMany()
                .HasForeignKey(s => s.EstatusId)
                .OnDelete(DeleteBehavior.Restrict);            
        }

    }
}
