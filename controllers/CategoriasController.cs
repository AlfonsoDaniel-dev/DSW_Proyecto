using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Route("api/categorias")]
public class CategoriasController : ControladorBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public IActionResult ObtenerActivas()
    {
        return Ok(_categoriaService.ObtenerActivas().Select(c => c.ADto()).ToList());
    }
}
