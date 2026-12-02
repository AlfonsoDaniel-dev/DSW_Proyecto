# DSW_Proyecto

API REST de un e-commerce hecha con ASP.NET Core (.NET 10), Entity Framework Core y PostgreSQL. Incluye catálogo, carrito, direcciones, pedidos y un panel de administración, con autenticación por JWT.

## Tecnologías

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core + Npgsql (PostgreSQL)
- Autenticación JWT (Bearer) con roles
- Swagger (Swashbuckle) para la documentación
- DotNetEnv para leer variables desde `.env`

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- PostgreSQL

## Instalación

1. Clona el repositorio y entra a la carpeta del proyecto.
2. Copia `.env.example` a `.env` y ajusta los valores:

   ```
   DB_CONNECTION_STRING=Host=localhost;Port=5432;Database=proyectoDSW;Username=usuario;Password=contrasena
   JWT_KEY=una-clave-de-al-menos-32-caracteres
   JWT_ISSUER=DSW_Proyecto
   JWT_AUDIENCE=DSW_Proyecto.Clientes
   JWT_EXPIRATION_MINUTES=120
   ADMIN_CORREO=admin@ecommerce.com
   ADMIN_CONTRASENA=tu-contrasena
   ```

3. Aplica las migraciones para crear la base de datos:

   ```
   dotnet ef database update
   ```

4. Ejecuta el proyecto:

   ```
   dotnet run
   ```

La API queda en `http://localhost:5084` (o `https://localhost:7255`). La documentación de Swagger está en `/swagger`.

## Endpoints principales

| Ruta | Descripción | Acceso |
|------|-------------|--------|
| `/api/auth` | Registro, login y datos del usuario (`/yo`) | Público / autenticado |
| `/api/productos`, `/api/categorias` | Consulta del catálogo | Público |
| `/api/carrito` | Ver y modificar el carrito | Autenticado |
| `/api/direcciones` | CRUD de direcciones y dirección predeterminada | Autenticado |
| `/api/pedidos` | Crear, consultar y cancelar pedidos | Autenticado |
| `/api/perfil` | Ver y actualizar el perfil | Autenticado |
| `/api/admin/productos` | Gestión de productos (activar/desactivar) | Administrador |
| `/api/admin/categorias` | Gestión de categorías (activar/desactivar) | Administrador |
| `/api/admin/pedidos` | Consulta y cambio de estado de pedidos | Administrador |
| `/api/admin/resumen` | Resumen general | Administrador |

Para usar los endpoints protegidos, obtén un token en `POST /api/auth/login` y envíalo en el encabezado `Authorization: Bearer <token>`.

## Estructura

```
controllers/    Endpoints de la API
services/       Lógica de negocio y validaciones
repositories/   Acceso a datos (PostgreSQL)
models/         Entidades
DTOs/           Objetos de entrada y salida
data/           DbContext de EF Core
Migrations/     Migraciones de la base de datos
```

## CORS

Los orígenes permitidos se configuran en `appsettings.json` (`Cors:OrigenesPermitidos`). Por defecto: `localhost:5173`, `localhost:3000` y `127.0.0.1:5500`.
