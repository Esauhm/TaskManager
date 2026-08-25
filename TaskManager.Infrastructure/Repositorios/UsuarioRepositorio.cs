using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.Interfaces.Repositorios;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistencia;

namespace TaskManager.Infrastructure.Repositorios
{
    public sealed class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly GestionTareasDbContext _contexto;

        public UsuarioRepositorio(GestionTareasDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Usuario?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            return await _contexto.Usuarios
                .FirstOrDefaultAsync(
                    usuario => usuario.Id == id,
                    cancellationToken);
        }

        public async Task<Usuario> CrearAsync(
            Usuario usuario,
            CancellationToken cancellationToken)
        {
            await _contexto.Usuarios.AddAsync(
                usuario,
                cancellationToken);

            await _contexto.SaveChangesAsync(cancellationToken);

            return usuario;
        }

        public async Task ActualizarAsync(
            Usuario usuario,
            CancellationToken cancellationToken)
        {
            _contexto.Usuarios.Update(usuario);

            await _contexto.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarAsync(
            Usuario usuario,
            CancellationToken cancellationToken)
        {
            _contexto.Usuarios.Remove(usuario);

            await _contexto.SaveChangesAsync(cancellationToken);
        }
    }
}
