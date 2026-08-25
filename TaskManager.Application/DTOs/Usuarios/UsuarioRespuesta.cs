using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.DTOs.Usuarios
{
    public sealed class UsuarioRespuesta
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string CorreoElectronico { get; set; } = string.Empty;
    }
}
