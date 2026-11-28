using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize]
[Route("api/pedidos")]
public class PedidosController : ControladorBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpPost]
    public IActionResult Confirmar([FromBody] CheckoutDTO dto)
    {
        return Ejecutar(() =>
        {
            var pedido = _pedidoService.Confirmar(UsuarioId, dto.DireccionId, dto.MetodoPago);
            return CreatedAtAction(nameof(ObtenerDetalle), new { id = pedido.Id }, pedido.ADto());
        });
    }

    [HttpGet]
    public IActionResult ObtenerMisPedidos()
    {
        return Ejecutar(() => Ok(_pedidoService.ObtenerPorUsuario(UsuarioId).Select(p => p.ADto()).ToList()));
    }

    [HttpGet("{id:int}")]
    public IActionResult ObtenerDetalle(int id)
    {
        return Ejecutar(() => Ok(_pedidoService.ObtenerDetalle(id, UsuarioId).ADto()));
    }

    [HttpPatch("{id:int}/cancelar")]
    public IActionResult Cancelar(int id)
    {
        return Ejecutar(() => Ok(_pedidoService.Cancelar(id, UsuarioId).ADto()));
    }
}
