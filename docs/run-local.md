# Ejecutar HelpDeskIA localmente

## Requisitos

- .NET 10 SDK.
- SQL Server accesible desde el equipo y permisos para crear/actualizar la base de datos `HelpDeskIA`.
- La herramienta local `dotnet-ef` se restaura desde el manifiesto del repositorio.

## Configurar la conexión

HelpDeskIA no guarda cadenas de conexión en archivos versionados. Configura la variable de entorno `ConnectionStrings__DefaultConnection` en la sesión que ejecutará la aplicación. La cadena debe seleccionar una base independiente cuyo catálogo se llame exactamente `HelpDeskIA`; la aplicación rechaza otra base.

Ejemplo para SQL Server local con autenticación integrada de Windows:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=HelpDeskIA;Trusted_Connection=True;TrustServerCertificate=True"
```

Para otra instancia, cambia el servidor por el nombre configurado en tu entorno. No guardes contraseñas ni secretos en el repositorio.

## Configurar JWT

Configure emisor, audiencia y clave fuera del repositorio antes de arrancar la API:

```powershell
$env:Jwt__Issuer = "HelpDeskIA.Local"
$env:Jwt__Audience = "HelpDeskIA.Api"
$env:Jwt__SigningKey = "clave-local-temporal-de-al-menos-32-caracteres"
$env:Jwt__ExpirationMinutes = "120"
```

Use una clave larga y aleatoria en otros entornos mediante variables de entorno o secretos de plataforma. La clave nunca debe versionarse. `Jwt:ExpirationMinutes` debe ser exactamente 120.

## API REST

Con JWT configurado y un usuario registrado, las rutas disponibles son:

- `POST /api/auth/login` con formulario `Email` y `Password`; devuelve `token` y `expiresAtUtc`.
- `GET /api/tickets` con `Authorization: Bearer <token>`; devuelve solo tickets propios.
- `GET /api/tickets/{id}` con Bearer; devuelve 404 para ticket ajeno o inexistente.
- `POST /api/tickets` con Bearer y JSON `titulo`, `descripcion`, `estadoTicketId`, `prioridadTicketId`, `fechaVencimiento`; devuelve 201.

## Configurar el correo de restablecimiento

En desarrollo, HelpDeskIA omite el envío SMTP y no registra el token ni el enlace completo. Para probar SMTP fuera de desarrollo, configura las variables antes de ejecutar la aplicación:

```powershell
$env:Smtp__Host = "smtp.example.com"
$env:Smtp__Port = "587"
$env:Smtp__UserName = "usuario-externo"
$env:Smtp__Password = "contraseña-externa"
$env:Smtp__FromEmail = "helpdesk@example.com"
$env:Smtp__FromName = "HelpDeskIA"
$env:Smtp__EnableSsl = "true"
```

En producción no hay proveedor sin-op: una configuración SMTP incompleta produce un error explícito al enviar. Las variables pueden cambiarse por un secreto de plataforma o variables de entorno equivalentes.

## Restaurar, crear/actualizar esquema y ejecutar

Desde la raíz del repositorio HelpDeskIA:

```powershell
dotnet tool restore
dotnet restore
dotnet ef database update --project src\HelpDeskIA.Datos\HelpDeskIA.Datos.csproj --startup-project src\HelpDeskIA.Web\HelpDeskIA.Web.csproj
dotnet run --project src\HelpDeskIA.Web\HelpDeskIA.Web.csproj
```

La primera aplicación de la migración crea la base `HelpDeskIA` vacía y sus tablas de Identity, tickets, estados, prioridades y Data Protection. No importa usuarios ni tickets desde HelpDeskWeb. Las ejecuciones posteriores solo aplican migraciones pendientes.

Si la variable falta, el catálogo no es `HelpDeskIA` o SQL Server no está disponible, el arranque o la actualización de base de datos falla explícitamente. No se usa `EnsureCreated`.

## Sembrar roles y administrador

Desde la raíz del repositorio HelpDeskIA, configure primero la cadena SQL y ejecute:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=HelpDeskIA;Trusted_Connection=True;TrustServerCertificate=True"
dotnet run --project src\HelpDeskIA.Web\HelpDeskIA.Web.csproj -- seed:roles
dotnet run --project src\HelpDeskIA.Web\HelpDeskIA.Web.csproj -- seed:admin admin@helpdeskia.local
```

`seed:roles` crea `Usuario` y `Administrador` solo si no existen. `seed:admin` acepta el correo como argumento y solicita la contraseña de manera enmascarada; no admite la contraseña como argumento visible ni la escribe en logs.
