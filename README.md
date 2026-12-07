# ReventaBoliche

Plataforma de reventa segura de entradas de boliches y eventos para estudiantes universitarios.
Se compone de una **Web API REST** (.NET 10 + SQL Server) con autenticación JWT y dos roles, y de una
**interfaz web** (React + Vite) que la consume.

- **Versión de .NET:** .NET 10 (`net10.0`), ASP.NET Core Web API + Entity Framework Core 10
- **Interfaz:** React 18 + Vite (Node.js 20 o superior)
- **Base de datos:** SQL Server (LocalDB o instancia local)
- **Asignatura:** Programación Web III — Universidad Privada del Valle, Santa Cruz – Bolivia

## Integrantes

| Integrante | Usuario de GitHub |
|---|---|
| Andre Dellien Linale | — |
| Luis Andrés Suárez Andrade | `LuisSuarez11` |
| Aldo Flores Maquera | `aldogflores` |

**Repositorio Git:** <https://github.com/LuisSuarez11/ReventaBoliche>

## Estructura

```
ReventaBoliche.Api/        Web API (.NET 10)
  Controllers/             controladores delgados: reciben la petición, aplican [Authorize] y traducen el resultado a HTTP
  Services/                lógica de negocio (una clase por recurso, con su interfaz), hash PBKDF2, emisión de JWT
  DTOs/                    DTO de entrada y de salida (las entidades no se exponen)
  Models/                  entidades del dominio y enums
  Data/                    AppDbContext, configuración EF Core y datos de prueba
  Migrations/              migraciones de EF Core
ReventaBoliche.Web/        Interfaz web (React + Vite)
  src/api/                 cliente HTTP (adjunta el JWT, traduce errores) y endpoints por recurso
  src/auth/                sesión (sessionStorage), contexto de autenticación y rutas protegidas
  src/pages/               pantallas
  src/components/          layout y componentes de formulario
  src/utils/               validaciones, formato y utilidades
Evidencias_UI_ReventaBoliche.pdf        capturas de la interfaz con ambos roles
Evidencias_BackEnd_ReventaBoliche.pdf   pruebas en Swagger con JWT (200/201/204, 400, 401, 403, 404)
```

### Responsabilidad de cada capa

| Capa | Qué hace | Qué no hace |
|---|---|---|
| **Controllers** | Ruta, verbo HTTP, `[Authorize(Roles = ...)]`, validación automática del DTO (`[ApiController]`) y conversión de `Resultado<T>` a 200/201/204/400/401/403/404 (`ApiControllerBase.Responder`). | No consulta la base de datos ni contiene reglas de negocio. |
| **Services** | Reglas de negocio (precio máximo 120 %, publicar hasta 2 h antes del evento, solo el dueño publica, comprador distinto del vendedor, regeneración del código de entrada, control de concurrencia con `RowVersion`), acceso a datos con EF Core y propiedad de los recursos por usuario. Devuelven `Resultado<T>`, sin depender de HTTP. | No conocen `HttpContext`; el usuario llega como `UsuarioActual`. |
| **DTOs** | Contrato de la API con Data Annotations (`Required`, `Range`, `EmailAddress`, `MinLength`...). Nunca se expone una entidad. | Sin lógica. |
| **Models** | Entidades y enums del dominio. | Sin dependencias de HTTP. |
| **Data** | `AppDbContext`: relaciones, índices, restricciones, conversiones de enums y datos sembrados. | |

## Probar en Swagger con JWT

1. Abrir `http://localhost:5273/swagger`.
2. Ejecutar `POST /api/auth/login` con una cuenta de prueba y copiar el valor de `token`.
3. Pulsar **Authorize**, pegar el token y confirmar. Swagger lo envía como `Authorization: Bearer ...`.
4. Sin token los endpoints protegidos responden 401; con rol Estudiante las acciones de administrador responden 403.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server local (SQL Server Express, Developer o **LocalDB**, que viene con Visual Studio)
- [Node.js](https://nodejs.org) 20 o superior
- Herramienta de migraciones: `dotnet tool install --global dotnet-ef`

## Configuración y ejecución

1. **Clonar el repositorio**

   ```powershell
   git clone https://github.com/LuisSuarez11/ReventaBoliche.git
   cd ReventaBoliche
   ```

2. **Configurar la conexión a SQL Server** en `ReventaBoliche.Api/appsettings.json`.
   El valor por defecto usa LocalDB con autenticación de Windows (sin usuario ni contraseña):

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ReventaBolicheDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

   Para otra instancia cambie el `Server` (por ejemplo `Server=localhost;` o `Server=.\\SQLEXPRESS;`).
   Si usa autenticación SQL use `User Id=<usuario>;Password=<contraseña>;` **sin subir credenciales reales**.

   La sección `Jwt` del mismo archivo trae una clave **de ejemplo solo para desarrollo**. En un entorno real
   reemplácela con la variable de entorno `Jwt__Key`.

3. **Aplicar las migraciones** (crea la base, las 6 tablas y carga los datos de prueba con `HasData`):

   ```powershell
   cd ReventaBoliche.Api
   dotnet ef database update
   ```

   En modo `Development` la API también aplica las migraciones pendientes al iniciar.

4. **Ejecutar la API** (queda en <http://localhost:5273>):

   ```powershell
   dotnet run --launch-profile http
   ```

   Swagger UI: <http://localhost:5273/swagger> (botón **Authorize** para pegar el JWT de `POST /api/auth/login`).

5. **Ejecutar la interfaz web** en otra terminal (queda en <http://localhost:5173>):

   ```powershell
   cd ReventaBoliche.Web
   npm install
   npm run dev
   ```

   Vite reenvía las llamadas `/api` a la API en `http://localhost:5273`.

## Cuentas de prueba (datos sembrados)

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@example.com` | `Admin123!` |
| Estudiante | `ana@example.com`, `bruno@example.com`, `carla@example.com`, `diego@example.com` | `Demo123!` |

Son datos de prueba del entorno de desarrollo. También se puede crear una cuenta de estudiante desde la pantalla *Registro*.

## Roles y permisos

| Acción | Estudiante | Administrador |
|---|---|---|
| Ver eventos, boliches y ofertas | Sí | Sí |
| Registrar, anular y publicar **sus** entradas, comprar | Sí | No (la interfaz no lo ofrece) |
| Ver el código de una entrada | Solo la propia | Todas |
| Crear, editar y eliminar boliches y eventos | No (403) | Sí |
| Listar usuarios, validar entradas en puerta | No (403) | Sí |

La API valida el JWT y el rol en cada endpoint (401 sin sesión, 403 sin permiso). La interfaz oculta lo no permitido,
pero la restricción real está en la API.

## Interfaz: seguridad y manejo de errores

- El JWT se guarda solo en `sessionStorage`, se adjunta como `Authorization: Bearer` desde un único cliente HTTP
  (`src/api/http.js`), no se muestra ni se escribe en consola y se elimina al cerrar sesión.
- Si la API responde 401 con un token, se limpia la sesión y se vuelve al login. Las vistas protegidas
  (`ProtectedRoute`) redirigen al login sin sesión y muestran "Acceso denegado" con un rol insuficiente.
- Los formularios validan antes de enviar y muestran el mensaje junto al campo; los errores de la API
  (`ProblemDetails`: 400, 403, 404, 500 o caída de red) se muestran en un aviso claro.

## Endpoints principales

| Método y ruta | Acceso |
|---|---|
| `POST /api/auth/login` | público |
| `POST /api/usuarios` (registro de estudiante) | público |
| `GET /api/usuarios`, `GET /api/usuarios/{id}`, `GET /api/usuarios/{id}/entradas` | admin / propio usuario |
| `GET /api/boliches`, `GET /api/boliches/{id}` | autenticado |
| `POST`, `PUT /api/boliches/{id}`, `DELETE /api/boliches/{id}` | administrador |
| `GET /api/eventos`, `GET /api/eventos/{id}`, `GET /api/eventos/{id}/publicaciones` | autenticado |
| `POST`, `PUT /api/eventos/{id}`, `DELETE /api/eventos/{id}`, `GET /api/eventos/{id}/entradas` | administrador |
| `GET /api/entradas`, `GET /api/entradas/{id}`, `POST /api/entradas`, `DELETE /api/entradas/{id}` | propietario (admin: todas) |
| `PUT /api/entradas/validar/{codigo}` | administrador |
| `GET /api/publicaciones`, `GET /api/publicaciones/{id}`, `POST /api/publicaciones` | autenticado |
| `PUT`, `DELETE /api/publicaciones/{id}` | vendedor o administrador |
| `PUT /api/publicaciones/{id}/comprar` | autenticado (el comprador es quien tiene la sesión) |
| `GET /api/transferencias`, `GET /api/transferencias/{id}` | comprador, vendedor o administrador |

Reglas del dominio: precio de reventa máximo del 120 % del original, no publicar a menos de 2 horas del evento,
mayor de 18 años, correo y DNI únicos, un comprador distinto del vendedor, y el código de la entrada se regenera en cada
transferencia. Los errores 400, 403 y 404 se devuelven en formato `ProblemDetails`.

## Modelo de datos

Boliche 1:N Evento · Evento 1:N Entrada · Usuario 1:N Entrada · Entrada 1:N Publicación ·
Usuario 1:N Publicación · Publicación 1:0..1 Transferencia · Usuario 1:N Transferencia.
Todas las claves foráneas usan borrado restringido. `Usuario` guarda `PasswordHash` (PBKDF2) y `Rol`.
