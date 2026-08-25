using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistencia.Configuraciones
{
    public sealed class TareaConfiguracion : IEntityTypeConfiguration<Tarea>
    {
        public void Configure(EntityTypeBuilder<Tarea> builder)
        {
            builder.ToTable("Tareas");

            builder.HasKey(tarea => tarea.Id);

            builder.Property(tarea => tarea.Id)
                .ValueGeneratedOnAdd();

            builder.Property(tarea => tarea.Titulo)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(tarea => tarea.EstaCompletada)
                .IsRequired();

            builder.Property(tarea => tarea.UsuarioId)
                .IsRequired();

            builder.HasOne(tarea => tarea.Usuario)
                .WithMany(usuario => usuario.Tareas)
                .HasForeignKey(tarea => tarea.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
