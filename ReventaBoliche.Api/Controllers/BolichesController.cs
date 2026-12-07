using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/boliches")]
public class BolichesController : ApiControllerBase
{
    private readonly IBolicheService _boliches;
    public BolichesController(IBolicheService boliches) => _boliches = boliches;

    /// <summary>Lista todos los boliches.</summary>
    [HttpGet]
    [ProducesResponseType<List<BolicheDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BolicheDto>>> Listar() => Ok(await _boliches.ListarAsync());

    /// <summary>Consulta un boliche por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<BolicheDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BolicheDto>> Obtener(int id) => Responder(await _boliches.ObtenerAsync(id), Ok);

    /// <summary>Crea un boliche (solo administrador).</summary>
    [HttpPost]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<BolicheDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BolicheDto>> Crear(BolicheWriteDto dto) =>
        Responder(await _boliches.CrearAsync(dto), b => CreatedAtAction(nameof(Obtener), new { id = b.Id }, b));

    /// <summary>Edita un boliche (solo administrador).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(int id, BolicheWriteDto dto) => SinContenido(await _boliches.EditarAsync(id, dto));

    /// <summary>Elimina un boliche sin eventos (solo administrador).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id) => SinContenido(await _boliches.EliminarAsync(id));
}
