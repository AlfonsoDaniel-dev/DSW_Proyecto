using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize]
[Route("api/perfil")]
public class PerfilController : ControladorBase
{
    private readonly IUsuarioService _usuarioService;

    public PerfilController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public IActionResult Obtener()
    {
        return Ejecutar(() => Ok(_usuarioService.ObtenerPerfil(UsuarioId).ADto()));
    }

    [HttpPut]
    public IActionResult Actualizar([FromBody] ActualizarPerfilDTO dto)
    {
        return Ejecutar(() => Ok(_usuarioService.ActualizarPerfil(UsuarioId, dto.AModelo()).ADto()));
    }
}
