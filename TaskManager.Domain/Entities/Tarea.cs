using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Domain.Entities
{
    public class Tarea
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public bool EstaCompletada { get; set; }

        public int UsuarioId { get; set; }

        public Usuario Usuario { get; set; } = null!;
    }
}
