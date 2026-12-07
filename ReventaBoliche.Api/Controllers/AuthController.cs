using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Data;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    /// <summary>Inicia sesión y devuelve un JWT con el rol del usuario.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<SesionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SesionDto>> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var u = await _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email);
        if (u is null || !PasswordHasher.Verificar(dto.Password, u.PasswordHash))
            return Problem(detail: "Correo o contraseña incorrectos.", statusCode: StatusCodes.Status401Unauthorized,
                title: "Credenciales inválidas");

        var (token, expira) = _tokens.Crear(u);
        return Ok(new SesionDto(token, expira, new UsuarioDto(u.Id, u.Nombre, u.Email, u.Dni, u.FechaNac, u.Rol.ToString())));
    }
}
