# NexoHogar - Fase 1
Proyecto de Desarrollo de Aplicaciones Web (UNET).
Arquitectura Onion con .NET 10, Middleware RFC 7807 y entidades de dominio base.

## Requisitos
- .NET 10 SDK

## Cómo ejecutar
1. Clonar el repositorio.
2. Restaurar dependencias: `dotnet restore`
3. Compilar: `dotnet build`
4. Ejecutar la API: `dotnet run --project src/Presentation.API`
5. La API estará disponible en el puerto que indique la consola (por defecto `http://localhost:5292`).

## Verificación
- `GET /health` -> Devuelve `{"status":"OK","project":"NexoHogar"}` para verificar que la API corre.

## Autores
- Reinaldo Benitez
- Francisco Villasmil