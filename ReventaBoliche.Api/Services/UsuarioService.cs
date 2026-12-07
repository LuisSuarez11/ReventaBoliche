using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Models;

namespace ReventaBoliche.Api.Services;

public interface IUsuarioService
{
    Task<Resultado<UsuarioDto>> RegistrarAsync(UsuarioCreateDto dto);
    Task<List<UsuarioDto>> ListarAsync();
    Task<Resultado<UsuarioDto>> ObtenerAsync(int id, UsuarioActual actual);
    Task<Resultado<List<EntradaDto>>> ListarEntradasAsync(int id, UsuarioActual actual);
}

public class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _db;
    public UsuarioService(AppDbContext db) => _db = db;

    public async Task<Resultado<UsuarioDto>> RegistrarAsync(UsuarioCreateDto dto)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var fechaNac = dto.FechaNac!.Value;
        if (fechaNac > hoy.AddYears(-18)) return Resultado<UsuarioDto>.Invalido("El usuario debe ser mayor de 18 años.");

        var email = dto.Email.Trim().ToLowerInvariant();
        var dni = dto.Dni.Trim();
        if (await _db.Usuarios.AnyAsync(u => u.Email == email)) return Resultado<UsuarioDto>.Invalido("Ya existe un usuario con ese email.");
        if (await _db.Usuarios.AnyAsync(u => u.Dni == dni)) return Resultado<UsuarioDto>.Invalido("Ya existe un usuario con ese DNI.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(), Email = email, Dni = dni, FechaNac = fechaNac,
            PasswordHash = PasswordHasher.Hash(dto.Password), Rol = Rol.Estudiante
        };
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();
        return Resultado<UsuarioDto>.Ok(new UsuarioDto(usuario.Id, usuario.Nombre, usuario.Email, usuario.Dni, usuario.FechaNac, usuario.Rol.ToString()));
    }

    public Task<List<UsuarioDto>> ListarAsync() =>
        _db.Usuarios.AsNoTracking().OrderBy(u => u.Id).Select(Proyecciones.Usuario).ToListAsync();

    public async Task<Resultado<UsuarioDto>> ObtenerAsync(int id, UsuarioActual actual)
    {
        if (id != actual.Id && !actual.EsAdmin)
            return Resultado<UsuarioDto>.Prohibido("No tienes permiso para realizar esta acción.");
        var u = await _db.Usuarios.AsNoTracking().Where(x => x.Id == id).Select(Proyecciones.Usuario).FirstOrDefaultAsync();
        return u is null ? Resultado<UsuarioDto>.NoEncontrado($"No existe el usuario {id}.") : Resultado<UsuarioDto>.Ok(u);
    }

    public async Task<Resultado<List<EntradaDto>>> ListarEntradasAsync(int id, UsuarioActual actual)
    {
        if (id != actual.Id && !actual.EsAdmin)
            return Resultado<List<EntradaDto>>.Prohibido("No tienes permiso para realizar esta acción.");
        if (!await _db.Usuarios.AnyAsync(u => u.Id == id))
            return Resultado<List<EntradaDto>>.NoEncontrado($"No existe el usuario {id}.");

        var lista = await _db.Entradas.AsNoTracking().Where(e => e.PropietarioId == id)
            .OrderBy(e => e.Id).Select(Proyecciones.Entrada).ToListAsync();
        return Resultado<List<EntradaDto>>.Ok(lista);
    }
}
