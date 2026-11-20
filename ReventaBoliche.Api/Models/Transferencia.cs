namespace ReventaBoliche.Api.Models;

public class Transferencia
{
    public int Id { get; set; }
    public int PublicacionId { get; set; }
    public int CompradorId { get; set; }
    public decimal PrecioFinal { get; set; }
    public DateTime Fecha { get; set; }
    public string CodigoNuevo { get; set; } = string.Empty;

    public Publicacion? Publicacion { get; set; }
    public Usuario? Comprador { get; set; }
}
