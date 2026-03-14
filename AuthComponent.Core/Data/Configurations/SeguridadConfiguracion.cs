using AuthComponent.Shared.Models.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthComponent.Core.Data.Configurations
{
    internal class SeguridadConfiguracion :
        IEntityTypeConfiguration<Bitacora>,
        IEntityTypeConfiguration<Det_BitacoraSesion>,
        IEntityTypeConfiguration<Usuarios>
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
    }
}
