# Proyecto final para la asignatura de Desarrollo de Aplicaciones Web (DAW) en el máster de Desarrollo de Aplicaciones y Servicios Web de la Universidad de Alicante.

API REST para la gestión de reservas y carta de restaurante, desarrollada con ASP.NET Core y Entity Framework Core.

## Arquitectura

El proyecto sigue una arquitectura por capas:

- `Controllers`: capa HTTP. Solo recibe peticiones y devuelve respuestas.
- `Services`: capa de negocio. Contiene validaciones y transformaciones.
- `DTOs`: contratos de entrada/salida para API.
- `Data`:
  - `AppDbContext`
  - configuraciones EF Core (`Configurations`)
  - seed de datos (`Seed/DbInitializer`)
- `Models`:
  - `Entities`
  - `Enums`
- `Mappings`: mapeos manuales entidad/DTO.
- `Middleware`: manejo uniforme de errores con `ExceptionMiddleware`.

## Stack tecnológico

- `.NET 10` (`net10.0`)
- `ASP.NET Core Web API`
- `Entity Framework Core 10` (SQL Server)
- `JWT Bearer Authentication`
- `Swagger / OpenAPI` (`Swashbuckle`)

Paquetes principales (`daw-back.csproj`):

- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Swashbuckle.AspNetCore`

## Estructura del repositorio

- `daw-back.slnx`
- `daw-back/` (proyecto Web API)
- `.gitignore`, `.gitattributes`

## Requisitos previos

- SDK `.NET 10`
- SQL Server (local o remoto)
- Visual Studio 2022 o VS Code

## Configuración

### `appsettings.Development.json`

Revisar al menos:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:Key` (mínimo 32 caracteres)
- `Cors:AllowedOrigins`

## Cómo levantar el proyecto

Desde la raíz del repositorio:

```bash
dotnet restore
dotnet build
dotnet run --project daw-back/daw-back.csproj
```

Swagger:

- `https://localhost:7203/swagger` (puerto orientativo)

> En `Development`, el seed se ejecuta automáticamente al arrancar mediante `DbInitializer`.

## Migraciones EF Core

### Opción A (CLI)

```bash
dotnet ef migrations add NombreMigracion --project daw-back/daw-back.csproj
dotnet ef database update --project daw-back/daw-back.csproj
```

### Opción B (Package Manager Console)

Seleccionar proyecto por defecto `daw-back` y ejecutar:

```powershell
Add-Migration NombreMigracion
Update-Database
```

## Autenticación JWT en Swagger

1. Ejecutar login:
   - `POST /api/admin/auth/login`
2. Copiar el `token` de la respuesta.
3. Pulsar `Authorize` en Swagger.
4. Pegar **solo el token**.

## Seed inicial (Development)

`DbInitializer` crea automáticamente si no existe:

- Idiomas: `es`, `en`
- Usuario admin:
  - Email: `admin@restaurante.com`
  - Password: `Admin123*`
- Zonas base
- Reglas de apertura base
- Catálogo de prueba (si está habilitado en seed)

## Endpoints principales

### Salud

- `GET /api/public/salud`
- `GET /api/public/salud/db`

### Público - Menú

- `GET /api/menu/platos`
- `GET /api/menu/platos/{id}`

### Público - Reservas (modelo interno)

- `POST /api/reservas`
- `GET /api/reservas/{codigoReserva}?email=...|telefono=...`
- `PUT /api/reservas/{codigoReserva}`
- `DELETE /api/reservas/{codigoReserva}`

### Público - Capa de adaptación para Front

- `GET /api/public/nuevaReserva`
- `GET /api/public/seleccionHorario`
- `POST /api/public/guardarReserva`

### Admin - Auth

- `POST /api/admin/auth/login`

### Admin - Platos

- `GET /api/admin/platos`
- `GET /api/admin/platos/{id}`
- `POST /api/admin/platos`
- `PUT /api/admin/platos/{id}`
- `DELETE /api/admin/platos/{id}`
- `POST /api/admin/platos/{id}/imagen` (`multipart/form-data`)

### Admin - Reservas

- `GET /api/admin/reservas`
- `GET /api/admin/reservas/{codigoReserva}`
- `PUT /api/admin/reservas/{codigoReserva}`
- `DELETE /api/admin/reservas/{codigoReserva}`

### Admin - Categorías

- `GET /api/admin/categorias`
- `GET /api/admin/categorias/{id}`
- `POST /api/admin/categorias`
- `PUT /api/admin/categorias/{id}`
- `DELETE /api/admin/categorias/{id}`

### Admin - Reglas de apertura

- `GET /api/admin/reglasapertura`
- `GET /api/admin/reglasapertura/{id}`
- `POST /api/admin/reglasapertura`
- `PUT /api/admin/reglasapertura/{id}`
- `DELETE /api/admin/reglasapertura/{id}`

## Ejemplos de uso

### Login admin

```http
POST /api/admin/auth/login
Content-Type: application/json

{
  "email": "admin@restaurante.com",
  "password": "Admin123*"
}
```

### Crear plato (admin)

```http
POST /api/admin/platos
Authorization: Bearer <token>
Content-Type: application/json

{
  "categoriaId": "GUID",
  "subcategoriaId": "GUID",
  "idiomaId": "GUID",
  "precio": 14.5,
  "imageUrl": null,
  "estaActivo": true,
  "nombre": "Pizza de prueba",
  "descripcion": "Descripción",
  "alergenoIds": ["GUID"]
}
```

### Guardar reserva (adaptador front)

```http
POST /api/public/guardarReserva
Content-Type: application/json

{
  "nombreCliente": "Cliente Demo",
  "fecha": "2026-04-26",
  "hora": "20:00",
  "numeroPersonas": 4,
  "telefonoContacto": "600000000",
  "emailContacto": "demo@correo.com",
  "notas": "Mesa junto a ventana",
  "codigoZona": "SALON"
}
```

## Notas de implementación

- Controladores ligeros, lógica en servicios.
- Manejo de errores centralizado en `ExceptionMiddleware`.
- Soporte de internacionalización con fallback a `es` en recursos traducibles.
- Actualizaciones parciales habilitadas en endpoints de modificación relevantes.