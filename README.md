# WorkDistribution

Sistema basado en microservicios desarrollado con **ASP.NET Core Web API (.NET 10)** para la gestión de usuarios y distribución de WorkItems.

El proyecto está compuesto por dos microservicios independientes que trabajan con una arquitectura desacoplada y separación de responsabilidades.


# Tecnologías utilizadas

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Swashbuckle.AspNetCore
- Dependency Injection
- Repository Pattern


# Arquitectura general

El sistema está compuesto por los siguientes microservicios:


## UserService

Microservicio encargado de la gestión de usuarios.

Responsabilidades:

- Crear usuarios.
- Consultar usuarios.
- Gestionar información de usuarios.


Arquitectura interna:

```
UserController
       ↓
IUserService
       ↓
UserServiceManager
       ↓
IUserRepository
       ↓
UserRepository
       ↓
ApplicationDbContext
       ↓
SQL Server
```


## WorkItemService

Microservicio encargado de la gestión de elementos de trabajo.

Responsabilidades:

- Crear WorkItems.
- Consultar WorkItems.
- Administrar información relacionada a tareas.


Arquitectura interna:

```
WorkItemController
       ↓
IWorkItemService
       ↓
WorkItemServiceManager
       ↓
IWorkItemRepository
       ↓
WorkItemRepository
       ↓
ApplicationDbContext
       ↓
SQL Server
```


# Estructura del repositorio

```
WorkDistribution
│
├── UserService
│   │
│   ├── Controllers
│   ├── Data
│   ├── DTOs
│   ├── Interfaces
│   ├── Models
│   ├── Repositories
│   ├── Services
│   └── Program.cs
│
├── WorkItemService
│   │
│   ├── Controllers
│   ├── Data
│   ├── DTOs
│   ├── Interfaces
│   ├── Models
│   ├── Repositories
│   ├── Services
│   └── Program.cs
│
└── README.md
```


# Configuración

Cada microservicio posee su propia configuración de conexión a base de datos mediante:

```
appsettings.json
```


Ejemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DatabaseName;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```


# Ejecución de los microservicios


## UserService

Ingresar a la carpeta:

```bash
cd UserService
```

Restaurar dependencias:

```bash
dotnet restore
```

Ejecutar:

```bash
dotnet run
```


Swagger disponible en:

```
https://localhost:{puerto}/swagger
```


## WorkItemService

Ingresar a la carpeta:

```bash
cd WorkItemService
```

Restaurar dependencias:

```bash
dotnet restore
```

Ejecutar:

```bash
dotnet run
```


Swagger disponible en:

```
https://localhost:{puerto}/swagger
```


# Patrones utilizados


## Repository Pattern

Permite separar la lógica de acceso a datos de la lógica de negocio.


## Dependency Injection

Se utiliza el contenedor de dependencias de ASP.NET Core para administrar servicios y repositorios.


Ejemplo:

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUserService, UserServiceManager>();
```


# Documentación API

Cada microservicio cuenta con documentación interactiva mediante Swagger:

- UserService API
- WorkItemService API


Desde Swagger se pueden probar los endpoints disponibles.