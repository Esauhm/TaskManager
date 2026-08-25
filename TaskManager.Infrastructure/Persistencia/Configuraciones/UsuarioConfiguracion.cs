using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistencia.Configuraciones
{
    public sealed class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuarios");

            builder.HasKey(usuario => usuario.Id);

            builder.Property(usuario => usuario.Id)
                .ValueGeneratedOnAdd();

            builder.Property(usuario => usuario.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(usuario => usuario.CorreoElectronico)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}
