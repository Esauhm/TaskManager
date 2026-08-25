using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.DTOs.Tareas;

namespace TaskManager.Application.Interfaces.Servicios
{
    public interface ITareaServicio
    {
        Task<TareaRespuesta?> CrearAsync(
            int usuarioId,
            CrearTareaSolicitud solicitud,
            CancellationToken cancellationToken);

        Task<IReadOnlyCollection<TareaRespuesta>?> ListarPorUsuarioIdAsync(
            int usuarioId,
            CancellationToken cancellationToken);

        Task<bool> ActualizarEstadoAsync(
            int tareaId,
            ActualizarEstadoTareaSolicitud solicitud,
            CancellationToken cancellationToken);

        Task<bool> EliminarAsync(
            int tareaId,
            CancellationToken cancellationToken);
    }
}
