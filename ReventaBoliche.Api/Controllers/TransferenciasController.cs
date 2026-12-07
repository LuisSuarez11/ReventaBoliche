using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Controllers;

[Route("api/transferencias")]
public class TransferenciasController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public TransferenciasController(AppDbContext db) => _db = db;

    private IQueryable<TransferenciaDto> Proyectar(IQueryable<Transferencia> q, int usuarioId, bool admin) =>
        q.Select(x => new TransferenciaDto(x.Id, x.PublicacionId, x.Publicacion!.EntradaId,
            x.Publicacion.Entrada!.Evento!.Nombre, x.Publicacion.VendedorId, x.Publicacion.Vendedor!.Nombre,
            x.CompradorId, x.Comprador!.Nombre, x.PrecioFinal, x.Fecha,
            admin || x.CompradorId == usuarioId ? x.CodigoNuevo : null));

    /// <summary>Lista las compras y ventas del usuario (el administrador ve todas).</summary>
    [HttpGet]
    [ProducesResponseType<List<TransferenciaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TransferenciaDto>>> Listar()
    {
        var uid = UsuarioId;
        var q = _db.Transferencias.AsNoTracking().AsQueryable();
        if (!EsAdmin) q = q.Where(t => t.CompradorId == uid || t.Publicacion!.VendedorId == uid);
        return Ok(await Proyectar(q.OrderByDescending(t => t.Fecha), uid, EsAdmin).ToListAsync());
    }

    /// <summary>Consulta una transferencia por ID (comprador, vendedor o administrador).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TransferenciaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransferenciaDto>> Obtener(int id)
    {
        var uid = UsuarioId;
        var t = await Proyectar(_db.Transferencias.AsNoTracking().Where(x => x.Id == id), uid, EsAdmin).FirstOrDefaultAsync();
        if (t is null) return NoEncontrado($"No existe la transferencia {id}.");
        if (!EsAdmin && t.CompradorId != uid && t.VendedorId != uid) return Prohibido();
        return Ok(t);
    }
}
