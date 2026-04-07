
using AuthComponent.Shared.Models.Relacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthComponent.Core.Data.Configurations
{
    public class RelacionConfiguracion :
        IEntityTypeConfiguration<Plataforma_Ambiente>,
        IEntityTypeConfiguration<Plataforma_PlataformaAuth>,
        IEntityTypeConfiguration<Plataforma_Tecnologia>,
        IEntityTypeConfiguration<Usuario_DobleFactor>,
        IEntityTypeConfiguration<Usuario_Plataforma>,
        IEntityTypeConfiguration<Usuario_Permiso>,
        IEntityTypeConfiguration<Usuario_Menu>,
        IEntityTypeConfiguration<AccesoComponente>
    {
        public void Configure(EntityTypeBuilder<Plataforma_Ambiente> builder)
        {
            builder.ToTable("Plataforma_Ambiente", "Relacion");
            builder.HasOne(r => r.Plataforma)
                .WithMany(p => p.DetalleAmbientes)
                .HasForeignKey(r => r.PlataformaId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Ambiente)
                .WithMany()
                .HasForeignKey(p => p.AmbienteId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.EstatusPlat)
                .WithMany()
                .HasForeignKey(p => p.EstatusId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(r => new { r.PlataformaId, r.AmbienteId }).IsUnique();
        }
        public void Configure(EntityTypeBuilder<Plataforma_PlataformaAuth> builder)
        {
            builder.ToTable("Plataforma_PlataformaAuth", "Relacion");
            builder.HasOne(r => r.Plataformas)
                .WithMany(p => p.PlataformasAuth)
                .HasForeignKey(r => r.PlataformaId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.PlataformaAuth)
                .WithMany(pa => pa.Plataforma)
                .HasForeignKey(p => p.PlataformaAuthId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(r => new { r.PlataformaId, r.PlataformaAuthId }).IsUnique();
            builder.HasData(
                new Plataforma_PlataformaAuth
                {
                    Id = 1,
                    PlataformaId = 1,
                    PlataformaAuthId = 1,
                    Activa = true,
                    bDobleFactor = false,
                    Tipo = 0
                }
            );
        }
        public void Configure(EntityTypeBuilder<Plataforma_Tecnologia> builder)
        {
            builder.ToTable("Plataforma_Tecnologia", "Relacion");
            builder.HasOne(r => r.Plataforma)
                .WithMany(p => p.Tecnologias)
                .HasForeignKey(r => r.PlataformaId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Tecnologia)
                .WithMany()
                .HasForeignKey(p => p.TecnologiaId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(r => new { r.PlataformaId, r.TecnologiaId }).IsUnique();
        }
        public void Configure(EntityTypeBuilder<Usuario_DobleFactor> builder)
        {
            builder.ToTable("Usuario_DobleFactor", "Relacion");
            builder.HasOne(r => r.Usuario)
                .WithMany(p => p.DobleFactores)
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.TipoDobleFactor)
                .WithMany(d => d.Usuarios)
                .HasForeignKey(p => p.DobleFactorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        public void Configure(EntityTypeBuilder<Usuario_Plataforma> builder)
        {
            builder.ToTable("Usuario_Plataforma", "Relacion");
            builder.HasKey(r => new { r.IdUsuario, r.IdPlataforma });
            builder.HasOne(r => r.Usuario)
                .WithMany(p => p.Plataformas)
                .HasForeignKey(r => r.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Plataforma)
                .WithMany()
                .HasForeignKey(p => p.IdPlataforma)
                .OnDelete(DeleteBehavior.Restrict);
        }
        public void Configure(EntityTypeBuilder<Usuario_Permiso> builder)
        {
            builder.ToTable("Usuario_Permiso", "Relacion");
            builder.HasKey(r => new { r.IdUsuario, r.IdPermiso });
            builder.HasOne(r => r.Usuario)
                .WithMany(p => p.Permisos)
                .HasForeignKey(r => r.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Permiso)
                .WithMany()
                .HasForeignKey(p => p.IdPermiso)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(r => new { r.IdUsuario, r.IdPermiso }).IsUnique();
        }
        public void Configure(EntityTypeBuilder<Usuario_Menu> builder)
        {
            builder.ToTable("Usuario_Menu", "Relacion");
            builder.HasKey(r => new { r.IdUsuario, r.IdMenu });
            builder.HasOne(r => r.Usuario)
                .WithMany(p => p.Menus)
                .HasForeignKey(r => r.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Menu)
                .WithMany()
                .HasForeignKey(p => p.IdMenu)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(r => new { r.IdUsuario, r.IdMenu }).IsUnique();
        }
        public void Configure(EntityTypeBuilder<AccesoComponente> builder)
        {
            builder.ToTable("AccesoComponente", "Relacion");
            builder.HasOne(a => a.Acceso)
                .WithMany()
                .HasForeignKey(ac => ac.AccesoId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(a => a.Componente)
                .WithMany()
                .HasForeignKey(ac => ac.ComponenteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(ac => new { ac.AccesoId, ac.ComponenteId }).IsUnique();
        }
    }
}
