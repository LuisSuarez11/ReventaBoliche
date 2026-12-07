using System.Linq.Expressions;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Services;

/// <summary>Proyecciones entidad → DTO de salida. Las entidades nunca salen de la API.</summary>
public static class Proyecciones
{
    public static readonly Expression<Func<Boliche, BolicheDto>> Boliche =
        b => new BolicheDto(b.Id, b.Nombre, b.Direccion, b.Capacidad);

    public static readonly Expression<Func<Usuario, UsuarioDto>> Usuario =
        u => new UsuarioDto(u.Id, u.Nombre, u.Email, u.Dni, u.FechaNac, u.Rol.ToString());

    public static readonly Expression<Func<Evento, EventoDto>> Evento = e => new EventoDto(
        e.Id, e.BolicheId, e.Boliche!.Nombre, e.Nombre, e.Fecha, e.PrecioOriginal, e.Estado.ToString(),
        e.Entradas.SelectMany(en => en.Publicaciones).Count(p => p.Estado == EstadoPublicacion.Activa),
        e.Entradas.SelectMany(en => en.Publicaciones)
            .Where(p => p.Estado == EstadoPublicacion.Activa)
            .Min(p => (decimal?)p.PrecioReventa));

    public static readonly Expression<Func<Entrada, EntradaDto>> Entrada = e => new EntradaDto(
        e.Id, e.EventoId, e.Evento!.Nombre, e.PropietarioId, e.Propietario!.Nombre,
        e.Codigo, e.Estado.ToString());

    public static readonly Expression<Func<Publicacion, PublicacionDto>> Publicacion = p => new PublicacionDto(
        p.Id, p.EntradaId, p.Entrada!.EventoId, p.Entrada.Evento!.Nombre, p.VendedorId, p.Vendedor!.Nombre,
        p.Entrada.Evento.PrecioOriginal, p.PrecioReventa, p.Estado.ToString(), p.FechaAlta);

    /// <summary>El código nuevo solo se muestra al comprador y a los administradores.</summary>
    public static Expression<Func<Transferencia, TransferenciaDto>> Transferencia(int usuarioId, bool admin) =>
        x => new TransferenciaDto(x.Id, x.PublicacionId, x.Publicacion!.EntradaId,
            x.Publicacion.Entrada!.Evento!.Nombre, x.Publicacion.VendedorId, x.Publicacion.Vendedor!.Nombre,
            x.CompradorId, x.Comprador!.Nombre, x.PrecioFinal, x.Fecha,
            admin || x.CompradorId == usuarioId ? x.CodigoNuevo : null);
}
