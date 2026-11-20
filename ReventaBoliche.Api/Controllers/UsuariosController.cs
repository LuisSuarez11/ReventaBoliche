using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Controllers;

[Route("api/usuarios")]
public class UsuariosController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public UsuariosController(AppDbContext db) => _db = db;

    private static UsuarioDto ADto(Usuario u) => new(u.Id, u.Nombre, u.Email, u.Dni, u.FechaNac);

    /// <summary>RF-07. Registra un usuario (mayor de 18 años, email y DNI únicos).</summary>
    [HttpPost]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> Registrar(UsuarioCreateDto dto)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var fechaNac = dto.FechaNac!.Value;
        var limite = hoy.AddYears(-18);
        if (fechaNac > limite) return Rechazar("El usuario debe ser mayor de 18 años.");

        var email = dto.Email.Trim().ToLowerInvariant();
        var dni = dto.Dni.Trim();
        if (await _db.Usuarios.AnyAsync(u => u.Email == email)) return Rechazar("Ya existe un usuario con ese email.");
        if (await _db.Usuarios.AnyAsync(u => u.Dni == dni)) return Rechazar("Ya existe un usuario con ese DNI.");

        var usuario = new Usuario { Nombre = dto.Nombre.Trim(), Email = email, Dni = dni, FechaNac = fechaNac };
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Obtener), new { id = usuario.Id }, ADto(usuario));
    }

    /// <summary>RF-08. Consulta un usuario por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> Obtener(int id)
    {
        var u = await _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return u is null ? NoEncontrado($"No existe el usuario {id}.") : Ok(ADto(u));
    }

    /// <summary>RF-09. Lista las entradas de un usuario (recurso relacionado).</summary>
    [HttpGet("{id:int}/entradas")]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EntradaDto>>> ListarEntradas(int id)
    {
        if (!await _db.Usuarios.AnyAsync(u => u.Id == id)) return NoEncontrado($"No existe el usuario {id}.");

        var lista = await _db.Entradas.AsNoTracking()
            .Where(e => e.PropietarioId == id)
            .OrderBy(e => e.Id)
            .Select(EntradasController.AEntradaDto)
            .ToListAsync();
        return Ok(lista);
    }
}
