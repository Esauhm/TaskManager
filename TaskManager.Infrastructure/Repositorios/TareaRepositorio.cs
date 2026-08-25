using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.Interfaces.Repositorios;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistencia;

namespace TaskManager.Infrastructure.Repositorios
{
    public sealed class TareaRepositorio : ITareaRepositorio
    {
        private readonly GestionTareasDbContext _contexto;

        public TareaRepositorio(GestionTareasDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Tarea?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            return await _contexto.Tareas
                .FirstOrDefaultAsync(
                    tarea => tarea.Id == id,
                    cancellationToken);
        }

        public async Task<IReadOnlyCollection<Tarea>> ListarPorUsuarioIdAsync(
            int usuarioId,
            CancellationToken cancellationToken)
        {
            return await _contexto.Tareas
                .AsNoTracking()
                .Where(tarea => tarea.UsuarioId == usuarioId)
                .OrderBy(tarea => tarea.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<Tarea> CrearAsync(
            Tarea tarea,
            CancellationToken cancellationToken)
        {
            await _contexto.Tareas.AddAsync(
                tarea,
                cancellationToken);

            await _contexto.SaveChangesAsync(cancellationToken);

            return tarea;
        }

        public async Task ActualizarAsync(
            Tarea tarea,
            CancellationToken cancellationToken)
        {
            _contexto.Tareas.Update(tarea);

            await _contexto.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarAsync(
            Tarea tarea,
            CancellationToken cancellationToken)
        {
            _contexto.Tareas.Remove(tarea);

            await _contexto.SaveChangesAsync(cancellationToken);
        }
    }
}
