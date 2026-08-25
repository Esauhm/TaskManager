using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs.Tareas;
using TaskManager.Application.Interfaces.Servicios;

namespace TaskManager.Api.Controllers
{
    /// <summary>
    /// Expone los endpoints para gestionar las tareas de los usuarios.
    /// </summary>
    [ApiController]
    [Route("api")]
    public sealed class TareasController : ControllerBase
    {
        private readonly ITareaServicio _tareaServicio;

        public TareasController(ITareaServicio tareaServicio)
        {
            _tareaServicio = tareaServicio;
        }

        /// <summary>
        /// Crea una tarea asociada a un usuario existente.
        /// </summary>
        [HttpPost("usuarios/{usuarioId:int}/tareas")]
        [ProducesResponseType(
            typeof(TareaRespuesta),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TareaRespuesta>> Crear(
            int usuarioId,
            [FromBody] CrearTareaSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            var tarea = await _tareaServicio.CrearAsync(
                usuarioId,
                solicitud,
                cancellationToken);

            if (tarea is null)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No se encontró el usuario con identificador {usuarioId}."
                });
            }

            return StatusCode(
                StatusCodes.Status201Created,
                tarea);
        }

        /// <summary>
        /// Obtiene todas las tareas asociadas a un usuario.
        /// </summary>
        [HttpGet("usuarios/{usuarioId:int}/tareas")]
        [ProducesResponseType(
            typeof(IReadOnlyCollection<TareaRespuesta>),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyCollection<TareaRespuesta>>>
            ListarPorUsuario(
                int usuarioId,
                CancellationToken cancellationToken)
        {
            var tareas = await _tareaServicio.ListarPorUsuarioIdAsync(
                usuarioId,
                cancellationToken);

            if (tareas is null)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No se encontró el usuario con identificador {usuarioId}."
                });
            }

            return Ok(tareas);
        }

        /// <summary>
        /// Actualiza el estado de una tarea a completada o no completada.
        /// </summary>
        [HttpPatch("tareas/{tareaId:int}/estado")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarEstado(
            int tareaId,
            [FromBody] ActualizarEstadoTareaSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            var actualizada = await _tareaServicio.ActualizarEstadoAsync(
                tareaId,
                solicitud,
                cancellationToken);

            if (!actualizada)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No se encontró la tarea con identificador {tareaId}."
                });
            }

            return NoContent();
        }

        /// <summary>
        /// Elimina una tarea utilizando su identificador.
        /// </summary>
        [HttpDelete("tareas/{tareaId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(
            int tareaId,
            CancellationToken cancellationToken)
        {
            var eliminada = await _tareaServicio.EliminarAsync(
                tareaId,
                cancellationToken);

            if (!eliminada)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No se encontró la tarea con identificador {tareaId}."
                });
            }

            return NoContent();
        }
    }
}