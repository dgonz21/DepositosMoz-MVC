using DepositosMoz.Web.Models;
using DepositosMoz.Web.Services;
using DepositosMoz.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace DepositosMoz.Web.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
[Authorize(Policy = "PersonalAutorizado")]
public class PedidosApiController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosApiController(
        IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pedido>>> ObtenerTodos()
    {
        var pedidos =
            await _pedidoService.ObtenerPedidosAsync();

        return Ok(pedidos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Pedido>> ObtenerPorId(int id)
    {
        var pedido =
            await _pedidoService.ObtenerPedidoPorIdAsync(id);

        if (pedido == null)
        {
            return NotFound(new
            {
                mensaje = "Pedido no encontrado."
            });
        }

        return Ok(pedido);
    }

    [HttpPost]
    public async Task<ActionResult<Pedido>> Crear(
        PedidoCrearViewModel modelo)
    {
        var pedido = new Pedido
        {
            ClienteId = modelo.ClienteId,
            FechaEntrega = modelo.FechaEntrega!.Value,
            Observaciones = modelo.Observaciones,

            Detalles = modelo.Detalles
                .Select(detalle => new DetallePedido
                {
                    ProductoId = detalle.ProductoId,
                    Cantidad = detalle.Cantidad
                })
                .ToList()
        };

        try
        {
            await _pedidoService.CrearPedidoAsync(pedido);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = pedido.Id },
                pedido);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }

    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(
        int id,
        int estadoId)
    {
        if (estadoId < 1 || estadoId > 4)
        {
            return BadRequest(new
            {
                mensaje = "El estado seleccionado no es válido."
            });
        }

        var actualizado =
            await _pedidoService.CambiarEstadoPedidoAsync(
                id,
                estadoId);

        if (!actualizado)
        {
            return NotFound(new
            {
                mensaje = "Pedido no encontrado."
            });
        }

        return NoContent();
    }
}
