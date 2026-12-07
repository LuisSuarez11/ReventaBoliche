using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/eventos")]
public class EventosController : ApiControllerBase
{
    private readonly IEventoService _eventos;
    public EventosController(IEventoService eventos) => _eventos = eventos;

    /// <summary>Lista eventos con cantidad de publicaciones activas y precio mínimo de reventa.</summary>
    [HttpGet]
    [ProducesResponseType<List<EventoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EventoDto>>> Listar() => Ok(await _eventos.ListarAsync());

    /// <summary>Consulta un evento por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EventoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventoDto>> Obtener(int id) => Responder(await _eventos.ObtenerAsync(id), Ok);

    /// <summary>Crea un evento (solo administrador).</summary>
    [HttpPost]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<EventoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EventoDto>> Crear(EventoWriteDto dto) =>
        Responder(await _eventos.CrearAsync(dto), e => CreatedAtAction(nameof(Obtener), new { id = e.Id }, e));

    /// <summary>Edita un evento (solo administrador).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(int id, EventoWriteDto dto) => SinContenido(await _eventos.EditarAsync(id, dto));

    /// <summary>Elimina un evento sin entradas (solo administrador).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id) => SinContenido(await _eventos.EliminarAsync(id));

    /// <summary>Lista las entradas de un evento (solo administrador; incluye códigos).</summary>
    [HttpGet("{id:int}/entradas")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EntradaDto>>> ListarEntradas(int id, [FromQuery] EstadoEntrada? estado) =>
        Responder(await _eventos.ListarEntradasAsync(id, estado), Ok);

    /// <summary>Lista las publicaciones de reventa de un evento (recurso relacionado).</summary>
    [HttpGet("{id:int}/publicaciones")]
    [ProducesResponseType<List<PublicacionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<PublicacionDto>>> ListarPublicaciones(int id) =>
        Responder(await _eventos.ListarPublicacionesAsync(id), Ok);
}
