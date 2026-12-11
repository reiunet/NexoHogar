
# NexoHogar - Backend API

Sistema de gestión operativa para servicios técnicos residenciales (climatización, plomería y electricidad). Desarrollado como proyecto para la asignatura **Desarrollo de Aplicaciones Web (UNET)**.

Arquitectura **Onion (Clean Architecture)** con **.NET 10**, **Entity Framework Core 10**, **PostgreSQL 15** y manejo de errores bajo el estándar **RFC 7807**.

---

## 🛠️ Stack Tecnológico y Dependencias

*   **Backend:** .NET 10 (C# 14), ASP.NET Core Web API.
*   **ORM & Base de Datos:** Entity Framework Core 10, Npgsql (PostgreSQL 15).
*   **Manejo de Errores:** Middleware personalizado con `ProblemDetails` (RFC 7807).
*   **Documentación API:** OpenAPI (nativo de .NET 10).

### Paquetes NuGet Instalados
*   `Npgsql.EntityFrameworkCore.PostgreSQL` (v10.0.0) - *En la capa Infrastructure.*
*   `Microsoft.EntityFrameworkCore.Design` (v10.0.0) - *En la capa Presentation.API (para migraciones).*
*   `Swashbuckle.AspNetCore` (Opcional, si se usa Swagger en lugar de OpenAPI).

---

## 📋 Requisitos Previos

1.  **SDK de .NET 10** instalado.
2.  **PostgreSQL 15** (o superior) instalado y corriendo.
3.  **Herramienta de EF Core** (para migraciones):
    ```bash
    dotnet tool install --global dotnet-ef
    ```

---

## 🚀 Cómo Ejecutar el Proyecto

**1. Clonar el repositorio**
```bash
git clone https://github.com/reiunet/NexoHogar.git
cd NexoHogar
```

**2. Restaurar dependencias y compilar**
```bash
dotnet restore
dotnet build
```

**3. Configurar la Base de Datos**
*   Asegúrarse de tener PostgreSQL corriendo.
*   Crear la base de datos `NexoHogarDb` (puedes usar pgAdmin o `psql`).
*   Abre el archivo `src/Presentation.API/appsettings.json` y configura tu cadena de conexión:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Host=localhost;Port=5432;Database=NexoHogarDb;Username=postgres;Password=TU_PASSWORD"
    }
    ```

**4. Aplicar Migraciones y Seeding**
Este comando creará las tablas e insertará los datos de prueba (clientes, técnicos, contratos y órdenes):
```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Presentation.API
```

**5. Ejecutar la API**
```bash
dotnet run --project src/Presentation.API
```
La API estará disponible en el puerto que indique la consola (por defecto `http://localhost:5292`).

---

## 🧪 Verificación y Pruebas (Endpoints)

Para motivos de la defensa usamos `curl`, pero Postman puede instalarse y usarse tambien. Probar los siguientes endpoints:

*   **Health Check:**
    ```bash
    curl http://localhost:5292/health
    ```
    *Respuesta esperada:* `{"status":"OK","project":"NexoHogar"}`

*   **Listar Clientes (GET):**
    ```bash
    curl http://localhost:5292/api/clientes
    ```
    *Devuelve los clientes sembrados en PostgreSQL.*

*   **Soft Delete de Cliente (DELETE):**
    ```bash
    curl -X DELETE http://localhost:5292/api/clientes/{id}
    ```

*   **Probar Middleware RFC 7807 (Errores):**
    ```bash
    curl -i http://localhost:5292/api/clientes/error-404
    curl -i http://localhost:5292/api/clientes/error-400
    curl -i http://localhost:5292/api/clientes/error-409
    ```
    *Devuelven JSON con `application/problem+json`.*

---

## 🗄️ Modelo de Entidades (Fase 1 y 2)

Actualmente, el núcleo del sistema cuenta con **5 entidades** mapeadas a PostgreSQL. Todas heredan de `BaseEntity` (`Id`, `CreatedAt`, `LastModifiedAt`, `IsDeleted`, `DeletedAt`).

1.  **Cliente:** `Identificacion` (único), `Nombre`, `Direccion`.
2.  **Contrato:** `NumeroContrato` (único), `BudgetAmount` (decimal 18,2), `FechaInicio`, `FechaFin`, `ClienteId` (FK).
3.  **Tecnico:** `Codigo` (único), `Nombre`, `Especialidad`.
4.  **Cuadrilla:** `Codigo` (único), `Responsable`.
5.  **OrdenServicio:** `NumeroOrden` (único), `FechaInicioProgramada`, `FechaFinProgramada`, `Estado`, `ContratoId` (FK), `CuadrillaId` (FK opcional).

> **Nota sobre el alcance:** En esta iteración nos enfocamos en que el flujo principal (Cliente → Contrato → Orden) funcionara correctamente con persistencia real. Tenemos contemplado agregar en las siguientes fases las entidades de inventario (`Material`, `Equipo`) y transaccionales (`ConsumoMaterial`, `AsignacionTecnico`) para completar el control de recursos y KPIs, siguiendo el mismo patrón de Fluent API.

---

## 🏗️ Estructura del Proyecto (Onion Architecture)

*   `src/Core.Domain`: Entidades puras y `BaseEntity`. Sin dependencias externas.
*   `src/Core.Application`: Interfaces (`IClienteRepository`, `ITecnicoRepository`) y excepciones de dominio.
*   `src/Infrastructure`: `NexoHogarDbContext`, configuraciones Fluent API (`IEntityTypeConfiguration`), repositorios (`ClienteRepository`) y migraciones.
*   `src/Presentation.API`: Controladores (`ClientesController`, `TecnicosController`), `ExceptionMiddleware`, `Program.cs` y `appsettings.json`.

---

## 👥 Autores

*   Reinaldo Benitez
*   Francisco Villasmil

*Proyecto desarrollado para la materia Desarrollo de Aplicaciones Web - UNET (2026).*
