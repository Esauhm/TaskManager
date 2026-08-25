using TaskManager.Application.DTOs.Tareas;
using TaskManager.Application.Interfaces.Repositorios;
using TaskManager.Application.Interfaces.Servicios;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Servicios
{
    public sealed class TareaServicio : ITareaServicio
    {
        private readonly ITareaRepositorio _tareaRepositorio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public TareaServicio(
            ITareaRepositorio tareaRepositorio,
            IUsuarioRepositorio usuarioRepositorio)
        {
            _tareaRepositorio = tareaRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<TareaRespuesta?> CrearAsync(
            int usuarioId,
            CrearTareaSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            // Una tarea solamente puede crearse si el usuario asociado existe.
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(
                usuarioId,
                cancellationToken);

            if (usuario is null)
            {
                return null;
            }

            // Todas las tareas nuevas se crean inicialmente como no completadas.
            var tarea = new Tarea
            {
                Titulo = solicitud.Titulo.Trim(),
                EstaCompletada = false,
                UsuarioId = usuarioId
            };

            var tareaCreada = await _tareaRepositorio.CrearAsync(
                tarea,
                cancellationToken);

            return ConvertirARespuesta(tareaCreada);
        }

        public async Task<IReadOnlyCollection<TareaRespuesta>?> ListarPorUsuarioIdAsync(
            int usuarioId,
            CancellationToken cancellationToken)
        {
            // Permite diferenciar entre un usuario inexistente y uno que no tiene tareas.
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(
                usuarioId,
                cancellationToken);

            if (usuario is null)
            {
                return null;
            }

            var tareas = await _tareaRepositorio.ListarPorUsuarioIdAsync(
                usuarioId,
                cancellationToken);

            return tareas
                .Select(ConvertirARespuesta)
                .ToList();
        }

        public async Task<bool> ActualizarEstadoAsync(
            int tareaId,
            ActualizarEstadoTareaSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            var tarea = await _tareaRepositorio.ObtenerPorIdAsync(
                tareaId,
                cancellationToken);

            if (tarea is null)
            {
                return false;
            }

            tarea.EstaCompletada = solicitud.EstaCompletada;

            await _tareaRepositorio.ActualizarAsync(
                tarea,
                cancellationToken);

            return true;
        }

        public async Task<bool> EliminarAsync(
            int tareaId,
            CancellationToken cancellationToken)
        {
            var tarea = await _tareaRepositorio.ObtenerPorIdAsync(
                tareaId,
                cancellationToken);

            if (tarea is null)
            {
                return false;
            }

            await _tareaRepositorio.EliminarAsync(
                tarea,
                cancellationToken);

            return true;
        }

        // Convierte la entidad de dominio en un DTO para no exponerla directamente desde la API.
        private static TareaRespuesta ConvertirARespuesta(Tarea tarea)
        {
            return new TareaRespuesta
            {
                Id = tarea.Id,
                Titulo = tarea.Titulo,
                EstaCompletada = tarea.EstaCompletada,
                UsuarioId = tarea.UsuarioId
            };
        }
    }
}