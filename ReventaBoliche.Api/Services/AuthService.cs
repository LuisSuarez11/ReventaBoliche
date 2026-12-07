using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;

namespace ReventaBoliche.Api.Services;

public interface IAuthService
{
    Task<Resultado<SesionDto>> LoginAsync(LoginDto dto);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthService(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    public async Task<Resultado<SesionDto>> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var u = await _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email);
        if (u is null || !PasswordHasher.Verificar(dto.Password, u.PasswordHash))
            return Resultado<SesionDto>.NoAutorizado("Correo o contraseña incorrectos.");

        var (token, expira) = _tokens.Crear(u);
        return Resultado<SesionDto>.Ok(new SesionDto(token, expira,
            new UsuarioDto(u.Id, u.Nombre, u.Email, u.Dni, u.FechaNac, u.Rol.ToString())));
    }
}
