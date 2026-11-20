using Microsoft.AspNetCore.Mvc;

namespace ReventaBoliche.Api.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>400 en formato ProblemDetails.</summary>
    protected ObjectResult Rechazar(string detalle) =>
        Problem(detail: detalle, statusCode: StatusCodes.Status400BadRequest, title: "Solicitud inválida");

    /// <summary>404 en formato ProblemDetails.</summary>
    protected ObjectResult NoEncontrado(string detalle) =>
        Problem(detail: detalle, statusCode: StatusCodes.Status404NotFound, title: "Recurso no encontrado");
}
