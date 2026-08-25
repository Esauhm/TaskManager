using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.DTOs.Usuarios;

namespace TaskManager.Application.Interfaces.Servicios
{
    public interface IUsuarioServicio
    {
        Task<UsuarioRespuesta> CrearAsync(
            CrearUsuarioSolicitud solicitud,
            CancellationToken cancellationToken);

        Task<UsuarioRespuesta?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken);

        Task<bool> ActualizarAsync(
            int id,
            ActualizarUsuarioSolicitud solicitud,
            CancellationToken cancellationToken);

        Task<bool> EliminarAsync(
            int id,
            CancellationToken cancellationToken);
    }
}
