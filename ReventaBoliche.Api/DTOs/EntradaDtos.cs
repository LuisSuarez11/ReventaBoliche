using System.ComponentModel.DataAnnotations;

namespace ReventaBoliche.Api.DTOs;

// ---------- Autenticación ----------
public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record SesionDto(string Token, DateTime ExpiraEn, UsuarioDto Usuario);

// ---------- Boliches ----------
public class BolicheWriteDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Direccion { get; set; } = string.Empty;

    [Required, Range(1, 100000)]
    public int? Capacidad { get; set; }
}

public record BolicheDto(int Id, string Nombre, string Direccion, int Capacidad);

// ---------- Eventos ----------
public class EventoWriteDto
{
    [Required, Range(1, int.MaxValue)]
    public int? BolicheId { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public DateTime? Fecha { get; set; }

    [Required, Range(0.01, 1_000_000)]
    public decimal? PrecioOriginal { get; set; }
}

public record EventoDto(int Id, int BolicheId, string Boliche, string Nombre, DateTime Fecha,
    decimal PrecioOriginal, string Estado, int PublicacionesActivas, decimal? PrecioMinimoReventa);

// ---------- Usuarios ----------
public class UsuarioCreateDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Dni { get; set; } = string.Empty;

    [Required]
    public DateOnly? FechaNac { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

public record UsuarioDto(int Id, string Nombre, string Email, string Dni, DateOnly FechaNac, string Rol);

// ---------- Entradas ----------
public class EntradaCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int? EventoId { get; set; }

    /// <summary>Opcional para estudiantes (siempre es el usuario autenticado). Obligatorio para administradores.</summary>
    public int? PropietarioId { get; set; }
}

public record EntradaDto(int Id, int EventoId, string Evento, int PropietarioId, string Propietario,
    string Codigo, string Estado);

// ---------- Publicaciones ----------
public class PublicacionCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int? EntradaId { get; set; }

    [Required, Range(0.01, 1_000_000)]
    public decimal? PrecioReventa { get; set; }
}

public class PublicacionUpdateDto
{
    [Required, Range(0.01, 1_000_000)]
    public decimal? PrecioReventa { get; set; }
}

public record PublicacionDto(int Id, int EntradaId, int EventoId, string Evento, int VendedorId,
    string Vendedor, decimal PrecioOriginal, decimal PrecioReventa, string Estado, DateTime FechaAlta);

// ---------- Transferencias ----------
/// <summary>CodigoNuevo solo se devuelve al comprador y a administradores.</summary>
public record TransferenciaDto(int Id, int PublicacionId, int EntradaId, string Evento, int VendedorId,
    string Vendedor, int CompradorId, string Comprador, decimal PrecioFinal, DateTime Fecha, string? CodigoNuevo);
