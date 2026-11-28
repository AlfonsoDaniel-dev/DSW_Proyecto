using DSW_Proyecto.DTOs;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[Authorize(Roles = "Administrador")]
[Route("api/admin/categorias")]
public class AdminCategoriasController : ControladorBase
{
    private readonly ICategoriaService _categoriaService;

    public AdminCategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public IActionResult ObtenerTodas()
    {
        return Ok(_categoriaService.ObtenerTodas().Select(c => c.ADto()).ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult ObtenerPorId(int id)
    {
        var categoria = _categoriaService.ObtenerPorId(id);
        if (categoria == null)
        {
            return NotFound(new { mensaje = $"No existe una categoría con id {id}." });
        }

        return Ok(categoria.ADto());
    }

    [HttpPost]
    public IActionResult Crear([FromBody] CategoriaGuardarDTO dto)
    {
        return Ejecutar(() =>
        {
            var categoria = _categoriaService.Crear(dto.AModelo());
            return CreatedAtAction(nameof(ObtenerPorId), new { id = categoria.Id }, categoria.ADto());
        });
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, [FromBody] CategoriaGuardarDTO dto)
    {
        return Ejecutar(() => Ok(_categoriaService.Actualizar(id, dto.AModelo()).ADto()));
    }

    [HttpPatch("{id:int}/activar")]
    public IActionResult Activar(int id)
    {
        return Ejecutar(() => Ok(_categoriaService.CambiarEstado(id, true).ADto()));
    }

    [HttpPatch("{id:int}/desactivar")]
    public IActionResult Desactivar(int id)
    {
        return Ejecutar(() => Ok(_categoriaService.CambiarEstado(id, false).ADto()));
    }
}
