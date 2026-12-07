using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;

namespace ReventaBoliche.Api.Services;

public interface ITransferenciaService
{
    Task<List<TransferenciaDto>> ListarAsync(UsuarioActual actual);
    Task<Resultado<TransferenciaDto>> ObtenerAsync(int id, UsuarioActual actual);
}

public class TransferenciaService : ITransferenciaService
{
    private readonly AppDbContext _db;
    public TransferenciaService(AppDbContext db) => _db = db;

    public Task<List<TransferenciaDto>> ListarAsync(UsuarioActual actual)
    {
        var q = _db.Transferencias.AsNoTracking().AsQueryable();
        if (!actual.EsAdmin) q = q.Where(t => t.CompradorId == actual.Id || t.Publicacion!.VendedorId == actual.Id);
        return q.OrderByDescending(t => t.Fecha).Select(Proyecciones.Transferencia(actual.Id, actual.EsAdmin)).ToListAsync();
    }

    public async Task<Resultado<TransferenciaDto>> ObtenerAsync(int id, UsuarioActual actual)
    {
        var t = await _db.Transferencias.AsNoTracking().Where(x => x.Id == id)
            .Select(Proyecciones.Transferencia(actual.Id, actual.EsAdmin)).FirstOrDefaultAsync();
        if (t is null) return Resultado<TransferenciaDto>.NoEncontrado($"No existe la transferencia {id}.");
        if (!actual.EsAdmin && t.CompradorId != actual.Id && t.VendedorId != actual.Id)
            return Resultado<TransferenciaDto>.Prohibido("No tienes permiso para realizar esta acción.");
        return Resultado<TransferenciaDto>.Ok(t);
    }
}
