using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize]
[Route("api/carrito")]
public class CarritoController : ControladorBase
{
    private readonly ICarritoService _carritoService;

    public CarritoController(ICarritoService carritoService)
    {
        _carritoService = carritoService;
    }

    [HttpGet]
    public IActionResult Obtener()
    {
        return Ejecutar(() => Ok(ConstruirCarrito(UsuarioId)));
    }

    [HttpPost("items")]
    public IActionResult Agregar([FromBody] AgregarCarritoDTO dto)
    {
        return Ejecutar(() =>
        {
            _carritoService.Agregar(UsuarioId, dto.ProductoId, dto.Cantidad);
            return Ok(ConstruirCarrito(UsuarioId));
        });
    }

    [HttpPut("items/{productoId:int}")]
    public IActionResult ActualizarCantidad(int productoId, [FromBody] CantidadDTO dto)
    {
        return Ejecutar(() =>
        {
            _carritoService.ActualizarCantidad(UsuarioId, productoId, dto.Cantidad);
            return Ok(ConstruirCarrito(UsuarioId));
        });
    }

    [HttpDelete("items/{productoId:int}")]
    public IActionResult Eliminar(int productoId)
    {
        return Ejecutar(() =>
        {
            _carritoService.Eliminar(UsuarioId, productoId);
            return Ok(ConstruirCarrito(UsuarioId));
        });
    }

    [HttpDelete]
    public IActionResult Vaciar()
    {
        return Ejecutar(() =>
        {
            _carritoService.Vaciar(UsuarioId);
            return NoContent();
        });
    }

    private CarritoDTO ConstruirCarrito(int usuarioId)
    {
        var items = _carritoService.ObtenerItems(usuarioId);
        var subtotal = _carritoService.CalcularSubtotal(items);
        var envio = _carritoService.CalcularEnvio(subtotal);

        return new CarritoDTO
        {
            Items = items.Select(i => i.ADto()).ToList(),
            Subtotal = subtotal,
            CostoEnvio = envio,
            Total = subtotal + envio
        };
    }
}
