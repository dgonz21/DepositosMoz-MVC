using DepositosMoz.Web.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DepositosMoz.Web.Controllers;

public class CuentaController : Controller
{
    private readonly UserManager<IdentityUser> _usuarios;
    private readonly ILogger<CuentaController> _logger;

    public CuentaController(
        UserManager<IdentityUser> usuarios,
        ILogger<CuentaController> logger)
    {
        _usuarios = usuarios;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login() => View(new LoginDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto modelo)
    {
        if (!ModelState.IsValid)
            return View(modelo);

        var usuario = await _usuarios.FindByEmailAsync(modelo.Email);

        if (usuario == null ||
            await _usuarios.IsLockedOutAsync(usuario))
        {
            ModelState.AddModelError("", "Credenciales incorrectas.");
            return View(modelo);
        }

        if (!await _usuarios.CheckPasswordAsync(usuario, modelo.Password))
        {
            await _usuarios.AccessFailedAsync(usuario);
            ModelState.AddModelError("", "Credenciales incorrectas.");
            return View(modelo);
        }

        await _usuarios.ResetAccessFailedCountAsync(usuario);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Name, usuario.UserName ?? ""),
            new(ClaimTypes.Email, usuario.Email ?? "")
        };

        foreach (var rol in await _usuarios.GetRolesAsync(usuario))
            claims.Add(new Claim(ClaimTypes.Role, rol));

        var identidad = new ClaimsIdentity(claims, "MvcCookie");

        await HttpContext.SignInAsync(
            "MvcCookie",
            new ClaimsPrincipal(identidad));

        _logger.LogInformation(
            "Inicio de sesion exitoso: {UsuarioId}", usuario.Id);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(AuthenticationSchemes = "MvcCookie")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("MvcCookie");
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Denegado()
    {
        return StatusCode(403, "Acceso denegado.");
    }
}
