using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces.Repositorios
{
    public interface IUsuarioRepositorio
    {
        Task<Usuario?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken);

        Task<Usuario> CrearAsync(
            Usuario usuario,
            CancellationToken cancellationToken);

        Task ActualizarAsync(
            Usuario usuario,
            CancellationToken cancellationToken);

        Task EliminarAsync(
            Usuario usuario,
            CancellationToken cancellationToken);
    }
}
