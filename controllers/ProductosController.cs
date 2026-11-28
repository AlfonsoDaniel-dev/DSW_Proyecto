using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Route("api/productos")]
public class ProductosController : ControladorBase
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public IActionResult ObtenerCatalogo([FromQuery] int? categoriaId, [FromQuery] string? buscar)
    {
        return Ok(_productoService.ObtenerCatalogo(categoriaId, buscar).Select(p => p.ADto()).ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult ObtenerDetalle(int id)
    {
        var producto = _productoService.ObtenerDetalleCatalogo(id);
        if (producto == null)
        {
            return NotFound(new { mensaje = $"No existe un producto con id {id}." });
        }

        return Ok(producto.ADto());
    }
}
