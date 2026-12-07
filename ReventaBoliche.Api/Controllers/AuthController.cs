using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    /// <summary>Inicia sesión y devuelve un JWT con el rol del usuario.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<SesionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SesionDto>> Login(LoginDto dto) =>
        Responder(await _auth.LoginAsync(dto), Ok);
}
