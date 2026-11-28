using DepositosMoz.Web.Data;
using DepositosMoz.Web.Queries;
using DepositosMoz.Web.Repositories;
using DepositosMoz.Web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
IServiceProvider? appServices = null;

// MVC
builder.Services.AddControllersWithViews();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Ingrese el token JWT."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "Bearer",
                document)] = []
        });
});
// Servicios y repositorios
builder.Services.AddScoped<ConsultasMoz>();
builder.Services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IUnidadTrabajo, UnidadTrabajo>();

// Proveedor de base de datos
var proveedorBaseDatos =
    builder.Configuration["DatabaseProvider"] ?? "Sqlite";

builder.Services.AddDbContext<DepositosMozDbContext>(options =>
{
    if (proveedorBaseDatos.Equals(
        "SqlServer",
        StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString(
                "DepositosMozDB"));
    }
    else
    {
        options.UseSqlite(
            builder.Configuration.GetConnectionString(
                "Sqlite"));
    }
});

// ASP.NET Identity
builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<DepositosMozDbContext>()
    .AddDefaultTokenProviders();

// JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "La clave JWT no está configurada.");

builder.Services
    .AddAuthentication("MozAuth")
    .AddPolicyScheme("MozAuth", "Autenticacion MOZ", options =>
    {
        options.ForwardDefaultSelector = context =>
            context.Request.Path.StartsWithSegments("/api")
                ? JwtBearerDefaults.AuthenticationScheme
                : "MvcCookie";
    })
    .AddCookie("MvcCookie", options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/Denegado";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey))
            };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SoloAdministrador", policy =>
        policy.RequireRole("Administrador"));

    options.AddPolicy("PersonalAutorizado", policy =>
        policy.RequireRole("Administrador", "Empleado"));
});

builder.Services.AddProblemDetails();

builder.Services.AddHealthChecks()
    .AddCheck("base_datos", () =>
    {
        using var scope = appServices!.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<DepositosMozDbContext>();

        return db.Database.CanConnect()
            ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy()
            : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy();
    });

builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();
appServices = app.Services;

// Crear o actualizar la base de datos
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<DepositosMozDbContext>();

    if (proveedorBaseDatos.Equals(
        "SqlServer",
        StringComparison.OrdinalIgnoreCase))
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }
}

// Crear roles iniciales
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles =
    {
        "Administrador",
        "Empleado"
    };

    foreach (var rol in roles)
    {
        if (!await roleManager.RoleExistsAsync(rol))
        {
            await roleManager.CreateAsync(
                new IdentityRole(rol));
        }
    }
}

// Swagger
using (var scope = app.Services.CreateScope())
{
    var usuarios = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    var email = app.Configuration["Admin:Email"];
    var password = app.Configuration["Admin:Password"];

    if (!string.IsNullOrWhiteSpace(email) &&
        !string.IsNullOrWhiteSpace(password))
    {
        var admin = await usuarios.FindByEmailAsync(email);

        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var resultado = await usuarios.CreateAsync(admin, password);

            if (!resultado.Succeeded)
                throw new InvalidOperationException(
                    "No fue posible crear el administrador.");

            var rol = await usuarios.AddToRoleAsync(admin, "Administrador");

            if (!rol.Succeeded)
                throw new InvalidOperationException(
                    "No fue posible asignar el rol administrativo.");
        }
        else if (!await usuarios.IsInRoleAsync(admin, "Administrador"))
        {
            throw new InvalidOperationException(
                "La cuenta administrativa ya existe sin el rol requerido.");
        }
    }
}

app.UseSwagger();
app.UseSwaggerUI();

// Manejo de errores en producción
if (!app.Environment.IsDevelopment())
{

    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var error = context.Features.Get<
            Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();

        app.Logger.LogError(error?.Error,
            "Error procesando {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        await Results.Problem(
            title: "Error interno del servidor",
            statusCode: 500
        ).ExecuteAsync(context);
    });
});



app.UseRouting();

app.Use(async (context, next) =>
{
    var reloj = System.Diagnostics.Stopwatch.StartNew();

    try
    {
        await next();
    }
    finally
    {
        reloj.Stop();

        app.Logger.LogInformation(
            "HTTP {Method} {Path} - {StatusCode} - {Elapsed} ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            reloj.ElapsedMilliseconds);
    }
});



// Seguridad
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Controladores API
app.MapControllers();
app.MapHealthChecks("/health");


// Controladores MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
