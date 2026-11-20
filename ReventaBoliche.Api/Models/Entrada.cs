namespace ReventaBoliche.Api.Models;

public class Entrada
{
    public int Id { get; set; }
    public int EventoId { get; set; }
    public int PropietarioId { get; set; }
    /// <summary>Código único; se regenera cada vez que la entrada cambia de dueño.</summary>
    public string Codigo { get; set; } = string.Empty;
    public EstadoEntrada Estado { get; set; } = EstadoEntrada.Valida;

    public Evento? Evento { get; set; }
    public Usuario? Propietario { get; set; }
    public List<Publicacion> Publicaciones { get; set; } = new();
}
