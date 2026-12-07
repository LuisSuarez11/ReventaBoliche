using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Services;

public interface IBolicheService
{
    Task<List<BolicheDto>> ListarAsync();
    Task<Resultado<BolicheDto>> ObtenerAsync(int id);
    Task<Resultado<BolicheDto>> CrearAsync(BolicheWriteDto dto);
    Task<Resultado<bool>> EditarAsync(int id, BolicheWriteDto dto);
    Task<Resultado<bool>> EliminarAsync(int id);
}

public class BolicheService : IBolicheService
{
    private readonly AppDbContext _db;
    public BolicheService(AppDbContext db) => _db = db;

    public Task<List<BolicheDto>> ListarAsync() =>
        _db.Boliches.AsNoTracking().OrderBy(b => b.Id).Select(Proyecciones.Boliche).ToListAsync();

    public async Task<Resultado<BolicheDto>> ObtenerAsync(int id)
    {
        var b = await _db.Boliches.AsNoTracking().Where(x => x.Id == id).Select(Proyecciones.Boliche).FirstOrDefaultAsync();
        return b is null ? Resultado<BolicheDto>.NoEncontrado($"No existe el boliche {id}.") : Resultado<BolicheDto>.Ok(b);
    }

    public async Task<Resultado<BolicheDto>> CrearAsync(BolicheWriteDto dto)
    {
        var b = new Boliche { Nombre = dto.Nombre.Trim(), Direccion = dto.Direccion.Trim(), Capacidad = dto.Capacidad!.Value };
        _db.Boliches.Add(b);
        await _db.SaveChangesAsync();
        return Resultado<BolicheDto>.Ok(new BolicheDto(b.Id, b.Nombre, b.Direccion, b.Capacidad));
    }

    public async Task<Resultado<bool>> EditarAsync(int id, BolicheWriteDto dto)
    {
        var b = await _db.Boliches.FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return Resultado<bool>.NoEncontrado($"No existe el boliche {id}.");
        b.Nombre = dto.Nombre.Trim();
        b.Direccion = dto.Direccion.Trim();
        b.Capacidad = dto.Capacidad!.Value;
        await _db.SaveChangesAsync();
        return Resultado<bool>.Ok(true);
    }

    public async Task<Resultado<bool>> EliminarAsync(int id)
    {
        var b = await _db.Boliches.FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return Resultado<bool>.NoEncontrado($"No existe el boliche {id}.");
        if (await _db.Eventos.AnyAsync(e => e.BolicheId == id))
            return Resultado<bool>.Invalido("No se puede eliminar un boliche que tiene eventos.");
        _db.Boliches.Remove(b);
        await _db.SaveChangesAsync();
        return Resultado<bool>.Ok(true);
    }
}
