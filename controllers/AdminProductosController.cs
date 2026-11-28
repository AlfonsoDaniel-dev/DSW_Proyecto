using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize(Roles = "Administrador")]
[Route("api/admin/productos")]
public class AdminProductosController : ControladorBase
{
    private readonly IProductoService _productoService;

    public AdminProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public IActionResult ObtenerTodos([FromQuery] int? categoriaId, [FromQuery] string? buscar)
    {
        return Ok(_productoService.ObtenerTodos(categoriaId, buscar).Select(p => p.ADto()).ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult ObtenerPorId(int id)
    {
        var producto = _productoService.ObtenerPorId(id);
        if (producto == null)
        {
            return NotFound(new { mensaje = $"No existe un producto con id {id}." });
        }

        return Ok(producto.ADto());
    }

    [HttpPost]
    public IActionResult Crear([FromBody] ProductoGuardarDTO dto)
    {
        return Ejecutar(() =>
        {
            var producto = _productoService.Crear(dto.AModelo());
            return CreatedAtAction(nameof(ObtenerPorId), new { id = producto.Id }, producto.ADto());
        });
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, [FromBody] ProductoGuardarDTO dto)
    {
        return Ejecutar(() => Ok(_productoService.Actualizar(id, dto.AModelo()).ADto()));
    }

    [HttpPatch("{id:int}/activar")]
    public IActionResult Activar(int id)
    {
        return Ejecutar(() => Ok(_productoService.CambiarEstado(id, true).ADto()));
    }

    [HttpPatch("{id:int}/desactivar")]
    public IActionResult Desactivar(int id)
    {
        return Ejecutar(() => Ok(_productoService.CambiarEstado(id, false).ADto()));
    }
}
