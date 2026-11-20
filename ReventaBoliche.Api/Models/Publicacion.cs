namespace ReventaBoliche.Api.Models;

public class Publicacion
{
    public int Id { get; set; }
    public int EntradaId { get; set; }
    public int VendedorId { get; set; }
    public decimal PrecioReventa { get; set; }
    public EstadoPublicacion Estado { get; set; } = EstadoPublicacion.Activa;
    public DateTime FechaAlta { get; set; }

    /// <summary>Token de concurrencia (RN-20): evita que dos compradores compren a la vez.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Entrada? Entrada { get; set; }
    public Usuario? Vendedor { get; set; }
    public Transferencia? Transferencia { get; set; }
}
