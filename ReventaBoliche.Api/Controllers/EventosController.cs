using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Controllers;

[Route("api/eventos")]
public class EventosController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public EventosController(AppDbContext db) => _db = db;

    private IQueryable<EventoDto> ProyectarEventos(IQueryable<Evento> q) =>
        q.Select(e => new EventoDto(
            e.Id, e.BolicheId, e.Boliche!.Nombre, e.Nombre, e.Fecha, e.PrecioOriginal, e.Estado.ToString(),
            e.Entradas.SelectMany(en => en.Publicaciones).Count(p => p.Estado == EstadoPublicacion.Activa),
            e.Entradas.SelectMany(en => en.Publicaciones)
                .Where(p => p.Estado == EstadoPublicacion.Activa)
                .Min(p => (decimal?)p.PrecioReventa)));

    /// <summary>RF-03. Lista eventos con cantidad de publicaciones activas y precio mínimo de reventa.</summary>
    [HttpGet]
    [ProducesResponseType<List<EventoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EventoDto>>> Listar() =>
        Ok(await ProyectarEventos(_db.Eventos.AsNoTracking().OrderBy(e => e.Fecha)).ToListAsync());

    /// <summary>RF-04. Consulta un evento por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EventoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventoDto>> Obtener(int id)
    {
        var e = await ProyectarEventos(_db.Eventos.AsNoTracking().Where(x => x.Id == id)).FirstOrDefaultAsync();
        return e is null ? NoEncontrado($"No existe el evento {id}.") : Ok(e);
    }

    /// <summary>RF-05. Lista las entradas de un evento, con filtro opcional por estado.</summary>
    [HttpGet("{id:int}/entradas")]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EntradaDto>>> ListarEntradas(int id, [FromQuery] EstadoEntrada? estado)
    {
        if (!await _db.Eventos.AnyAsync(e => e.Id == id)) return NoEncontrado($"No existe el evento {id}.");

        var q = _db.Entradas.AsNoTracking().Where(e => e.EventoId == id);
        if (estado is not null) q = q.Where(e => e.Estado == estado);

        return Ok(await q.OrderBy(e => e.Id).Select(EntradasController.AEntradaDto).ToListAsync());
    }

    /// <summary>RF-06. Lista las publicaciones de reventa de un evento (recurso relacionado).</summary>
    [HttpGet("{id:int}/publicaciones")]
    [ProducesResponseType<List<PublicacionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<PublicacionDto>>> ListarPublicaciones(int id)
    {
        if (!await _db.Eventos.AnyAsync(e => e.Id == id)) return NoEncontrado($"No existe el evento {id}.");

        var lista = await _db.Publicaciones.AsNoTracking()
            .Where(p => p.Entrada!.EventoId == id)
            .OrderBy(p => p.PrecioReventa)
            .Select(PublicacionesController.APublicacionDto)
            .ToListAsync();
        return Ok(lista);
    }
}
