using Microsoft.AspNetCore.Authorization;
using DepositosMoz.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DepositosMoz.Web.Controllers;

[Route("productos/busqueda")]
[Authorize(AuthenticationSchemes = "MvcCookie", Policy = "PersonalAutorizado")]
public class BusquedaProductosController : Controller
{
    private readonly DepositosMozDbContext _db;

    public BusquedaProductosController(DepositosMozDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Buscar(string? q)
    {
        q = (q ?? "").Trim();

        if (q.Length > 100)
            return BadRequest();

        var productos = await _db.Set<DepositosMoz.Web.Models.Producto>()
            .AsNoTracking()
            .Where(p => q == "" || p.Nombre.Contains(q))
            .Select(p => p.Id)
            .ToListAsync();

        return Json(productos);
    }
}
