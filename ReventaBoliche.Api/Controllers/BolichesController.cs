using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Controllers;

[Route("api/boliches")]
public class BolichesController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public BolichesController(AppDbContext db) => _db = db;

    private static BolicheDto ADto(Boliche b) => new(b.Id, b.Nombre, b.Direccion, b.Capacidad);

    /// <summary>Lista todos los boliches.</summary>
    [HttpGet]
    [ProducesResponseType<List<BolicheDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BolicheDto>>> Listar()
    {
        var lista = await _db.Boliches.AsNoTracking()
            .OrderBy(b => b.Id)
            .Select(b => new BolicheDto(b.Id, b.Nombre, b.Direccion, b.Capacidad))
            .ToListAsync();
        return Ok(lista);
    }

    /// <summary>Consulta un boliche por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<BolicheDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BolicheDto>> Obtener(int id)
    {
        var b = await _db.Boliches.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NoEncontrado($"No existe el boliche {id}.");
        return Ok(ADto(b));
    }

    /// <summary>Crea un boliche (solo administrador).</summary>
    [HttpPost]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<BolicheDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BolicheDto>> Crear(BolicheWriteDto dto)
    {
        var b = new Boliche { Nombre = dto.Nombre.Trim(), Direccion = dto.Direccion.Trim(), Capacidad = dto.Capacidad!.Value };
        _db.Boliches.Add(b);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = b.Id }, ADto(b));
    }

    /// <summary>Edita un boliche (solo administrador).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(int id, BolicheWriteDto dto)
    {
        var b = await _db.Boliches.FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NoEncontrado($"No existe el boliche {id}.");
        b.Nombre = dto.Nombre.Trim();
        b.Direccion = dto.Direccion.Trim();
        b.Capacidad = dto.Capacidad!.Value;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina un boliche sin eventos (solo administrador).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var b = await _db.Boliches.FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NoEncontrado($"No existe el boliche {id}.");
        if (await _db.Eventos.AnyAsync(e => e.BolicheId == id))
            return Rechazar("No se puede eliminar un boliche que tiene eventos.");
        _db.Boliches.Remove(b);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
