namespace ReventaBoliche.Api.Models;

public class Boliche
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public int Capacidad { get; set; }

    public List<Evento> Eventos { get; set; } = new();
}
