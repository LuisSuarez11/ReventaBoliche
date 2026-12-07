using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Services;

public interface IEntradaService
{
    Task<List<EntradaDto>> ListarAsync(UsuarioActual actual, int? eventoId, int? propietarioId, EstadoEntrada? estado);
    Task<Resultado<EntradaDto>> ObtenerAsync(int id, UsuarioActual actual);
    Task<Resultado<EntradaDto>> EmitirAsync(EntradaCreateDto dto, UsuarioActual actual);
    Task<Resultado<bool>> AnularAsync(int id, UsuarioActual actual);
    Task<Resultado<EntradaDto>> ValidarAsync(string codigo);
}

public class EntradaService : IEntradaService
{
    private readonly AppDbContext _db;
    public EntradaService(AppDbContext db) => _db = db;

    public Task<List<EntradaDto>> ListarAsync(UsuarioActual actual, int? eventoId, int? propietarioId, EstadoEntrada? estado)
    {
        // Un estudiante solo ve sus propias entradas (y sus códigos); el administrador ve todas.
        if (!actual.EsAdmin) propietarioId = actual.Id;

        var q = _db.Entradas.AsNoTracking().AsQueryable();
        if (eventoId is not null) q = q.Where(e => e.EventoId == eventoId);
        if (propietarioId is not null) q = q.Where(e => e.PropietarioId == propietarioId);
        if (estado is not null) q = q.Where(e => e.Estado == estado);
        return q.OrderBy(e => e.Id).Select(Proyecciones.Entrada).ToListAsync();
    }

    public async Task<Resultado<EntradaDto>> ObtenerAsync(int id, UsuarioActual actual)
    {
        var e = await _db.Entradas.AsNoTracking().Where(x => x.Id == id).Select(Proyecciones.Entrada).FirstOrDefaultAsync();
        if (e is null) return Resultado<EntradaDto>.NoEncontrado($"No existe la entrada {id}.");
        if (!actual.EsAdmin && e.PropietarioId != actual.Id)
            return Resultado<EntradaDto>.Prohibido("El código de una entrada solo lo ve su propietario.");
        return Resultado<EntradaDto>.Ok(e);
    }

    public async Task<Resultado<EntradaDto>> EmitirAsync(EntradaCreateDto dto, UsuarioActual actual)
    {
        // Estudiante: la entrada es siempre para sí mismo. Administrador: debe indicar el propietario.
        int propietarioId;
        if (actual.EsAdmin)
        {
            if (dto.PropietarioId is null)
                return Resultado<EntradaDto>.Invalido("El administrador debe indicar el propietario de la entrada.");
            propietarioId = dto.PropietarioId.Value;
        }
        else
        {
            if (dto.PropietarioId is not null && dto.PropietarioId != actual.Id)
                return Resultado<EntradaDto>.Prohibido("Solo puedes emitir entradas a tu nombre.");
            propietarioId = actual.Id;
        }

        var evento = await _db.Eventos.Include(e => e.Boliche).FirstOrDefaultAsync(e => e.Id == dto.EventoId);
        if (evento is null) return Resultado<EntradaDto>.Invalido($"El evento {dto.EventoId} no existe.");
        if (!await _db.Usuarios.AnyAsync(u => u.Id == propietarioId))
            return Resultado<EntradaDto>.Invalido($"El usuario {propietarioId} no existe.");
        if (evento.EstaFinalizado(DateTime.UtcNow)) return Resultado<EntradaDto>.Invalido("El evento ya finalizó.");

        var emitidas = await _db.Entradas.CountAsync(e => e.EventoId == evento.Id && e.Estado != EstadoEntrada.Anulada);
        if (emitidas >= evento.Boliche!.Capacidad)
            return Resultado<EntradaDto>.Invalido("Se alcanzó la capacidad del boliche para este evento.");

        var entrada = new Entrada
        {
            EventoId = evento.Id,
            PropietarioId = propietarioId,
            Codigo = CodigoEntrada.Nuevo(),
            Estado = EstadoEntrada.Valida
        };
        _db.Entradas.Add(entrada);
        await _db.SaveChangesAsync();

        var salida = await _db.Entradas.AsNoTracking().Where(e => e.Id == entrada.Id).Select(Proyecciones.Entrada).FirstAsync();
        return Resultado<EntradaDto>.Ok(salida);
    }

    public async Task<Resultado<bool>> AnularAsync(int id, UsuarioActual actual)
    {
        var entrada = await _db.Entradas.FirstOrDefaultAsync(e => e.Id == id);
        if (entrada is null) return Resultado<bool>.NoEncontrado($"No existe la entrada {id}.");
        if (!actual.EsAdmin && entrada.PropietarioId != actual.Id)
            return Resultado<bool>.Prohibido("Solo el propietario puede anular la entrada.");
        if (entrada.Estado == EstadoEntrada.Usada) return Resultado<bool>.Invalido("Una entrada usada no se puede anular.");
        if (entrada.Estado == EstadoEntrada.Anulada) return Resultado<bool>.Invalido("La entrada ya está anulada.");

        if (entrada.Estado == EstadoEntrada.EnVenta)
        {
            var activa = await _db.Publicaciones
                .FirstOrDefaultAsync(p => p.EntradaId == id && p.Estado == EstadoPublicacion.Activa);
            if (activa is not null) activa.Estado = EstadoPublicacion.Cancelada;
        }

        entrada.Estado = EstadoEntrada.Anulada;
        await _db.SaveChangesAsync();
        return Resultado<bool>.Ok(true);
    }

    public async Task<Resultado<EntradaDto>> ValidarAsync(string codigo)
    {
        var entrada = await _db.Entradas.Include(e => e.Evento).FirstOrDefaultAsync(e => e.Codigo == codigo);
        if (entrada is null) return Resultado<EntradaDto>.NoEncontrado("No existe una entrada con ese código.");
        if (entrada.Evento!.EstaFinalizado(DateTime.UtcNow)) return Resultado<EntradaDto>.Invalido("El evento ya finalizó.");
        if (entrada.Estado != EstadoEntrada.Valida)
            return Resultado<EntradaDto>.Invalido($"Solo se puede validar una entrada en estado Valida (actual: {entrada.Estado}).");

        entrada.Estado = EstadoEntrada.Usada;
        await _db.SaveChangesAsync();

        var salida = await _db.Entradas.AsNoTracking().Where(e => e.Id == entrada.Id).Select(Proyecciones.Entrada).FirstAsync();
        return Resultado<EntradaDto>.Ok(salida);
    }
}
