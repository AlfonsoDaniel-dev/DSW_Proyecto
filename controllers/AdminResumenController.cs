using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize(Roles = "Administrador")]
[Route("api/admin/resumen")]
public class AdminResumenController : ControladorBase
{
    private readonly IResumenService _resumenService;

    public AdminResumenController(IResumenService resumenService)
    {
        _resumenService = resumenService;
    }

    [HttpGet]
    public IActionResult Obtener()
    {
        return Ok(new ResumenDTO
        {
            TotalPedidos = _resumenService.ObtenerTotalPedidos(),
            VentasTotales = _resumenService.ObtenerVentasTotales(),
            ProductosPocoStock = _resumenService.ObtenerProductosPocoStock().Select(p => p.ADto()).ToList()
        });
    }
}
