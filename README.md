# TaskManager API

API REST desarrollada con .NET 10 para gestionar usuarios y sus tareas. La aplicación utiliza SQL Server para la persistencia, Entity Framework Core como ORM y Swagger para documentar y probar los endpoints.

## Funcionalidades

### Usuarios

- Crear un usuario.
- Obtener el detalle de un usuario.
- Actualizar un usuario.
- Eliminar un usuario.

### Tareas

- Crear una tarea asociada a un usuario.
- Listar todas las tareas de un usuario.
- Actualizar el estado de una tarea.
- Eliminar una tarea.

## Tecnologías utilizadas

- .NET 10
- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server 2022
- Swagger / OpenAPI
- Docker
- Docker Compose

## Estructura del proyecto

La solución está organizada por responsabilidades:

```text
TaskManager
├── TaskManager.Api
│   └── Controladores y configuración de la aplicación
├── TaskManager.Application
│   └── DTOs, interfaces y servicios de aplicación
├── TaskManager.Domain
│   └── Entidades de dominio
├── TaskManager.Infrastructure
│   └── Entity Framework, repositorios, migraciones e inicialización de datos
├── Dockerfile
├── docker-compose.yml
└── README.md
```

Las dependencias se registran mediante inyección de dependencias. La capa de dominio no depende de la infraestructura ni de la API.

## Ejecución con Docker

### Requisito previo

- Docker Desktop instalado y en ejecución.

### Levantar la aplicación

Desde la carpeta principal del proyecto, ejecutar:

```cmd
docker compose up --build
```

Docker Compose levantará:

- La API en el puerto `8080`.
- SQL Server en el puerto `14333`.
- La base de datos `GestionTareasDb`.

Al iniciar, la API aplica automáticamente las migraciones pendientes y agrega los datos iniciales cuando la base de datos está vacía.

### Swagger

La documentación y prueba de los endpoints está disponible en:

```text
http://localhost:8080/api-docs
```

El documento OpenAPI está disponible en:

```text
http://localhost:8080/api-docs/v1.json
```

### Detener los contenedores

```cmd
docker compose down
```

### Eliminar también la base de datos creada por Docker

```cmd
docker compose down --volumes
```

## Conexión a SQL Server en Docker

Para conectarse desde SQL Server Management Studio:

```text
Servidor: localhost,14333
Autenticación: SQL Server Authentication
Usuario: sa
Contraseña: TaskManager_2026!
Base de datos: GestionTareasDb
```

Debe habilitarse la opción `Trust server certificate` en la conexión.

Las credenciales incluidas en `docker-compose.yml` se utilizan únicamente para facilitar la ejecución local de esta prueba técnica.

## Ejecución sin Docker

### Requisitos previos

- .NET 10 SDK.
- SQL Server o SQL Server Express.
- Entity Framework Core Tools.

Configurar la cadena `BaseDatos` en `TaskManager.Api/appsettings.json` de acuerdo con la instancia local de SQL Server. Ejemplo para SQL Server Express:

```json
{
  "ConnectionStrings": {
    "BaseDatos": "Server=localhost\\SQLEXPRESS;Database=GestionTareasDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Desde la carpeta principal del proyecto, restaurar las dependencias:

```cmd
dotnet restore
```

Aplicar las migraciones:

```cmd
dotnet ef database update --project .\TaskManager.Infrastructure\TaskManager.Infrastructure.csproj --startup-project .\TaskManager.Api\TaskManager.Api.csproj
```

Ejecutar la API:

```cmd
dotnet run --project .\TaskManager.Api\TaskManager.Api.csproj
```

La dirección local exacta se mostrará en la consola al iniciar la aplicación.

## Endpoints

### Usuarios

| Método | Endpoint | Descripción |
|---|---|---|
| `POST` | `/api/usuarios` | Crear un usuario |
| `GET` | `/api/usuarios/{id}` | Obtener un usuario por ID |
| `PUT` | `/api/usuarios/{id}` | Actualizar un usuario |
| `DELETE` | `/api/usuarios/{id}` | Eliminar un usuario |

Ejemplo para crear o actualizar un usuario:

```json
{
  "nombre": "Juan Pérez",
  "correoElectronico": "juan.perez@example.com"
}
```

### Tareas

| Método | Endpoint | Descripción |
|---|---|---|
| `POST` | `/api/usuarios/{usuarioId}/tareas` | Crear una tarea para un usuario |
| `GET` | `/api/usuarios/{usuarioId}/tareas` | Listar las tareas de un usuario |
| `PATCH` | `/api/tareas/{tareaId}/estado` | Actualizar el estado de una tarea |
| `DELETE` | `/api/tareas/{tareaId}` | Eliminar una tarea |

Ejemplo para crear una tarea:

```json
{
  "titulo": "Preparar informe semanal"
}
```

Ejemplo para actualizar su estado:

```json
{
  "estaCompletada": true
}
```

## Modelo de datos

Un usuario puede tener múltiples tareas y cada tarea pertenece a un solo usuario. La relación se configura mediante `UsuarioId` como llave foránea.

Al eliminar un usuario también se eliminan sus tareas asociadas mediante eliminación en cascada.

## Datos iniciales

Cuando la base de datos está vacía se agregan automáticamente:

- Dos usuarios.
- Cuatro tareas asociadas a esos usuarios.

La inicialización comprueba previamente si existen usuarios para evitar insertar los datos nuevamente.

## Códigos de respuesta principales

- `200 OK`: consulta realizada correctamente.
- `201 Created`: recurso creado correctamente.
- `204 No Content`: actualización o eliminación realizada correctamente.
- `400 Bad Request`: datos de entrada inválidos.
- `404 Not Found`: usuario o tarea no encontrada.
