using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize(Roles = "Administrador")]
[Route("api/admin/pedidos")]
public class AdminPedidosController : ControladorBase
{
    private readonly IPedidoService _pedidoService;

    public AdminPedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public IActionResult ObtenerTodos([FromQuery] string? estado)
    {
        return Ejecutar(() => Ok(_pedidoService.ObtenerTodos(estado).Select(p => p.ADto()).ToList()));
    }

    [HttpGet("{id:int}")]
    public IActionResult ObtenerPorId(int id)
    {
        return Ejecutar(() => Ok(_pedidoService.ObtenerPorId(id).ADto()));
    }

    [HttpPatch("{id:int}/estado")]
    public IActionResult CambiarEstado(int id, [FromBody] CambiarEstadoDTO dto)
    {
        return Ejecutar(() => Ok(_pedidoService.CambiarEstado(id, dto.Estado).ADto()));
    }
}
