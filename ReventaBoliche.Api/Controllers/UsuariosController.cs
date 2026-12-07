using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/usuarios")]
public class UsuariosController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public UsuariosController(AppDbContext db) => _db = db;

    private static UsuarioDto ADto(Usuario u) => new(u.Id, u.Nombre, u.Email, u.Dni, u.FechaNac, u.Rol.ToString());

    /// <summary>Registra un usuario estudiante (mayor de 18 años, email y DNI únicos). Público.</summary>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> Registrar(UsuarioCreateDto dto)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var fechaNac = dto.FechaNac!.Value;
        if (fechaNac > hoy.AddYears(-18)) return Rechazar("El usuario debe ser mayor de 18 años.");

        var email = dto.Email.Trim().ToLowerInvariant();
        var dni = dto.Dni.Trim();
        if (await _db.Usuarios.AnyAsync(u => u.Email == email)) return Rechazar("Ya existe un usuario con ese email.");
        if (await _db.Usuarios.AnyAsync(u => u.Dni == dni)) return Rechazar("Ya existe un usuario con ese DNI.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(), Email = email, Dni = dni, FechaNac = fechaNac,
            PasswordHash = PasswordHasher.Hash(dto.Password), Rol = Rol.Estudiante
        };
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Obtener), new { id = usuario.Id }, ADto(usuario));
    }

    /// <summary>Lista todos los usuarios (solo administrador).</summary>
    [HttpGet]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<List<UsuarioDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UsuarioDto>>> Listar() =>
        Ok(await _db.Usuarios.AsNoTracking().OrderBy(u => u.Id)
            .Select(u => new UsuarioDto(u.Id, u.Nombre, u.Email, u.Dni, u.FechaNac, u.Rol.ToString())).ToListAsync());

    /// <summary>Consulta un usuario por ID (el propio usuario o un administrador).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> Obtener(int id)
    {
        if (id != UsuarioId && !EsAdmin) return Prohibido();
        var u = await _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return u is null ? NoEncontrado($"No existe el usuario {id}.") : Ok(ADto(u));
    }

    /// <summary>Lista las entradas de un usuario (el propio usuario o un administrador).</summary>
    [HttpGet("{id:int}/entradas")]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EntradaDto>>> ListarEntradas(int id)
    {
        if (id != UsuarioId && !EsAdmin) return Prohibido();
        if (!await _db.Usuarios.AnyAsync(u => u.Id == id)) return NoEncontrado($"No existe el usuario {id}.");

        var lista = await _db.Entradas.AsNoTracking()
            .Where(e => e.PropietarioId == id)
            .OrderBy(e => e.Id)
            .Select(EntradasController.AEntradaDto)
            .ToListAsync();
        return Ok(lista);
    }
}
