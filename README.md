# NexoHogar – Fase 1

Proyecto desarrollado para la asignatura Desarrollo de Aplicaciones Web de la Universidad Nacional Experimental del Táchira (UNET).

NexoHogar es una aplicación web para gestionar los servicios técnicos del hogar, principalmente en las áreas de climatización, plomería y electricidad. El sistema contempla la gestión de clientes, contratos, técnicos, cuadrillas y órdenes de servicio.

En esta primera fase se desarrolló la estructura inicial del proyecto utilizando .NET 10 y una arquitectura Onion.

## Tecnologías utilizadas

- .NET 10
- C# 14
- ASP.NET Core Web API
- Git y GitHub
- Postman para realizar pruebas.

## Estructura del proyecto

El proyecto está dividido en cuatro capas:

```text
NexoHogar/
│
├── src/
│   ├── Core.Domain/
│   ├── Core.Application/
│   ├── Infrastructure/
│   └── Presentation.API/
│
├── NexoHogar.slnx
└── README.md
```

Cada capa tiene una responsabilidad:

- **Core.Domain:** contiene las entidades y enumeraciones del sistema.
- **Core.Application:** contiene las interfaces y los servicios de aplicación.
- **Infrastructure:** contiene las implementaciones de los repositorios.
- **Presentation.API:** contiene la API, los endpoints y la configuración del proyecto.

## Entidades creadas

Para esta primera versión se definieron cinco entidades:

- **Cliente:** información de los clientes.
- **Contrato:** datos de los contratos de servicio.
- **Técnico:** información de los técnicos y sus especialidades.
- **Cuadrilla:** equipos de trabajo.
- **OrdenServicio:** solicitudes de servicio y su asignación.

Todas las entidades heredan de `BaseEntity`, que incluye un identificador único (`Guid`) y la fecha de creación (`CreatedAt`).

## Inyección de dependencias

Se configuró la inyección de dependencias de .NET para conectar los servicios con sus respectivas interfaces e implementaciones.

También se realizaron pruebas para comprobar los tres ciclos de vida:

- **Transient:** genera una instancia nueva cada vez que se solicita.
- **Scoped:** mantiene la misma instancia durante una solicitud HTTP.
- **Singleton:** utiliza una única instancia durante toda la ejecución de la aplicación.

Se creó un ejemplo con el servicio y el repositorio de clientes para comprobar la comunicación entre las capas.

El repositorio utilizado en esta fase almacena los datos en memoria. La conexión con PostgreSQL se desarrollará posteriormente.

## Middleware de excepciones

Se implementó un middleware para gestionar los errores de la API y devolver respuestas mediante `ProblemDetails`, siguiendo el formato RFC 7807.

Se contemplaron los siguientes casos:

| Excepción | Código HTTP |
|---|---:|
| KeyNotFoundException | 404 |
| InvalidOperationException | 400 |
| Exception | 500 |

En el caso de los errores internos (500), la respuesta no muestra información técnica ni trazas de ejecución.

## Endpoints de prueba

Se crearon los siguientes endpoints para comprobar el funcionamiento de la API:

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/health` | Comprueba que la API está funcionando. |
| GET | `/prueba-error/404` | Prueba el error 404. |
| GET | `/prueba-error/400` | Prueba el error 400. |
| GET | `/prueba-error/500` | Prueba el error 500. |
| GET | `/prueba-di` | Prueba la inyección de dependencias del servicio de clientes. |
| GET | `/prueba-ciclos-vida` | Comprueba los ciclos de vida de DI. |

## Requisitos

- Tener instalado el SDK de .NET 10.
- Tener Git instalado.

## Cómo ejecutar el proyecto

Clonar el repositorio:

```bash
git clone https://github.com/reiunet/NexoHogar.git
```

Entrar en la carpeta del proyecto:

```bash
cd NexoHogar
```

Restaurar las dependencias:

```bash
dotnet restore
```

Compilar la solución:

```bash
dotnet build
```

Ejecutar la API:

```bash
dotnet run --project src/Presentation.API
```

La dirección local de la API aparecerá en la consola al iniciar la aplicación.

## Autores

- Reinaldo Benitez
- Francisco Villasmil

**Desarrollo de Aplicaciones Web – UNET**
