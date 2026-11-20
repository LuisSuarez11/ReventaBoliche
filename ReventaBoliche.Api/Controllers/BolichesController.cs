using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;

namespace ReventaBoliche.Api.Controllers;

[Route("api/boliches")]
public class BolichesController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public BolichesController(AppDbContext db) => _db = db;

    /// <summary>RF-01. Lista todos los boliches.</summary>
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

    /// <summary>RF-02. Consulta un boliche por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<BolicheDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BolicheDto>> Obtener(int id)
    {
        var b = await _db.Boliches.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NoEncontrado($"No existe el boliche {id}.");
        return Ok(new BolicheDto(b.Id, b.Nombre, b.Direccion, b.Capacidad));
    }
}
