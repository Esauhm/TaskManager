using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TaskManager.Application.DTOs.Tareas
{
    public sealed class CrearTareaSolicitud
    {
        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(
            200,
            MinimumLength = 1,
            ErrorMessage = "El título debe tener entre 1 y 200 caracteres.")]
        public string Titulo { get; set; } = string.Empty;
    }
}
