using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ReventaBoliche.Api.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected const string SoloAdmin = "Administrador";

    /// <summary>Id del usuario autenticado, tomado del JWT.</summary>
    protected int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected bool EsAdmin => User.IsInRole(SoloAdmin);

    /// <summary>400 en formato ProblemDetails.</summary>
    protected ObjectResult Rechazar(string detalle) =>
        Problem(detail: detalle, statusCode: StatusCodes.Status400BadRequest, title: "Solicitud inválida");

    /// <summary>404 en formato ProblemDetails.</summary>
    protected ObjectResult NoEncontrado(string detalle) =>
        Problem(detail: detalle, statusCode: StatusCodes.Status404NotFound, title: "Recurso no encontrado");

    /// <summary>403 en formato ProblemDetails.</summary>
    protected ObjectResult Prohibido(string detalle = "No tienes permiso para realizar esta acción.") =>
        Problem(detail: detalle, statusCode: StatusCodes.Status403Forbidden, title: "Acceso denegado");
}
