using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs.Usuarios;
using TaskManager.Application.Interfaces.Servicios;

namespace TaskManager.Api.Controllers
{
    /// <summary>
    /// Expone los endpoints para gestionar los usuarios.
    /// </summary>
    [ApiController]
    [Route("api/usuarios")]
    public sealed class UsuariosController : ControllerBase
    {
        private readonly IUsuarioServicio _usuarioServicio;

        public UsuariosController(IUsuarioServicio usuarioServicio)
        {
            _usuarioServicio = usuarioServicio;
        }

        /// <summary>
        /// Crea un usuario con la información proporcionada.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(
            typeof(UsuarioRespuesta),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UsuarioRespuesta>> Crear(
            [FromBody] CrearUsuarioSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            var usuario = await _usuarioServicio.CrearAsync(
                solicitud,
                cancellationToken);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = usuario.Id },
                usuario);
        }

        /// <summary>
        /// Obtiene el detalle de un usuario mediante su identificador.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(
            typeof(UsuarioRespuesta),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioRespuesta>> ObtenerPorId(
            int id,
            CancellationToken cancellationToken)
        {
            var usuario = await _usuarioServicio.ObtenerPorIdAsync(
                id,
                cancellationToken);

            if (usuario is null)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No se encontró el usuario con identificador {id}."
                });
            }

            return Ok(usuario);
        }

        /// <summary>
        /// Actualiza la información de un usuario existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ActualizarUsuarioSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            var actualizado = await _usuarioServicio.ActualizarAsync(
                id,
                solicitud,
                cancellationToken);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No se encontró el usuario con identificador {id}."
                });
            }

            return NoContent();
        }

        /// <summary>
        /// Elimina un usuario y sus tareas asociadas.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(
            int id,
            CancellationToken cancellationToken)
        {
            var eliminado = await _usuarioServicio.EliminarAsync(
                id,
                cancellationToken);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No se encontró el usuario con identificador {id}."
                });
            }

            return NoContent();
        }
    }
}