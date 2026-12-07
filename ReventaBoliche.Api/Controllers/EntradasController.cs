using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Controllers;

[Route("api/entradas")]
public class EntradasController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public EntradasController(AppDbContext db) => _db = db;

    public static readonly Expression<Func<Entrada, EntradaDto>> AEntradaDto = e => new EntradaDto(
        e.Id, e.EventoId, e.Evento!.Nombre, e.PropietarioId, e.Propietario!.Nombre,
        e.Codigo, e.Estado.ToString());

    /// <summary>Lista entradas con filtros opcionales por evento, propietario y estado. El estudiante solo ve las suyas.</summary>
    [HttpGet]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EntradaDto>>> Listar(
        [FromQuery] int? eventoId, [FromQuery] int? propietarioId, [FromQuery] EstadoEntrada? estado)
    {
        // Un estudiante solo ve sus propias entradas (y sus códigos); el administrador ve todas.
        if (!EsAdmin) propietarioId = UsuarioId;

        var q = _db.Entradas.AsNoTracking().AsQueryable();
        if (eventoId is not null) q = q.Where(e => e.EventoId == eventoId);
        if (propietarioId is not null) q = q.Where(e => e.PropietarioId == propietarioId);
        if (estado is not null) q = q.Where(e => e.Estado == estado);
        return Ok(await q.OrderBy(e => e.Id).Select(AEntradaDto).ToListAsync());
    }

    /// <summary>RF-11. Consulta una entrada por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EntradaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntradaDto>> Obtener(int id)
    {
        var e = await _db.Entradas.AsNoTracking().Where(x => x.Id == id).Select(AEntradaDto).FirstOrDefaultAsync();
        if (e is null) return NoEncontrado($"No existe la entrada {id}.");
        if (!EsAdmin && e.PropietarioId != UsuarioId) return Prohibido("El código de una entrada solo lo ve su propietario.");
        return Ok(e);
    }

    /// <summary>Emite una entrada para un evento. El estudiante la emite a su nombre.</summary>
    [HttpPost]
    [ProducesResponseType<EntradaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EntradaDto>> Emitir(EntradaCreateDto dto)
    {
        // Estudiante: la entrada es siempre para sí mismo. Administrador: debe indicar el propietario.
        int propietarioId;
        if (EsAdmin)
        {
            if (dto.PropietarioId is null) return Rechazar("El administrador debe indicar el propietario de la entrada.");
            propietarioId = dto.PropietarioId.Value;
        }
        else
        {
            if (dto.PropietarioId is not null && dto.PropietarioId != UsuarioId)
                return Prohibido("Solo puedes emitir entradas a tu nombre.");
            propietarioId = UsuarioId;
        }

        var evento = await _db.Eventos.Include(e => e.Boliche).FirstOrDefaultAsync(e => e.Id == dto.EventoId);
        if (evento is null) return Rechazar($"El evento {dto.EventoId} no existe.");
        if (!await _db.Usuarios.AnyAsync(u => u.Id == propietarioId))
            return Rechazar($"El usuario {propietarioId} no existe.");
        if (evento.EstaFinalizado(DateTime.UtcNow)) return Rechazar("El evento ya finalizó.");

        var emitidas = await _db.Entradas.CountAsync(e => e.EventoId == evento.Id && e.Estado != EstadoEntrada.Anulada);
        if (emitidas >= evento.Boliche!.Capacidad)
            return Rechazar("Se alcanzó la capacidad del boliche para este evento.");

        var entrada = new Entrada
        {
            EventoId = evento.Id,
            PropietarioId = propietarioId,
            Codigo = CodigoEntrada.Nuevo(),
            Estado = EstadoEntrada.Valida
        };
        _db.Entradas.Add(entrada);
        await _db.SaveChangesAsync();

        var salida = await _db.Entradas.AsNoTracking().Where(e => e.Id == entrada.Id).Select(AEntradaDto).FirstAsync();
        return CreatedAtAction(nameof(Obtener), new { id = entrada.Id }, salida);
    }

    /// <summary>RF-13. Anula una entrada (si estaba en venta, cancela su publicación activa).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Anular(int id)
    {
        var entrada = await _db.Entradas.FirstOrDefaultAsync(e => e.Id == id);
        if (entrada is null) return NoEncontrado($"No existe la entrada {id}.");
        if (!EsAdmin && entrada.PropietarioId != UsuarioId) return Prohibido("Solo el propietario puede anular la entrada.");
        if (entrada.Estado == EstadoEntrada.Usada) return Rechazar("Una entrada usada no se puede anular.");
        if (entrada.Estado == EstadoEntrada.Anulada) return Rechazar("La entrada ya está anulada.");

        if (entrada.Estado == EstadoEntrada.EnVenta)
        {
            var activa = await _db.Publicaciones
                .FirstOrDefaultAsync(p => p.EntradaId == id && p.Estado == EstadoPublicacion.Activa);
            if (activa is not null) activa.Estado = EstadoPublicacion.Cancelada;
        }

        entrada.Estado = EstadoEntrada.Anulada;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Valida una entrada en puerta por su código; pasa a Usada (solo administrador / personal de puerta).</summary>
    [HttpPut("validar/{codigo}")]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<EntradaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntradaDto>> Validar(string codigo)
    {
        var entrada = await _db.Entradas.Include(e => e.Evento).FirstOrDefaultAsync(e => e.Codigo == codigo);
        if (entrada is null) return NoEncontrado("No existe una entrada con ese código.");
        if (entrada.Evento!.EstaFinalizado(DateTime.UtcNow)) return Rechazar("El evento ya finalizó.");
        if (entrada.Estado != EstadoEntrada.Valida)
            return Rechazar($"Solo se puede validar una entrada en estado Valida (actual: {entrada.Estado}).");

        entrada.Estado = EstadoEntrada.Usada;
        await _db.SaveChangesAsync();

        var salida = await _db.Entradas.AsNoTracking().Where(e => e.Id == entrada.Id).Select(AEntradaDto).FirstAsync();
        return Ok(salida);
    }
}
