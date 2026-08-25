using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.DTOs.Tareas
{
    public sealed class TareaRespuesta
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public bool EstaCompletada { get; set; }

        public int UsuarioId { get; set; }
    }
}
