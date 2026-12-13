# NexoHogar

Proyecto desarrollado para la asignatura **Desarrollo de Aplicaciones Web** de la Universidad Nacional Experimental del Táchira (UNET).

NexoHogar es una aplicación web corporativa diseñada para gestionar los servicios técnicos del hogar, enfocándose en las áreas de climatización, plomería y electricidad. El sistema centraliza la administración de clientes, contratos, técnicos, cuadrillas, inventario de materiales y la ejecución de órdenes de servicio, garantizando la trazabilidad operativa.

## Arquitectura y Fases de Desarrollo

El proyecto se construyó utilizando **.NET 10**, siguiendo los principios de **Onion Architecture (Clean Architecture)** y el estándar de errores **RFC 7807**.

El desarrollo se dividió en las siguientes fases progresivas:

- **Fase 1 y 2 (Dominio y Persistencia):** Configuración de las cuatro capas y la estructura inicial del Middleware. Posteriormente, se implementó la persistencia real con **PostgreSQL 15** y **Entity Framework Core 10**, aplicando Fluent API, Borrado Lógico (Soft Delete), ampliación del modelo con inventario (`Material`, `Herramienta`) y la lógica de negocio para validación de stock y KPIs.
- **Fase 3 (Seguridad y Frontend):** Implementación de seguridad Stateless con **JWT**, encriptación de contraseñas (PBKDF2) y Control de Acceso Basado en Roles (RBAC: Admin y Employee). Se habilitaron políticas CORS y se desarrolló la interfaz visual utilizando **React 18 + Tailwind CSS**, creando las vistas de Login y un Dashboard que consume los KPIs en tiempo real, adaptándose dinámicamente al rol del usuario.

---

## Tecnologías utilizadas

- **Backend:** .NET 10, C# 14, ASP.NET Core Web API.
- **Persistencia:** PostgreSQL 15, Entity Framework Core 10 (Code-First).
- **Seguridad:** JWT (JSON Web Tokens), PBKDF2, FluentValidation.
- **Frontend:** React 18, Vite, Tailwind CSS, Axios.
- **Control de versiones:** Git y GitHub.
- **Pruebas de API:** Postman / cURL.

## Estructura del proyecto

El proyecto está desacoplado en cuatro capas para el backend y una carpeta independiente para el frontend:

```text
NexoHogar/
│
├── frontend/             # Aplicación SPA en React (Login y Dashboard)
│
├── src/
│   ├── Core.Domain/      # Entidades puras, Enums (Roles) y excepciones
│   ├── Core.Application/ # Interfaces, DTOs, Validadores y Servicios (Auth, KPI)
│   ├── Infrastructure/   # DbContext, Fluent API, Repositorios, JWT y Seeder
│   └── Presentation.API/ # Controladores, Middleware RFC 7807 y Configuración DI
│
└── NexoHogar.slnx
```

Cada capa tiene una responsabilidad específica:

- **Core.Domain:** Contiene las entidades y enumeraciones del sistema. No tiene dependencias a paquetes externos.
- **Core.Application:** Alberga las interfaces, DTOs, la lógica de negocio y las validaciones (FluentValidation).
- **Infrastructure:** Implementa el acceso a datos (PostgreSQL), la seguridad (JWT/Hash) y los repositorios.
- **Presentation.API:** Expone los endpoints HTTP, maneja el pipeline de middleware y configura CORS.
- **Frontend:** Interfaz de usuario construida con React para consumir la API REST.

## Entidades y Base de Datos

El modelo de datos abarca el flujo completo del negocio e incluye entidades como: `Cliente`, `Contrato`, `Técnico`, `Cuadrilla`, `Material`, `Herramienta`, `OrdenServicio`, `Usuario` y relaciones transaccionales como `ConsumoOrden` y `CuadrillaTecnico`.

Todas las entidades heredan de `BaseEntity`, que incluye un identificador único (`Guid`), fechas de auditoría (`CreatedAt`, `LastModifiedAt`) y campos para el borrado lógico (`IsDeleted`, `DeletedAt`).

## Seguridad y Middleware

Se implementó un Middleware global para gestionar las excepciones de la API, devolviendo respuestas estandarizadas mediante `ProblemDetails` (RFC 7807). Se contemplan códigos como:

| Excepción / Caso | Código HTTP | Descripción |
|---|---:|---|
| `KeyNotFoundException` | 404 | Recurso no encontrado. |
| `InvalidOperationException` | 400 | Solicitud inválida o regla de negocio incumplida. |
| Conflictos de negocio | 409 | Conflicto en el estado del recurso. |
| `Exception` | 500 | Error interno del servidor (sin exponer trazas). |

Para la seguridad, el sistema utiliza autenticación Stateless con JWT. Al iniciar sesión, la API valida las credenciales contra la base de datos y emite un token firmado con los *claims* del usuario. Los endpoints están protegidos con `[Authorize]` y restringidos por roles (`Admin` y `Employee`).

### Usuarios Semilla (Data Seeding)

Al arrancar el sistema por primera vez, se crean automáticamente dos usuarios para pruebas:

- **Administrador:** `admin` / `Admin123!` (Permisos totales: consultar, crear y eliminar).
- **Empleado:** `empleado` / `Empleado123!` (Puede consultar y crear, pero no eliminar).

## Endpoints Principales y de Prueba

### Endpoints de Negocio (Fase 2 y 3)

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/auth/login` | Autenticación y generación de Token JWT. |
| GET | `/api/kpi/...` | Consulta de indicadores (contratos por vencer, ocupación, etc.). |
| GET | `/api/clientes` | Listar clientes (Admin y Employee). |
| DELETE | `/api/clientes/{id}` | Eliminar cliente lógicamente (Solo Admin). |

### Endpoints de Prueba (Middleware RFC 7807)

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/health` | Verificación básica del estado de la API. |
| GET | `/api/clientes/error-404` | Fuerza un error 404 (Not Found). |
| GET | `/api/clientes/error-400` | Fuerza un error 400 (Bad Request). |
| GET | `/api/clientes/error-409` | Fuerza un error 409 (Conflict). |

## Cómo ejecutar el proyecto

### Requisitos Previos

- SDK de .NET 10
- Node.js (v20 o superior)
- PostgreSQL 15
- Herramienta `dotnet-ef` (instalar con `dotnet tool install --global dotnet-ef`)

### 1. Backend (API .NET)

Clonar el repositorio y entrar en la carpeta del proyecto:

```bash
git clone https://github.com/reiunet/NexoHogar.git
cd NexoHogar
```

Restaurar dependencias y compilar:

```bash
dotnet restore
dotnet build
```

Aplicar migraciones a la base de datos (requiere PostgreSQL en ejecución):

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Presentation.API
```

Ejecutar la API:

```bash
dotnet run --project src/Presentation.API
```

La API estará disponible en el puerto indicado por la consola (por defecto `http://localhost:5292`).

### 2. Frontend (React)

En una nueva terminal, dentro de la carpeta del proyecto:

```bash
cd frontend
npm install
npm run dev
```

La interfaz visual estará disponible en `http://localhost:5173`.

## Autores

- Reinaldo Benitez
- Francisco Villasmil

**Desarrollo de Aplicaciones Web – UNET**
