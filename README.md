# ReventaBoliche API

Web API REST para la reventa segura de entradas de boliches y eventos entre estudiantes universitarios.
Permite emitir entradas, publicarlas en reventa (tope del 120 % del precio original), comprarlas y validarlas en puerta.
Cada compra cambia de dueño la entrada, **regenera su código** y registra una transferencia.

- **Versión de .NET:** .NET 10 (`net10.0`), ASP.NET Core Web API + Entity Framework Core 10
- **Base de datos:** SQL Server (LocalDB o instancia local)
- **Asignatura:** Programación Web III — Universidad Privada del Valle, Santa Cruz – Bolivia

## Integrantes

| Integrante | Usuario de GitHub |
|---|---|
| Andre Dellien Linale | `<usuario-github-andre>` |
| Luis Andrés Suárez Andrade | `LuisSuarez11` |
| Aldo Flores Maquera | `<usuario-github-aldo>` |

**Repositorio Git:** <https://github.com/LuisSuarez11/ReventaBoliche>

> Completar los usuarios y el enlace antes de entregar.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server local (SQL Server Express, Developer o **LocalDB**, que viene con Visual Studio)
- Herramienta de migraciones: `dotnet tool install --global dotnet-ef`

## Configuración y ejecución

1. **Clonar y entrar a la carpeta del proyecto**

   ```powershell
   git clone https://github.com/LuisSuarez11/ReventaBoliche.git
   cd ReventaBoliche/ReventaBoliche.Api
   ```

2. **Configurar la cadena de conexión** en `ReventaBoliche.Api/appsettings.json`.
   El valor por defecto usa LocalDB con autenticación de Windows (sin usuario ni contraseña):

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ReventaBolicheDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

   Para una instancia local de SQL Server cambie el `Server`, por ejemplo `Server=localhost;` o `Server=.\\SQLEXPRESS;`.
   Si usa autenticación SQL, use un ejemplo como `User Id=<usuario>;Password=<contraseña>;` **sin subir credenciales reales al repositorio**.

3. **Aplicar las migraciones** (crea la base de datos, las 6 tablas y carga los datos de prueba con `HasData`):

   ```powershell
   dotnet ef database update
   ```

   En modo `Development` la aplicación también aplica las migraciones pendientes al iniciar.

4. **Ejecutar la API**

   ```powershell
   dotnet run --launch-profile http
   ```

5. **Abrir Swagger UI:** <http://localhost:5273/swagger>

## Datos de prueba

| Recurso | Datos cargados |
|---|---|
| Boliches | 1 Boliche Aura (cap. 300), 2 Boliche Nébula (cap. 150) |
| Eventos | 1 Fiesta de Bienvenida 2027 (Bs 80), 2 Noche de Carnaval (Bs 60), 3 Panoween (**Finalizado**, Bs 100) |
| Usuarios | 1 Ana, 2 Bruno, 3 Carla, 4 Diego |
| Entradas | 1 y 3 `Valida`, 2 `EnVenta`, 4 `Usada`, 5 `Anulada` (evento 1); 6 `Valida` (evento finalizado); 7 `Valida` (evento 2) |
| Publicaciones | 1 `Activa` (entrada 2, Bs 90), 2 `Vendida` |
| Transferencias | 1 (publicación 2, comprador 4) |

Códigos de entrada de prueba: `ENT-SEED-0001` … `ENT-SEED-0007`.

## Endpoints (21)

| RF | Método y ruta | Respuestas |
|---|---|---|
| 01 | `GET /api/boliches` | 200 |
| 02 | `GET /api/boliches/{id}` | 200, 404 |
| 03 | `GET /api/eventos` (con publicaciones activas y precio mínimo) | 200 |
| 04 | `GET /api/eventos/{id}` | 200, 404 |
| 05 | `GET /api/eventos/{id}/entradas?estado=` | 200, 404 |
| 06 | `GET /api/eventos/{id}/publicaciones` | 200, 404 |
| 07 | `POST /api/usuarios` | 201 + Location, 400 |
| 08 | `GET /api/usuarios/{id}` | 200, 404 |
| 09 | `GET /api/usuarios/{id}/entradas` | 200, 404 |
| 10 | `GET /api/entradas?eventoId=&propietarioId=&estado=` | 200 |
| 11 | `GET /api/entradas/{id}` | 200, 404 |
| 12 | `POST /api/entradas` | 201 + Location, 400 |
| 13 | `DELETE /api/entradas/{id}` | 204, 400, 404 |
| 14 | `PUT /api/entradas/validar/{codigo}` | 200, 400, 404 |
| 15 | `GET /api/publicaciones?eventoId=&estado=&precioMax=` | 200 |
| 16 | `GET /api/publicaciones/{id}` | 200, 404 |
| 17 | `POST /api/publicaciones` | 201 + Location, 400 |
| 18 | `PUT /api/publicaciones/{id}` | 204, 400, 404 |
| 19 | `DELETE /api/publicaciones/{id}` | 204, 400, 404 |
| 20 | `PUT /api/publicaciones/{id}/comprar` | 200, 400, 404 |
| 21 | `GET /api/transferencias/{id}` | 200, 404 |

Los errores 400 y 404 se devuelven en formato `ProblemDetails`.

## Pruebas rápidas desde Swagger

- **404:** `GET /api/boliches/99`
- **400 (referencia inexistente):** `POST /api/entradas` con `{"eventoId":1,"propietarioId":99}`
- **400 (regla del dominio):** `POST /api/publicaciones` con `{"entradaId":1,"vendedorId":1,"precioReventa":200}` (supera 120 % de Bs 80)
- **201:** `POST /api/usuarios` con un usuario mayor de 18 años
- **Persistencia:** cree un usuario, detenga la aplicación (`Ctrl+C`), vuelva a ejecutar `dotnet run` y consulte `GET /api/usuarios/{id}`.

## Estructura

```
ReventaBoliche.Api/
  Controllers/   controladores HTTP
  DTOs/          DTO de entrada y de salida (las entidades no se exponen)
  Models/        entidades del dominio y enums
  Data/          AppDbContext, configuración EF Core y datos de prueba
  Migrations/    migraciones de EF Core
  Services/      utilidades (generación de códigos)
```

## Modelo de datos

Boliche 1:N Evento · Evento 1:N Entrada · Usuario 1:N Entrada · Entrada 1:N Publicación ·
Usuario 1:N Publicación · Publicación 1:0..1 Transferencia · Usuario 1:N Transferencia.
Todas las claves foráneas usan borrado restringido.
