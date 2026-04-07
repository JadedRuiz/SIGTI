using AuthComponent.Shared.Models.Log;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthComponent.Core.Data.Configurations
{
    internal class LogConfiguracion : 
        IEntityTypeConfiguration<AccesosLog>,
        IEntityTypeConfiguration<SessionLog>
    {
        public void Configure(EntityTypeBuilder<AccesosLog> builder)
        {
            builder.ToTable("AccesosLog", "Log");

            builder.HasOne(a => a.Sesion)
                .WithMany()
                .HasForeignKey(al => al.SesionId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Componente)
                .WithMany()
                .HasForeignKey(al => al.ComponenteId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Longitud explícita para PublicId — es un Guid como string (36 chars)
            builder.Property(al => al.PublicId)
                .HasMaxLength(36);

            // Longitud explícita para Accion — ya tiene StringLength en el modelo
            // pero es buena práctica repetirlo en el builder para que la migración lo recoja
            builder.Property(al => al.Accion)
                .HasMaxLength(50);

            builder.Property(al => al.RazonFallo)
                .HasMaxLength(255);

            // Índice para monitoreo por cliente en rango de fechas
            builder.HasIndex(al => new { al.PublicId, al.CreadoEn });

            // Índice filtrado solo para fallos — más liviano que un índice completo
            builder.HasIndex(al => new { al.Exitoso, al.CreadoEn })
                .HasFilter("[Exitoso] = 0");
        }

        public void Configure(EntityTypeBuilder<SessionLog> builder)
        {
            builder.ToTable("SesionLog", "Log");

            builder.HasOne(a => a.Sesion)
                .WithMany()
                .HasForeignKey(al => al.UsuarioSesionId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(al => al.Nonce)
                .HasMaxLength(36);

            builder.Property(al => al.Accion)
                .HasMaxLength(50);

            builder.Property(al => al.RazonFallo)
                .HasMaxLength(255);

            // Índice filtrado solo para fallos — más liviano que un índice completo
            builder.HasIndex(al => new { al.Exitoso, al.CreadoEn })
                .HasFilter("[Exitoso] = 0");
        }
    }
}
