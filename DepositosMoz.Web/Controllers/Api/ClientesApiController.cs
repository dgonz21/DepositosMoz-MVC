using DepositosMoz.Web.Models;
using DepositosMoz.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DepositosMoz.Web.Controllers.Api;

[ApiController]
[Route("api/clientes")]
[Authorize(Policy = "PersonalAutorizado")]
public class ClientesApiController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesApiController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> ObtenerTodos()
    {
        var clientes =
            await _clienteService.ObtenerClientesAsync();

        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cliente>> ObtenerPorId(int id)
    {
        var cliente =
            await _clienteService.ObtenerClientePorIdAsync(id);

        if (cliente == null)
        {
            return NotFound(new
            {
                mensaje = "Cliente no encontrado."
            });
        }

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<Cliente>> Crear(Cliente cliente)
    {
        try
        {
            await _clienteService.CrearClienteAsync(cliente);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = cliente.Id },
                cliente);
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
        Cliente cliente)
    {
        if (id != cliente.Id)
        {
            return BadRequest(new
            {
                mensaje =
                    "El identificador de la ruta no coincide con el cliente."
            });
        }

        try
        {
            var actualizado =
                await _clienteService.ActualizarClienteAsync(cliente);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "Cliente no encontrado."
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
            await _clienteService.DesactivarClienteAsync(id);

        if (!desactivado)
        {
            return NotFound(new
            {
                mensaje = "Cliente no encontrado."
            });
        }

        return NoContent();
    }
}
