using TaskManager.Application.DTOs.Usuarios;
using TaskManager.Application.Interfaces.Repositorios;
using TaskManager.Application.Interfaces.Servicios;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Servicios
{
    public sealed class UsuarioServicio : IUsuarioServicio
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioServicio(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<UsuarioRespuesta> CrearAsync(
            CrearUsuarioSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            // Elimina espacios innecesarios antes de guardar los datos del usuario.
            var usuario = new Usuario
            {
                Nombre = solicitud.Nombre.Trim(),
                CorreoElectronico = solicitud.CorreoElectronico.Trim()
            };

            var usuarioCreado = await _usuarioRepositorio.CrearAsync(
                usuario,
                cancellationToken);

            return ConvertirARespuesta(usuarioCreado);
        }

        public async Task<UsuarioRespuesta?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(
                id,
                cancellationToken);

            return usuario is null
                ? null
                : ConvertirARespuesta(usuario);
        }

        public async Task<bool> ActualizarAsync(
            int id,
            ActualizarUsuarioSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(
                id,
                cancellationToken);

            if (usuario is null)
            {
                return false;
            }

            usuario.Nombre = solicitud.Nombre.Trim();
            usuario.CorreoElectronico = solicitud.CorreoElectronico.Trim();

            await _usuarioRepositorio.ActualizarAsync(
                usuario,
                cancellationToken);

            return true;
        }

        public async Task<bool> EliminarAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(
                id,
                cancellationToken);

            if (usuario is null)
            {
                return false;
            }

            await _usuarioRepositorio.EliminarAsync(
                usuario,
                cancellationToken);

            return true;
        }

        // Se utiliza mapeo manual porque el proyecto solamente contiene dos entidades
        // y no necesita una dependencia adicional como AutoMapper.
        private static UsuarioRespuesta ConvertirARespuesta(Usuario usuario)
        {
            return new UsuarioRespuesta
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                CorreoElectronico = usuario.CorreoElectronico
            };
        }
    }
}
