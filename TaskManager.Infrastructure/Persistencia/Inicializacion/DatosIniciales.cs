using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistencia.Inicializacion
{
    /// <summary>
    /// Agrega datos mínimos para facilitar la prueba inicial de los endpoints.
    /// </summary>
    public static class DatosIniciales
    {
        public static void Sembrar(DbContext contexto)
        {
            // Evita insertar nuevamente los datos si la base ya contiene usuarios.
            if (contexto.Set<Usuario>().Any())
            {
                return;
            }

            var (primerUsuario, segundoUsuario) = CrearUsuarios();

            contexto.Set<Usuario>().AddRange(
                primerUsuario,
                segundoUsuario);


            // Primero se guardan los usuarios para generar los identificadores
            // que utilizarán sus tareas asociadas.
            contexto.SaveChanges();

            contexto.Set<Tarea>().AddRange(
                CrearTareas(
                    primerUsuario.Id,
                    segundoUsuario.Id));

            contexto.SaveChanges();
        }

        public static async Task SembrarAsync(
            DbContext contexto,
            CancellationToken cancellationToken)
        {
            // Evita insertar nuevamente los datos si la base ya contiene usuarios.
            if (await contexto.Set<Usuario>()
                .AnyAsync(cancellationToken))
            {
                return;
            }

            var (primerUsuario, segundoUsuario) = CrearUsuarios();

            await contexto.Set<Usuario>().AddRangeAsync(
                new[] { primerUsuario, segundoUsuario },
                cancellationToken);

            // Primero se guardan los usuarios para generar los identificadores
            // que utilizarán sus tareas asociadas.
            await contexto.SaveChangesAsync(cancellationToken);

            await contexto.Set<Tarea>().AddRangeAsync(
                CrearTareas(
                    primerUsuario.Id,
                    segundoUsuario.Id),
                cancellationToken);

            await contexto.SaveChangesAsync(cancellationToken);
        }

        private static (
            Usuario PrimerUsuario,
            Usuario SegundoUsuario) CrearUsuarios()
        {
            var primerUsuario = new Usuario
            {
                Nombre = "Ana Martínez",
                CorreoElectronico = "ana.martinez@example.com"
            };

            var segundoUsuario = new Usuario
            {
                Nombre = "Carlos Ramírez",
                CorreoElectronico = "carlos.ramirez@example.com"
            };

            return (primerUsuario, segundoUsuario);
        }

        private static Tarea[] CrearTareas(
            int primerUsuarioId,
            int segundoUsuarioId)
        {
            return
            [
                new Tarea
            {
                Titulo = "Preparar informe semanal",
                EstaCompletada = false,
                UsuarioId = primerUsuarioId
            },
            new Tarea
            {
                Titulo = "Revisar documentación de la API",
                EstaCompletada = true,
                UsuarioId = primerUsuarioId
            },
            new Tarea
            {
                Titulo = "Actualizar lista de pendientes",
                EstaCompletada = false,
                UsuarioId = segundoUsuarioId
            },
            new Tarea
            {
                Titulo = "Completar configuración de Docker",
                EstaCompletada = false,
                UsuarioId = segundoUsuarioId
            }
            ];
        }
    }
}
