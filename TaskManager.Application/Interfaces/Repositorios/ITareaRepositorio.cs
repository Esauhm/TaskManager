using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces.Repositorios
{
    public interface ITareaRepositorio
    {
        Task<Tarea?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken);

        Task<IReadOnlyCollection<Tarea>> ListarPorUsuarioIdAsync(
            int usuarioId,
            CancellationToken cancellationToken);

        Task<Tarea> CrearAsync(
            Tarea tarea,
            CancellationToken cancellationToken);

        Task ActualizarAsync(
            Tarea tarea,
            CancellationToken cancellationToken);

        Task EliminarAsync(
            Tarea tarea,
            CancellationToken cancellationToken);
    }
}
