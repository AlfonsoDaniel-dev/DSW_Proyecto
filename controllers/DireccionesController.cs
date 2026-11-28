using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize]
[Route("api/direcciones")]
public class DireccionesController : ControladorBase
{
    private readonly IDireccionService _direccionService;

    public DireccionesController(IDireccionService direccionService)
    {
        _direccionService = direccionService;
    }

    [HttpGet]
    public IActionResult ObtenerTodas()
    {
        return Ejecutar(() => Ok(_direccionService.ObtenerPorUsuario(UsuarioId).Select(d => d.ADto()).ToList()));
    }

    [HttpGet("{id:int}")]
    public IActionResult ObtenerPorId(int id)
    {
        return Ejecutar(() => Ok(_direccionService.ObtenerPorId(id, UsuarioId).ADto()));
    }

    [HttpPost]
    public IActionResult Crear([FromBody] DireccionGuardarDTO dto)
    {
        return Ejecutar(() =>
        {
            var direccion = _direccionService.Crear(UsuarioId, dto.AModelo());
            return CreatedAtAction(nameof(ObtenerPorId), new { id = direccion.Id }, direccion.ADto());
        });
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, [FromBody] DireccionGuardarDTO dto)
    {
        return Ejecutar(() => Ok(_direccionService.Actualizar(id, UsuarioId, dto.AModelo()).ADto()));
    }

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        return Ejecutar(() =>
        {
            _direccionService.Eliminar(id, UsuarioId);
            return NoContent();
        });
    }

    [HttpPatch("{id:int}/predeterminada")]
    public IActionResult MarcarPredeterminada(int id)
    {
        return Ejecutar(() => Ok(_direccionService.MarcarPredeterminada(id, UsuarioId).ADto()));
    }
}
