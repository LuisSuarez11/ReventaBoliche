using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;

namespace ReventaBoliche.Api.Controllers;

[Route("api/transferencias")]
public class TransferenciasController : ApiControllerBase
{
    private readonly AppDbContext _db;

    public TransferenciasController(AppDbContext db) => _db = db;

    /// <summary>RF-21. Consulta una transferencia por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TransferenciaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransferenciaDto>> Obtener(int id)
    {
        var t = await _db.Transferencias.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new TransferenciaDto(x.Id, x.PublicacionId, x.Publicacion!.EntradaId, x.CompradorId,
                x.Comprador!.Nombre, x.PrecioFinal, x.Fecha, x.CodigoNuevo))
            .FirstOrDefaultAsync();
        return t is null ? NoEncontrado($"No existe la transferencia {id}.") : Ok(t);
    }
}
