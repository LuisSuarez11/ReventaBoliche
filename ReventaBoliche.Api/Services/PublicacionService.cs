using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Services;

public interface IPublicacionService
{
    Task<List<PublicacionDto>> ListarAsync(int? eventoId, EstadoPublicacion? estado, decimal? precioMax);
    Task<Resultado<PublicacionDto>> ObtenerAsync(int id);
    Task<Resultado<PublicacionDto>> PublicarAsync(PublicacionCreateDto dto, UsuarioActual actual);
    Task<Resultado<bool>> ModificarPrecioAsync(int id, PublicacionUpdateDto dto, UsuarioActual actual);
    Task<Resultado<bool>> CancelarAsync(int id, UsuarioActual actual);
    Task<Resultado<TransferenciaDto>> ComprarAsync(int id, UsuarioActual actual);
}

public class PublicacionService : IPublicacionService
{
    private const decimal FactorMaximo = 1.2m;                                     // precio máximo: 120 % del original
    private static readonly TimeSpan AnticipacionMinima = TimeSpan.FromHours(2);  // no publicar a menos de 2 horas

    private readonly AppDbContext _db;
    public PublicacionService(AppDbContext db) => _db = db;

    /// <summary>Reglas de evento y precio. Devuelve el motivo del rechazo o null si todo está bien.</summary>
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

    public Task<List<PublicacionDto>> ListarAsync(int? eventoId, EstadoPublicacion? estado, decimal? precioMax)
    {
        var q = _db.Publicaciones.AsNoTracking().AsQueryable();
        if (eventoId is not null) q = q.Where(p => p.Entrada!.EventoId == eventoId);
        if (estado is not null) q = q.Where(p => p.Estado == estado);
        if (precioMax is not null) q = q.Where(p => p.PrecioReventa <= precioMax);
        return q.OrderBy(p => p.Id).Select(Proyecciones.Publicacion).ToListAsync();
    }

    public async Task<Resultado<PublicacionDto>> ObtenerAsync(int id)
    {
        var p = await _db.Publicaciones.AsNoTracking().Where(x => x.Id == id).Select(Proyecciones.Publicacion).FirstOrDefaultAsync();
        return p is null ? Resultado<PublicacionDto>.NoEncontrado($"No existe la publicación {id}.") : Resultado<PublicacionDto>.Ok(p);
    }

    public async Task<Resultado<PublicacionDto>> PublicarAsync(PublicacionCreateDto dto, UsuarioActual actual)
    {
        var entrada = await _db.Entradas.Include(e => e.Evento).FirstOrDefaultAsync(e => e.Id == dto.EntradaId);
        if (entrada is null) return Resultado<PublicacionDto>.Invalido($"La entrada {dto.EntradaId} no existe.");
        if (entrada.PropietarioId != actual.Id)
            return Resultado<PublicacionDto>.Invalido("Solo el propietario actual de la entrada puede publicarla.");
        if (entrada.Estado != EstadoEntrada.Valida)
            return Resultado<PublicacionDto>.Invalido($"Solo se puede publicar una entrada en estado Valida (actual: {entrada.Estado}).");

        var motivo = ValidarPrecioYEvento(entrada.Evento!, dto.PrecioReventa!.Value);
        if (motivo is not null) return Resultado<PublicacionDto>.Invalido(motivo);

        var publicacion = new Publicacion
        {
            EntradaId = entrada.Id,
            VendedorId = actual.Id,
            PrecioReventa = dto.PrecioReventa.Value,
            Estado = EstadoPublicacion.Activa,
            FechaAlta = DateTime.UtcNow
        };
        entrada.Estado = EstadoEntrada.EnVenta;
        _db.Publicaciones.Add(publicacion);
        await _db.SaveChangesAsync();

        var salida = await _db.Publicaciones.AsNoTracking().Where(p => p.Id == publicacion.Id).Select(Proyecciones.Publicacion).FirstAsync();
        return Resultado<PublicacionDto>.Ok(salida);
    }

    public async Task<Resultado<bool>> ModificarPrecioAsync(int id, PublicacionUpdateDto dto, UsuarioActual actual)
    {
        var p = await _db.Publicaciones.Include(x => x.Entrada!).ThenInclude(e => e.Evento).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return Resultado<bool>.NoEncontrado($"No existe la publicación {id}.");
        if (!actual.EsAdmin && p.VendedorId != actual.Id)
            return Resultado<bool>.Prohibido("Solo el vendedor puede modificar su publicación.");
        if (p.Estado != EstadoPublicacion.Activa) return Resultado<bool>.Invalido("Solo se puede modificar una publicación Activa.");

        var motivo = ValidarPrecioYEvento(p.Entrada!.Evento!, dto.PrecioReventa!.Value);
        if (motivo is not null) return Resultado<bool>.Invalido(motivo);

        p.PrecioReventa = dto.PrecioReventa.Value;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Resultado<bool>.Invalido("La publicación cambió mientras se modificaba. Intente de nuevo."); }
        return Resultado<bool>.Ok(true);
    }

    public async Task<Resultado<bool>> CancelarAsync(int id, UsuarioActual actual)
    {
        var p = await _db.Publicaciones.Include(x => x.Entrada).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return Resultado<bool>.NoEncontrado($"No existe la publicación {id}.");
        if (!actual.EsAdmin && p.VendedorId != actual.Id)
            return Resultado<bool>.Prohibido("Solo el vendedor puede cancelar su publicación.");
        if (p.Estado != EstadoPublicacion.Activa) return Resultado<bool>.Invalido("Solo se puede cancelar una publicación Activa.");

        p.Estado = EstadoPublicacion.Cancelada;
        p.Entrada!.Estado = EstadoEntrada.Valida;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Resultado<bool>.Invalido("La publicación cambió mientras se cancelaba. Intente de nuevo."); }
        return Resultado<bool>.Ok(true);
    }

    /// <summary>Compra: cambia el dueño, regenera el código y registra la transferencia en una sola operación.</summary>
    public async Task<Resultado<TransferenciaDto>> ComprarAsync(int id, UsuarioActual actual)
    {
        var p = await _db.Publicaciones.Include(x => x.Entrada!).ThenInclude(e => e.Evento).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return Resultado<TransferenciaDto>.NoEncontrado($"No existe la publicación {id}.");

        var comprador = await _db.Usuarios.FirstAsync(u => u.Id == actual.Id);
        if (p.Estado != EstadoPublicacion.Activa) return Resultado<TransferenciaDto>.Invalido("Solo se puede comprar una publicación Activa.");
        if (p.Entrada!.Evento!.EstaFinalizado(DateTime.UtcNow)) return Resultado<TransferenciaDto>.Invalido("El evento ya finalizó.");
        if (comprador.Id == p.Entrada.PropietarioId) return Resultado<TransferenciaDto>.Invalido("El comprador no puede ser el vendedor.");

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

        try { await _db.SaveChangesAsync(); } // una sola transacción implícita + RowVersion (control de concurrencia)
        catch (DbUpdateConcurrencyException) { return Resultado<TransferenciaDto>.Invalido("La publicación fue comprada por otra persona. Intente con otra."); }

        var vendedor = await _db.Usuarios.AsNoTracking().FirstAsync(u => u.Id == p.VendedorId);
        return Resultado<TransferenciaDto>.Ok(new TransferenciaDto(transferencia.Id, p.Id, p.EntradaId, p.Entrada.Evento!.Nombre,
            vendedor.Id, vendedor.Nombre, comprador.Id, comprador.Nombre, transferencia.PrecioFinal, transferencia.Fecha,
            transferencia.CodigoNuevo));
    }
}
