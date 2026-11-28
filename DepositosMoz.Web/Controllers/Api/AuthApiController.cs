using DepositosMoz.Web.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DepositosMoz.Web.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IConfiguration _configuration;

    public AuthApiController(
        UserManager<IdentityUser> userManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registrar(
        RegistroUsuarioDto modelo)
    {
        var existente =
            await _userManager.FindByEmailAsync(modelo.Email);

        if (existente != null)
        {
            return BadRequest(new
            {
                mensaje = "El correo ya está registrado."
            });
        }

        var usuario = new IdentityUser
        {
            UserName = modelo.Email,
            Email = modelo.Email
        };

        var resultado =
            await _userManager.CreateAsync(
                usuario,
                modelo.Password);

        if (!resultado.Succeeded)
        {
            return BadRequest(new
            {
                errores = resultado.Errors
                    .Select(e => e.Description)
            });
        }

        await _userManager.AddToRoleAsync(
            usuario,
            "Empleado");

        return Ok(new
        {
            mensaje = "Usuario registrado correctamente.",
            rol = "Empleado"
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto modelo)
    {
        var usuario =
            await _userManager.FindByEmailAsync(modelo.Email);

        if (usuario == null ||
            !await _userManager.CheckPasswordAsync(
                usuario,
                modelo.Password))
        {
            return Unauthorized(new
            {
                mensaje = "Credenciales incorrectas."
            });
        }

        var roles =
            await _userManager.GetRolesAsync(usuario);

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                usuario.Id),

            new(
                ClaimTypes.Name,
                usuario.UserName ?? string.Empty),

            new(
                ClaimTypes.Email,
                usuario.Email ?? string.Empty)
        };

        foreach (var rol in roles)
        {
            claims.Add(
                new Claim(
                    ClaimTypes.Role,
                    rol));
        }

        var clave =
            _configuration["Jwt:Key"]!;

        var key =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(clave));

        var credenciales =
            new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credenciales);

        return Ok(new
        {
            token = new JwtSecurityTokenHandler()
                .WriteToken(token),

            expiracion = token.ValidTo,
            roles
        });
    }
}