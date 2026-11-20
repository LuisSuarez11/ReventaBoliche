namespace ReventaBoliche.Api.Models;

public class Evento
{
    public int Id { get; set; }
    public int BolicheId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    /// <summary>Fecha y hora de inicio (UTC).</summary>
    public DateTime Fecha { get; set; }
    public decimal PrecioOriginal { get; set; }
    public EstadoEvento Estado { get; set; } = EstadoEvento.Programado;

    public Boliche? Boliche { get; set; }
    public List<Entrada> Entradas { get; set; } = new();

    /// <summary>RN-17: finalizado si su estado es Finalizado o su fecha ya pasó.</summary>
    public bool EstaFinalizado(DateTime ahoraUtc) =>
        Estado == EstadoEvento.Finalizado || Fecha <= ahoraUtc;
}
