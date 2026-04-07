using AuthComponent.Shared.Models.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthComponent.Core.Data.Configurations
{
    internal class SeguridadConfiguracion :
        IEntityTypeConfiguration<Bitacora>,
        IEntityTypeConfiguration<Det_BitacoraSesion>,
        IEntityTypeConfiguration<Usuarios>,
        IEntityTypeConfiguration<Accesos>,
        IEntityTypeConfiguration<Sesiones>,
        IEntityTypeConfiguration<UsuarioSesion>
    {
        public void Configure(EntityTypeBuilder<Bitacora> builder)
        {
            builder.ToTable("Bitacora", "Seguridad");
        }

        public void Configure(EntityTypeBuilder<Det_BitacoraSesion> builder)
        {
            builder.ToTable("Det_BitacoraSesion", "Seguridad");

            // FK's
            builder.HasOne(d => d.Bitacora)
                .WithMany(b => b.DetallesSesion)
                .HasForeignKey(d => d.BitacoraId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.Usuario)
                .WithMany()
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.Plataforma)
                .WithMany()
                .HasForeignKey(d => d.PlataformaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.PlataformaAuth)
                .WithMany()
                .HasForeignKey(d => d.PlataAuthId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public void Configure(EntityTypeBuilder<Usuarios> builder)
        {
            builder.ToTable("Usuarios", "Seguridad");
            builder.HasIndex(u => u.Correo).IsUnique();
        }

        public void Configure(EntityTypeBuilder<Accesos> builder)
        {
            builder.ToTable("Accesos", "Seguridad");
            builder.HasIndex(a => a.PublicId).IsUnique();
        }

        public void Configure(EntityTypeBuilder<Sesiones> builder)
        {
            builder.ToTable("Sesiones", "Seguridad");
            builder.HasOne(s => s.Acceso)
                .WithMany()
                .HasForeignKey(s => s.AccesoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => new { s.AccesoId, s.Nonce });
        }

        public void Configure(EntityTypeBuilder<UsuarioSesion> builder)
        {
            builder.ToTable("UsuarioSesion", "Seguridad");

            builder.HasOne(us => us.Usuario)
                .WithMany()
                .HasForeignKey(us => us.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(us => us.Plataforma)
                .WithMany()
                .HasForeignKey(us => us.PlataformaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(us => new { us.UsuarioId, us.Nonce });
        }
    }
}
