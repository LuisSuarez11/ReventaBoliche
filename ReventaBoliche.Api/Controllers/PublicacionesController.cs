using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Controllers;

[Route("api/publicaciones")]
public class PublicacionesController : ApiControllerBase
{
    private const decimal FactorMaximo = 1.2m;          // RN-01
    private static readonly TimeSpan AnticipacionMinima = TimeSpan.FromHours(2); // RN-03

    private readonly AppDbContext _db;

    public PublicacionesController(AppDbContext db) => _db = db;

    public static readonly Expression<Func<Publicacion, PublicacionDto>> APublicacionDto = p => new PublicacionDto(
        p.Id, p.EntradaId, p.Entrada!.EventoId, p.Entrada.Evento!.Nombre, p.VendedorId, p.Vendedor!.Nombre,
        p.Entrada.Evento.PrecioOriginal, p.PrecioReventa, p.Estado.ToString(), p.FechaAlta);

    /// <summary>Valida RN-01, RN-02 y RN-03 para un precio de reventa. Devuelve el motivo o null.</summary>
    private static string? ValidarPrecioYEvento(Evento evento, decimal precio)
    {
        var ahora = DateTime.UtcNow;
        if (evento.EstaFinalizado(ahora)) return "El evento ya finalizó.";
        if (evento.Fecha - ahora < AnticipacionMinima)
            return "No se puede publicar una entrada a menos de 2 horas del inicio del evento.";
        var maximo = evento.PrecioOriginal * FactorMaximo;
        if (precio > maximo)
            return $"El precio de reventa no puede superar {maximo:0.00} (120% del precio original {evento.PrecioOriginal:0.00}).";
        return null;
    }

    /// <summary>RF-15. Lista publicaciones con filtros opcionales por evento, estado y precio máximo.</summary>
    [HttpGet]
    [ProducesResponseType<List<PublicacionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PublicacionDto>>> Listar(
        [FromQuery] int? eventoId, [FromQuery] EstadoPublicacion? estado, [FromQuery] decimal? precioMax)
    {
        var q = _db.Publicaciones.AsNoTracking().AsQueryable();
        if (eventoId is not null) q = q.Where(p => p.Entrada!.EventoId == eventoId);
        if (estado is not null) q = q.Where(p => p.Estado == estado);
        if (precioMax is not null) q = q.Where(p => p.PrecioReventa <= precioMax);
        return Ok(await q.OrderBy(p => p.Id).Select(APublicacionDto).ToListAsync());
    }

    /// <summary>RF-16. Consulta una publicación por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PublicacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicacionDto>> Obtener(int id)
    {
        var p = await _db.Publicaciones.AsNoTracking().Where(x => x.Id == id).Select(APublicacionDto).FirstOrDefaultAsync();
        return p is null ? NoEncontrado($"No existe la publicación {id}.") : Ok(p);
    }

    /// <summary>RF-17. Publica una entrada en reventa con un precio.</summary>
    [HttpPost]
    [ProducesResponseType<PublicacionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PublicacionDto>> Publicar(PublicacionCreateDto dto)
    {
        var entrada = await _db.Entradas.Include(e => e.Evento).FirstOrDefaultAsync(e => e.Id == dto.EntradaId);
        if (entrada is null) return Rechazar($"La entrada {dto.EntradaId} no existe.");
        if (entrada.PropietarioId != UsuarioId)
            return Rechazar("Solo el propietario actual de la entrada puede publicarla.");
        if (entrada.Estado != EstadoEntrada.Valida)
            return Rechazar($"Solo se puede publicar una entrada en estado Valida (actual: {entrada.Estado}).");

        var motivo = ValidarPrecioYEvento(entrada.Evento!, dto.PrecioReventa!.Value);
        if (motivo is not null) return Rechazar(motivo);

        var publicacion = new Publicacion
        {
            EntradaId = entrada.Id,
            VendedorId = UsuarioId,
            PrecioReventa = dto.PrecioReventa.Value,
            Estado = EstadoPublicacion.Activa,
            FechaAlta = DateTime.UtcNow
        };
        entrada.Estado = EstadoEntrada.EnVenta;
        _db.Publicaciones.Add(publicacion);
        await _db.SaveChangesAsync();

        var salida = await _db.Publicaciones.AsNoTracking().Where(p => p.Id == publicacion.Id).Select(APublicacionDto).FirstAsync();
        return CreatedAtAction(nameof(Obtener), new { id = publicacion.Id }, salida);
    }

    /// <summary>RF-18. Modifica el precio de una publicación activa.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ModificarPrecio(int id, PublicacionUpdateDto dto)
    {
        var p = await _db.Publicaciones.Include(x => x.Entrada!).ThenInclude(e => e.Evento).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NoEncontrado($"No existe la publicación {id}.");
        if (!EsAdmin && p.VendedorId != UsuarioId) return Prohibido("Solo el vendedor puede modificar su publicación.");
        if (p.Estado != EstadoPublicacion.Activa) return Rechazar("Solo se puede modificar una publicación Activa.");

        var motivo = ValidarPrecioYEvento(p.Entrada!.Evento!, dto.PrecioReventa!.Value);
        if (motivo is not null) return Rechazar(motivo);

        p.PrecioReventa = dto.PrecioReventa.Value;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Rechazar("La publicación cambió mientras se modificaba. Intente de nuevo."); }
        return NoContent();
    }

    /// <summary>RF-19. Cancela una publicación activa; la entrada vuelve a Valida.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancelar(int id)
    {
        var p = await _db.Publicaciones.Include(x => x.Entrada).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NoEncontrado($"No existe la publicación {id}.");
        if (!EsAdmin && p.VendedorId != UsuarioId) return Prohibido("Solo el vendedor puede cancelar su publicación.");
        if (p.Estado != EstadoPublicacion.Activa) return Rechazar("Solo se puede cancelar una publicación Activa.");

        p.Estado = EstadoPublicacion.Cancelada;
        p.Entrada!.Estado = EstadoEntrada.Valida;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Rechazar("La publicación cambió mientras se cancelaba. Intente de nuevo."); }
        return NoContent();
    }

    /// <summary>
    /// Compra una publicación (el comprador es el usuario autenticado): transfiere la entrada, regenera el código y registra la transferencia.
    /// </summary>
    [HttpPut("{id:int}/comprar")]
    [ProducesResponseType<TransferenciaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransferenciaDto>> Comprar(int id)
    {
        var p = await _db.Publicaciones.Include(x => x.Entrada!).ThenInclude(e => e.Evento).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NoEncontrado($"No existe la publicación {id}.");

        var comprador = await _db.Usuarios.FirstAsync(u => u.Id == UsuarioId);
        if (p.Estado != EstadoPublicacion.Activa) return Rechazar("Solo se puede comprar una publicación Activa.");
        if (p.Entrada!.Evento!.EstaFinalizado(DateTime.UtcNow)) return Rechazar("El evento ya finalizó.");
        if (comprador.Id == p.Entrada.PropietarioId) return Rechazar("El comprador no puede ser el vendedor.");

        var codigoNuevo = CodigoEntrada.Nuevo();
        p.Estado = EstadoPublicacion.Vendida;
        p.Entrada.PropietarioId = comprador.Id;
        p.Entrada.Estado = EstadoEntrada.Valida;
        p.Entrada.Codigo = codigoNuevo;

        var transferencia = new Transferencia
        {
            PublicacionId = p.Id,
            CompradorId = comprador.Id,
            PrecioFinal = p.PrecioReventa,
            Fecha = DateTime.UtcNow,
            CodigoNuevo = codigoNuevo
        };
        _db.Transferencias.Add(transferencia);

        try { await _db.SaveChangesAsync(); } // una sola transacción implícita + RowVersion (RN-20)
        catch (DbUpdateConcurrencyException) { return Rechazar("La publicación fue comprada por otra persona. Intente con otra."); }

        var vendedor = await _db.Usuarios.AsNoTracking().FirstAsync(u => u.Id == p.VendedorId);
        return Ok(new TransferenciaDto(transferencia.Id, p.Id, p.EntradaId, p.Entrada.Evento!.Nombre, vendedor.Id,
            vendedor.Nombre, comprador.Id, comprador.Nombre, transferencia.PrecioFinal, transferencia.Fecha,
            transferencia.CodigoNuevo));
    }
}
