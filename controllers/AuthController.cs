using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAutenticacionService _autenticacionService;
    private readonly IUsuarioService _usuarioService;

    public AuthController(IAutenticacionService autenticacionService, IUsuarioService usuarioService)
    {
        _autenticacionService = autenticacionService;
        _usuarioService = usuarioService;
    }

    [HttpPost("registro")]
    [ProducesResponseType(typeof(UsuarioDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<UsuarioDTO> Registrar([FromBody] RegistroDTO registro)
    {
        try
        {
            var usuario = _autenticacionService.Registrar(registro);
            return CreatedAtAction(nameof(ObtenerUsuarioActual), null, usuario);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginRespuestaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginRespuestaDTO> Login([FromBody] LoginDTO login)
    {
        try
        {
            var respuesta = _autenticacionService.IniciarSesion(login);
            if (respuesta == null)
            {
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
            }

            return Ok(respuesta);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("yo")]
    [ProducesResponseType(typeof(UsuarioDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<UsuarioDTO> ObtenerUsuarioActual()
    {
        try
        {
            return Ok(_usuarioService.ObtenerPerfil(User.ObtenerUsuarioId()));
        }
        catch (KeyNotFoundException)
        {
            return Unauthorized(new { mensaje = "La sesión ya no es válida." });
        }
    }
}
