using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Services;

public interface IEventoService
{
    Task<List<EventoDto>> ListarAsync();
    Task<Resultado<EventoDto>> ObtenerAsync(int id);
    Task<Resultado<EventoDto>> CrearAsync(EventoWriteDto dto);
    Task<Resultado<bool>> EditarAsync(int id, EventoWriteDto dto);
    Task<Resultado<bool>> EliminarAsync(int id);
    Task<Resultado<List<EntradaDto>>> ListarEntradasAsync(int id, EstadoEntrada? estado);
    Task<Resultado<List<PublicacionDto>>> ListarPublicacionesAsync(int id);
}

public class EventoService : IEventoService
{
    private readonly AppDbContext _db;
    public EventoService(AppDbContext db) => _db = db;

    public Task<List<EventoDto>> ListarAsync() =>
        _db.Eventos.AsNoTracking().OrderBy(e => e.Fecha).Select(Proyecciones.Evento).ToListAsync();

    public async Task<Resultado<EventoDto>> ObtenerAsync(int id)
    {
        var e = await _db.Eventos.AsNoTracking().Where(x => x.Id == id).Select(Proyecciones.Evento).FirstOrDefaultAsync();
        return e is null ? Resultado<EventoDto>.NoEncontrado($"No existe el evento {id}.") : Resultado<EventoDto>.Ok(e);
    }

    public async Task<Resultado<EventoDto>> CrearAsync(EventoWriteDto dto)
    {
        if (!await _db.Boliches.AnyAsync(b => b.Id == dto.BolicheId))
            return Resultado<EventoDto>.Invalido($"El boliche {dto.BolicheId} no existe.");

        var e = new Evento
        {
            BolicheId = dto.BolicheId!.Value,
            Nombre = dto.Nombre.Trim(),
            Fecha = DateTime.SpecifyKind(dto.Fecha!.Value, DateTimeKind.Utc),
            PrecioOriginal = dto.PrecioOriginal!.Value,
            Estado = EstadoEvento.Programado
        };
        _db.Eventos.Add(e);
        await _db.SaveChangesAsync();
        var salida = await _db.Eventos.AsNoTracking().Where(x => x.Id == e.Id).Select(Proyecciones.Evento).FirstAsync();
        return Resultado<EventoDto>.Ok(salida);
    }

    public async Task<Resultado<bool>> EditarAsync(int id, EventoWriteDto dto)
    {
        var e = await _db.Eventos.FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return Resultado<bool>.NoEncontrado($"No existe el evento {id}.");
        if (!await _db.Boliches.AnyAsync(b => b.Id == dto.BolicheId))
            return Resultado<bool>.Invalido($"El boliche {dto.BolicheId} no existe.");

        e.BolicheId = dto.BolicheId!.Value;
        e.Nombre = dto.Nombre.Trim();
        e.Fecha = DateTime.SpecifyKind(dto.Fecha!.Value, DateTimeKind.Utc);
        e.PrecioOriginal = dto.PrecioOriginal!.Value;
        await _db.SaveChangesAsync();
        return Resultado<bool>.Ok(true);
    }

    public async Task<Resultado<bool>> EliminarAsync(int id)
    {
        var e = await _db.Eventos.FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return Resultado<bool>.NoEncontrado($"No existe el evento {id}.");
        if (await _db.Entradas.AnyAsync(en => en.EventoId == id))
            return Resultado<bool>.Invalido("No se puede eliminar un evento que tiene entradas emitidas.");
        _db.Eventos.Remove(e);
        await _db.SaveChangesAsync();
        return Resultado<bool>.Ok(true);
    }

    public async Task<Resultado<List<EntradaDto>>> ListarEntradasAsync(int id, EstadoEntrada? estado)
    {
        if (!await _db.Eventos.AnyAsync(e => e.Id == id))
            return Resultado<List<EntradaDto>>.NoEncontrado($"No existe el evento {id}.");

        var q = _db.Entradas.AsNoTracking().Where(e => e.EventoId == id);
        if (estado is not null) q = q.Where(e => e.Estado == estado);
        return Resultado<List<EntradaDto>>.Ok(await q.OrderBy(e => e.Id).Select(Proyecciones.Entrada).ToListAsync());
    }

    public async Task<Resultado<List<PublicacionDto>>> ListarPublicacionesAsync(int id)
    {
        if (!await _db.Eventos.AnyAsync(e => e.Id == id))
            return Resultado<List<PublicacionDto>>.NoEncontrado($"No existe el evento {id}.");

        var lista = await _db.Publicaciones.AsNoTracking()
            .Where(p => p.Entrada!.EventoId == id)
            .OrderBy(p => p.PrecioReventa)
            .Select(Proyecciones.Publicacion)
            .ToListAsync();
        return Resultado<List<PublicacionDto>>.Ok(lista);
    }
}
