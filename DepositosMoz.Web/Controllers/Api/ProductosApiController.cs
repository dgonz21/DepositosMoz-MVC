using DepositosMoz.Web.Models;
using DepositosMoz.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DepositosMoz.Web.Controllers.Api;

[ApiController]
[Route("api/productos")]
[Authorize(Policy = "PersonalAutorizado")]

public class ProductosApiController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosApiController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Producto>>> ObtenerTodos()
    {
        var productos =
            await _productoService.ObtenerProductosAsync();

        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Producto>> ObtenerPorId(int id)
    {
        var producto =
            await _productoService.ObtenerProductoPorIdAsync(id);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        return Ok(producto);
    }

    [HttpPost]
    public async Task<ActionResult<Producto>> Crear(Producto producto)
    {
        try
        {
            await _productoService.CrearProductoAsync(producto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = producto.Id },
                producto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        Producto producto)
    {
        if (id != producto.Id)
        {
            return BadRequest(new
            {
                mensaje =
                    "El identificador de la ruta no coincide con el producto."
            });
        }

        try
        {
            var actualizado =
                await _productoService.ActualizarProductoAsync(producto);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "Producto no encontrado."
                });
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }

    [Authorize(Policy = "SoloAdministrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id)
    {
        var desactivado =
            await _productoService.DesactivarProductoAsync(id);

        if (!desactivado)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        return NoContent();
    }
}
