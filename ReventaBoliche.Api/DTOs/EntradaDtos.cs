using System.ComponentModel.DataAnnotations;

namespace ReventaBoliche.Api.DTOs;

// ---------- Boliches ----------
public record BolicheDto(int Id, string Nombre, string Direccion, int Capacidad);

// ---------- Eventos ----------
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
}

public record UsuarioDto(int Id, string Nombre, string Email, string Dni, DateOnly FechaNac);

// ---------- Entradas ----------
public class EntradaCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int? EventoId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? PropietarioId { get; set; }
}

public record EntradaDto(int Id, int EventoId, string Evento, int PropietarioId, string Propietario,
    string Codigo, string Estado);

// ---------- Publicaciones ----------
public class PublicacionCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int? EntradaId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? VendedorId { get; set; }

    [Required, Range(0.01, 1_000_000)]
    public decimal? PrecioReventa { get; set; }
}

public class PublicacionUpdateDto
{
    [Required, Range(0.01, 1_000_000)]
    public decimal? PrecioReventa { get; set; }
}

public class CompraDto
{
    [Required, Range(1, int.MaxValue)]
    public int? CompradorId { get; set; }
}

public record PublicacionDto(int Id, int EntradaId, int EventoId, string Evento, int VendedorId,
    string Vendedor, decimal PrecioOriginal, decimal PrecioReventa, string Estado, DateTime FechaAlta);

// ---------- Transferencias ----------
public record TransferenciaDto(int Id, int PublicacionId, int EntradaId, int CompradorId, string Comprador,
    decimal PrecioFinal, DateTime Fecha, string CodigoNuevo);
