using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistencia
{
    public sealed class GestionTareasDbContext : DbContext
    {
        public GestionTareasDbContext(
            DbContextOptions<GestionTareasDbContext> opciones)
            : base(opciones)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<Tarea> Tareas => Set<Tarea>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(GestionTareasDbContext).Assembly);
        }
    }
}
