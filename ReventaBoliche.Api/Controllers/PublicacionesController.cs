using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/publicaciones")]
public class PublicacionesController : ApiControllerBase
{
    private readonly IPublicacionService _publicaciones;
    public PublicacionesController(IPublicacionService publicaciones) => _publicaciones = publicaciones;

    /// <summary>Lista publicaciones con filtros opcionales por evento, estado y precio máximo.</summary>
    [HttpGet]
    [ProducesResponseType<List<PublicacionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PublicacionDto>>> Listar(
        [FromQuery] int? eventoId, [FromQuery] EstadoPublicacion? estado, [FromQuery] decimal? precioMax) =>
        Ok(await _publicaciones.ListarAsync(eventoId, estado, precioMax));

    /// <summary>Consulta una publicación por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PublicacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicacionDto>> Obtener(int id) => Responder(await _publicaciones.ObtenerAsync(id), Ok);

    /// <summary>Publica una entrada propia en reventa con un precio (máximo 120 % del original).</summary>
    [HttpPost]
    [ProducesResponseType<PublicacionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PublicacionDto>> Publicar(PublicacionCreateDto dto) =>
        Responder(await _publicaciones.PublicarAsync(dto, Actual), p => CreatedAtAction(nameof(Obtener), new { id = p.Id }, p));

    /// <summary>Modifica el precio de una publicación activa (vendedor o administrador).</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ModificarPrecio(int id, PublicacionUpdateDto dto) =>
        SinContenido(await _publicaciones.ModificarPrecioAsync(id, dto, Actual));

    /// <summary>Cancela una publicación activa; la entrada vuelve a Valida (vendedor o administrador).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancelar(int id) => SinContenido(await _publicaciones.CancelarAsync(id, Actual));

    /// <summary>Compra una publicación (el comprador es el usuario autenticado): transfiere la entrada y regenera el código.</summary>
    [HttpPut("{id:int}/comprar")]
    [ProducesResponseType<TransferenciaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransferenciaDto>> Comprar(int id) => Responder(await _publicaciones.ComprarAsync(id, Actual), Ok);
}
