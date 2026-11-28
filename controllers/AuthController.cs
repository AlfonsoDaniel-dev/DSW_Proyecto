using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Route("api/auth")]
public class AuthController : ControladorBase
{
    private readonly IAutenticacionService _autenticacionService;
    private readonly IUsuarioService _usuarioService;

    public AuthController(IAutenticacionService autenticacionService, IUsuarioService usuarioService)
    {
        _autenticacionService = autenticacionService;
        _usuarioService = usuarioService;
    }

    [HttpPost("registro")]
    public IActionResult Registrar([FromBody] RegistroDTO dto)
    {
        return Ejecutar(() =>
        {
            var usuario = _autenticacionService.Registrar(dto.AModelo(), dto.Contrasena, dto.ConfirmarContrasena);
            return StatusCode(StatusCodes.Status201Created, usuario.ADto());
        });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Correo) || string.IsNullOrWhiteSpace(dto.Contrasena))
        {
            return BadRequest(new { mensaje = "El correo y la contraseña son obligatorios." });
        }

        var usuario = _autenticacionService.IniciarSesion(dto.Correo, dto.Contrasena);
        if (usuario == null)
        {
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
        }

        return Ok(new LoginRespuestaDTO
        {
            Token = _autenticacionService.GenerarToken(usuario),
            Usuario = usuario.ADto()
        });
    }

    [Authorize]
    [HttpGet("yo")]
    public IActionResult Yo()
    {
        return Ejecutar(() => Ok(_usuarioService.ObtenerPerfil(UsuarioId).ADto()));
    }
}
