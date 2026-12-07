using Microsoft.AspNetCore.Authorization;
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

    /// <summary>Lista eventos con cantidad de publicaciones activas y precio mínimo de reventa.</summary>
    [HttpGet]
    [ProducesResponseType<List<EventoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EventoDto>>> Listar() =>
        Ok(await ProyectarEventos(_db.Eventos.AsNoTracking().OrderBy(e => e.Fecha)).ToListAsync());

    /// <summary>Consulta un evento por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EventoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventoDto>> Obtener(int id)
    {
        var e = await ProyectarEventos(_db.Eventos.AsNoTracking().Where(x => x.Id == id)).FirstOrDefaultAsync();
        return e is null ? NoEncontrado($"No existe el evento {id}.") : Ok(e);
    }

    /// <summary>Crea un evento (solo administrador).</summary>
    [HttpPost]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<EventoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EventoDto>> Crear(EventoWriteDto dto)
    {
        if (!await _db.Boliches.AnyAsync(b => b.Id == dto.BolicheId))
            return Rechazar($"El boliche {dto.BolicheId} no existe.");

        var e = new Evento
        {
            BolicheId = dto.BolicheId!.Value,
            Nombre = dto.Nombre.Trim(),
            Fecha = DateTime.SpecifyKind(dto.Fecha!.Value, DateTimeKind.Utc),
            PrecioOriginal = dto.PrecioOriginal!.Value,
            Estado = EstadoEvento.Programado
        };
        _db.Eventos.Add(e);
        await _db.SaveChangesAsync();
        var salida = await ProyectarEventos(_db.Eventos.AsNoTracking().Where(x => x.Id == e.Id)).FirstAsync();
        return CreatedAtAction(nameof(Obtener), new { id = e.Id }, salida);
    }

    /// <summary>Edita un evento (solo administrador).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(int id, EventoWriteDto dto)
    {
        var e = await _db.Eventos.FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return NoEncontrado($"No existe el evento {id}.");
        if (!await _db.Boliches.AnyAsync(b => b.Id == dto.BolicheId))
            return Rechazar($"El boliche {dto.BolicheId} no existe.");

        e.BolicheId = dto.BolicheId!.Value;
        e.Nombre = dto.Nombre.Trim();
        e.Fecha = DateTime.SpecifyKind(dto.Fecha!.Value, DateTimeKind.Utc);
        e.PrecioOriginal = dto.PrecioOriginal!.Value;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina un evento sin entradas (solo administrador).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var e = await _db.Eventos.FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return NoEncontrado($"No existe el evento {id}.");
        if (await _db.Entradas.AnyAsync(en => en.EventoId == id))
            return Rechazar("No se puede eliminar un evento que tiene entradas emitidas.");
        _db.Eventos.Remove(e);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Lista las entradas de un evento (solo administrador; incluye códigos).</summary>
    [HttpGet("{id:int}/entradas")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EntradaDto>>> ListarEntradas(int id, [FromQuery] EstadoEntrada? estado)
    {
        if (!await _db.Eventos.AnyAsync(e => e.Id == id)) return NoEncontrado($"No existe el evento {id}.");

        var q = _db.Entradas.AsNoTracking().Where(e => e.EventoId == id);
        if (estado is not null) q = q.Where(e => e.Estado == estado);

        return Ok(await q.OrderBy(e => e.Id).Select(EntradasController.AEntradaDto).ToListAsync());
    }

    /// <summary>Lista las publicaciones de reventa de un evento (recurso relacionado).</summary>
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
