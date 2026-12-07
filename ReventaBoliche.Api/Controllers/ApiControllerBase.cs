using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

/// <summary>
/// Base de los controladores: toma el usuario del JWT y traduce el <see cref="Resultado{T}"/> de los
/// servicios a respuestas HTTP (ProblemDetails para 400, 401, 403 y 404). No contiene reglas de negocio.
/// </summary>
[ApiController]
[Authorize]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected const string SoloAdmin = "Administrador";

    /// <summary>Usuario autenticado (id y rol tomados del JWT).</summary>
    protected UsuarioActual Actual =>
        new(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), User.IsInRole(SoloAdmin));

    /// <summary>Convierte el resultado de un servicio en una respuesta HTTP.</summary>
    protected ActionResult Responder<T>(Resultado<T> r, Func<T, ActionResult> ok)
    {
        if (r.Exito) return ok(r.Valor!);
        return r.Error switch
        {
            TipoError.NoEncontrado => Problem(detail: r.Mensaje, statusCode: StatusCodes.Status404NotFound, title: "Recurso no encontrado"),
            TipoError.Prohibido => Problem(detail: r.Mensaje, statusCode: StatusCodes.Status403Forbidden, title: "Acceso denegado"),
            TipoError.NoAutorizado => Problem(detail: r.Mensaje, statusCode: StatusCodes.Status401Unauthorized, title: "Credenciales inválidas"),
            _ => Problem(detail: r.Mensaje, statusCode: StatusCodes.Status400BadRequest, title: "Solicitud inválida"),
        };
    }

    /// <summary>204 sin contenido cuando la operación no devuelve datos.</summary>
    protected ActionResult SinContenido(Resultado<bool> r) => Responder(r, _ => NoContent());
}
