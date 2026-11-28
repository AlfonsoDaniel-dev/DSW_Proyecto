using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace DSW_Proyecto.controllers;

[ApiController]
[Produces("application/json")]
public abstract class ControladorBase : ControllerBase
{
    protected int UsuarioId
    {
        get
        {
            var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(valor, out var id))
            {
                throw new UnauthorizedAccessException("El token no contiene un usuario válido.");
            }

            return id;
        }
    }

    protected IActionResult Ejecutar(Func<IActionResult> accion)
    {
        try
        {
            return accion();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
