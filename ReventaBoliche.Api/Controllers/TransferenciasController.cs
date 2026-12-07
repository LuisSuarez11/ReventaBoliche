using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/transferencias")]
public class TransferenciasController : ApiControllerBase
{
    private readonly ITransferenciaService _transferencias;
    public TransferenciasController(ITransferenciaService transferencias) => _transferencias = transferencias;

    /// <summary>Lista las compras y ventas del usuario (el administrador ve todas).</summary>
    [HttpGet]
    [ProducesResponseType<List<TransferenciaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TransferenciaDto>>> Listar() => Ok(await _transferencias.ListarAsync(Actual));

    /// <summary>Consulta una transferencia por ID (comprador, vendedor o administrador).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TransferenciaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransferenciaDto>> Obtener(int id) => Responder(await _transferencias.ObtenerAsync(id, Actual), Ok);
}
