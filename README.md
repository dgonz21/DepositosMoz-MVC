# Depósitos MOZ

Sistema web para la gestión de clientes, productos y pedidos de Depósitos MOZ.

## Información académica

- Universidad Don Bosco.
- Desarrollo de Aplicaciones con Software Propietario (DAS901).
- Fase IV: Integración final del sistema.

### Integrantes

- Santamaria Chacon, Cristopher Enrique.
- Dennis Alexander Gonzalez Salinas.

## Tecnologías utilizadas

- ASP.NET Core MVC (.NET 10).
- C#.
- Entity Framework Core.
- SQL Server Express.
- ASP.NET Core Identity.
- JWT.
- Razor, HTML, CSS y JavaScript.
- Fetch API.
- Swagger / OpenAPI.
- xUnit.
- Git y GitHub.

## Funcionalidades

- Gestión de clientes.
- Gestión de productos e inventario.
- Gestión de pedidos y sus detalles.
- API REST con operaciones CRUD.
- Autenticación y autorización mediante roles.
- Búsqueda dinámica de productos.
- Validación de datos.
- Protección antiforgery.
- Registro de eventos y manejo de excepciones.
- Monitoreo mediante Health Checks.

## Arquitectura

El sistema utiliza el patrón MVC y una arquitectura organizada en modelos,
controladores, vistas, servicios, repositorios y acceso a datos mediante
Entity Framework Core.

## Requisitos

- .NET SDK 10.
- SQL Server Express.
- Git.
- Visual Studio o Visual Studio Code.

## Instalación

Clonar el repositorio:

```bash
git clone https://github.com/dgonz21/DepositosMoz-MVC.git
cd DepositosMoz-MVC
dotnet restore
```

## Configuración de la base de datos y seguridad

Desde PowerShell:

```powershell
dotnet user-secrets init --project DepositosMoz.Web

dotnet user-secrets set "DatabaseProvider" "SqlServer" --project DepositosMoz.Web

dotnet user-secrets set "ConnectionStrings:DepositosMozDB" "Server=.\SQLEXPRESS;Database=DepositosMozDB;Trusted_Connection=True;TrustServerCertificate=True;" --project DepositosMoz.Web

$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$jwt = [Convert]::ToBase64String($bytes)
$rng.Dispose()

dotnet user-secrets set "Jwt:Key" "$jwt" --project DepositosMoz.Web
dotnet user-secrets set "Jwt:Issuer" "DepositosMoz" --project DepositosMoz.Web
dotnet user-secrets set "Jwt:Audience" "DepositosMozAPI" --project DepositosMoz.Web

dotnet user-secrets set "Admin:Email" "admin@depositosmoz.local" --project DepositosMoz.Web
dotnet user-secrets set "Admin:Password" "CambiarPorClaveSegura2026!" --project DepositosMoz.Web
```

La contraseña anterior es un ejemplo de configuración y debe sustituirse
por una contraseña privada antes de ejecutar el sistema.

Las credenciales y claves JWT no deben almacenarse en el repositorio.

## Migraciones

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef database update --project DepositosMoz.Web
```

Si dotnet-ef ya está instalado, puede utilizarse la versión compatible existente.

## Ejecución

```powershell
dotnet dev-certs https --trust

$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DOTNET_ENVIRONMENT = "Development"

dotnet run --project DepositosMoz.Web --no-launch-profile --urls "https://localhost:7044;http://localhost:5044"
```

### Acceso al sistema

- Aplicación: https://localhost:7044/
- Inicio de sesión: https://localhost:7044/Cuenta/Login
- Swagger: https://localhost:7044/swagger/index.html
- Monitoreo: https://localhost:7044/health

## API REST

| Método | Endpoint | Función |
|---|---|---|
| POST | /api/auth/login | Autenticación JWT |
| POST | /api/auth/register | Registro de usuario |
| GET | /api/productos | Consultar productos |
| GET | /api/productos/{id} | Consultar producto |
| POST | /api/productos | Crear producto |
| PUT | /api/productos/{id} | Actualizar producto |
| DELETE | /api/productos/{id} | Desactivar producto |
| GET | /api/clientes | Consultar clientes |
| GET | /api/pedidos | Consultar pedidos |

La documentación completa de los endpoints está disponible mediante Swagger.

## Roles y autorización

- Administrador: gestión del sistema y operaciones administrativas.
- Empleado: acceso a las operaciones autorizadas de gestión.

La API utiliza tokens JWT y la interfaz MVC utiliza autenticación mediante cookies.

## Pruebas automatizadas

```powershell
dotnet build
dotnet test
dotnet list package --vulnerable --include-transitive
```

Resultados de la validación de la Fase IV:

- 25 pruebas automatizadas aprobadas.
- 9 comprobaciones REST satisfactorias.
- Validación de autenticación y autorización.
- Rechazo de solicitudes sin token antiforgery.
- Sin vulnerabilidades detectadas por NuGet durante la revisión.

## Publicación

```powershell
dotnet publish DepositosMoz.Web -c Release -o ./publish
```

La publicación genera los archivos compilados y la configuración web.config
necesaria para el alojamiento mediante IIS.

Para IIS se requiere habilitar el servidor web, instalar el Hosting Bundle
de ASP.NET Core y configurar las variables de entorno, HTTPS y los permisos
de acceso a SQL Server.

La configuración de producción debe mantenerse fuera del repositorio.

## Repositorio

https://github.com/dgonz21/DepositosMoz-MVC

## Historial de contribuciones

https://github.com/dgonz21/DepositosMoz-MVC/commits/main/

## Despliegue final en IIS

La aplicacion fue publicada en configuracion Release y desplegada
localmente en Microsoft IIS 10.0 con ASP.NET Core Hosting Bundle.

- Entorno: Production.
- Base de datos: SQL Server Express.
- Servidor web: IIS 10.0.
- Autenticacion: ASP.NET Identity y JWT.
- HTTP: puerto 7085.
- HTTPS: puerto 7444.
- Certificado autofirmado de confianza local.

### Resultados de validacion

| Prueba | Resultado |
|---|---|
| Health Check | 200 Healthy |
| Pagina principal | 200 OK |
| API sin autenticacion | 401 Unauthorized |
| Swagger | 200 OK |
| Inicio de sesion | Exitoso |
| Clientes, productos y pedidos | Operativos |
| Pruebas automatizadas previas | 25 aprobadas |

El despliegue corresponde a un entorno academico local.
Las claves JWT y credenciales se mantienen fuera del repositorio.

