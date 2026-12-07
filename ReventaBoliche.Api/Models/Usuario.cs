namespace ReventaBoliche.Api.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public DateOnly FechaNac { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public Rol Rol { get; set; } = Rol.Estudiante;

    public List<Entrada> Entradas { get; set; } = new();
    public List<Publicacion> Publicaciones { get; set; } = new();
    public List<Transferencia> Compras { get; set; } = new();
}
