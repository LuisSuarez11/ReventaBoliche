using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReventaBoliche.Api.DTOs;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Controllers;

[Route("api/usuarios")]
public class UsuariosController : ApiControllerBase
{
    private readonly IUsuarioService _usuarios;
    public UsuariosController(IUsuarioService usuarios) => _usuarios = usuarios;

    /// <summary>Registra un usuario estudiante (mayor de 18 años, email y DNI únicos). Público.</summary>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> Registrar(UsuarioCreateDto dto) =>
        Responder(await _usuarios.RegistrarAsync(dto), u => CreatedAtAction(nameof(Obtener), new { id = u.Id }, u));

    /// <summary>Lista todos los usuarios (solo administrador).</summary>
    [HttpGet]
    [Authorize(Roles = SoloAdmin)]
    [ProducesResponseType<List<UsuarioDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UsuarioDto>>> Listar() => Ok(await _usuarios.ListarAsync());

    /// <summary>Consulta un usuario por ID (el propio usuario o un administrador).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> Obtener(int id) => Responder(await _usuarios.ObtenerAsync(id, Actual), Ok);

    /// <summary>Lista las entradas de un usuario (el propio usuario o un administrador).</summary>
    [HttpGet("{id:int}/entradas")]
    [ProducesResponseType<List<EntradaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EntradaDto>>> ListarEntradas(int id) =>
        Responder(await _usuarios.ListarEntradasAsync(id, Actual), Ok);
}
