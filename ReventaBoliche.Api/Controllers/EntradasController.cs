using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/entradas")]
public class EntradasController : ApiControllerBase
{
    private readonly IEntradaService _entradas;
    public EntradasController(IEntradaService entradas) => _entradas = entradas;

    /// <summary>Lista entradas con filtros opcionales por evento, propietario y estado. El estudiante solo ve las suyas.</summary>
    [HttpGet]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EntradaDto>>> Listar(
        [FromQuery] int? eventoId, [FromQuery] int? propietarioId, [FromQuery] EstadoEntrada? estado) =>
        Ok(await _entradas.ListarAsync(Actual, eventoId, propietarioId, estado));

    /// <summary>Consulta una entrada por ID (propietario o administrador).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EntradaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntradaDto>> Obtener(int id) => Responder(await _entradas.ObtenerAsync(id, Actual), Ok);

    /// <summary>Emite una entrada para un evento. El estudiante la emite a su nombre.</summary>
    [HttpPost]
    [ProducesResponseType<EntradaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EntradaDto>> Emitir(EntradaCreateDto dto) =>
        Responder(await _entradas.EmitirAsync(dto, Actual), e => CreatedAtAction(nameof(Obtener), new { id = e.Id }, e));

    /// <summary>Anula una entrada (si estaba en venta, cancela su publicación activa).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Anular(int id) => SinContenido(await _entradas.AnularAsync(id, Actual));

    /// <summary>Valida una entrada en puerta por su código; pasa a Usada (solo administrador / personal de puerta).</summary>
    [HttpPut("validar/{codigo}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<EntradaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntradaDto>> Validar(string codigo) => Responder(await _entradas.ValidarAsync(codigo), Ok);
}
