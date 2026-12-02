# Tareas · Spec 001: Base y persistencia

Generado: 2026-11-30 · Total: 7 tareas

## T-001 · Reubicar la plantilla MVC en HelpDeskIA.Web
- Estado: [x] hecha
- Cubre: RF-1, CA-1
- Depende de: ninguna
- Archivos: `HelpDeskIA.csproj` (mover a `src/HelpDeskIA.Web/HelpDeskIA.Web.csproj`), `Program.cs` (mover), `Controllers/` (mover), `Models/` (mover), `Views/` (mover), `wwwroot/` (mover), `Properties/` (mover), `appsettings*.json` (mover conservando solo configuración segura), `HelpDeskIA.slnx` (actualizar)
- Descripción: Reorganizar únicamente los archivos fuente de la plantilla MVC dentro de la capa Web, conservar las vistas y recursos existentes e integrar su nueva ubicación en la solución. No mover ni copiar `bin`, `obj`, `.vs`, dependencias de terceros ni archivos de configuración de IDE; no alterar HelpDeskWeb.
- Hecho cuando:
  - [x] La solución reconoce la plantilla MVC desde `src/HelpDeskIA.Web` y conserva sus rutas iniciales.
  - [x] No se han trasladado archivos generados ni secretos.
  - [x] La solución compila.

## T-002 · Crear proyectos y referencias de las capas
- Estado: [x] hecha
- Cubre: RF-1, CA-1
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Negocio/HelpDeskIA.Negocio.csproj` (crear), `src/HelpDeskIA.Datos/HelpDeskIA.Datos.csproj` (crear), `src/HelpDeskIA.Entidades/HelpDeskIA.Entidades.csproj` (crear), `Directory.Build.props` (crear), `.config/dotnet-tools.json` (crear), `HelpDeskIA.slnx` (actualizar), proyectos de prueba (registrar en la tarea T-007)
- Descripción: Crear los proyectos productivos de Negocio, Datos y Entidades y configurar las referencias permitidas por `docs/rules.md`, nullable y advertencias como errores. Añadir únicamente los paquetes aprobados para el acceso SQL Server, Identity y Data Protection, y registrar `dotnet-ef` 10.x como herramienta local reproducible.
- Hecho cuando:
  - [x] La solución contiene las cuatro capas y no existe ninguna referencia circular ni no autorizada.
  - [x] Las versiones de paquetes EF Core/Identity están alineadas con .NET 10 y `dotnet tool restore` resuelve la herramienta local.
  - [x] Cada proyecto compila sin advertencias nuevas.

## T-003 · Modelar Identity y las entidades del helpdesk
- Estado: [x] hecha
- Cubre: RF-2, RF-3, RF-4, CA-2, CA-3
- Depende de: T-002
- Archivos: `src/HelpDeskIA.Entidades/Usuario.cs` (crear), `Rol.cs` (crear), `Ticket.cs` (crear), `EstadoTicket.cs` (crear), `PrioridadTicket.cs` (crear), `src/HelpDeskIA.Entidades/HelpDeskIA.Entidades.csproj` (actualizar referencias)
- Descripción: Definir `Usuario : IdentityUser<int>`, `Rol : IdentityRole<int>` y las entidades de tickets y catálogos con las propiedades y navegaciones opcionales establecidas por el spec. Usar nombres de dominio en español y dejar los detalles de persistencia a Fluent API.
- Hecho cuando:
  - [x] Usuario y rol heredan las clases Identity con claves `int` y usuario incluye nombre completo y fechas UTC.
  - [x] Ticket, estado y prioridad exponen los campos y relaciones opcionales requeridos.
  - [x] El proyecto de Entidades compila sin dependencias de EF Core.

## T-004 · Configurar el contexto y las restricciones relacionales
- Estado: [x] hecha
- Cubre: RF-5, RF-6, CA-3, CA-4, CA-5, CA-6
- Depende de: T-003
- Archivos: `src/HelpDeskIA.Datos/HelpDeskIADbContext.cs` (crear), `src/HelpDeskIA.Datos/Configurations/UsuarioConfiguration.cs` (crear), `TicketConfiguration.cs` (crear), `EstadoTicketConfiguration.cs` (crear), `PrioridadTicketConfiguration.cs` (crear)
- Descripción: Crear el contexto derivado de `IdentityDbContext<Usuario, Rol, int>`, exponer los conjuntos del dominio y configurar índices únicos, valores UTC por defecto y relaciones opcionales con borrado restringido. Mantener el acceso a EF Core exclusivamente en Datos.
- Hecho cuando:
  - [x] El modelo incluye tablas de Identity, tickets, estados y prioridades.
  - [x] Los índices únicos cubren número de ticket y nombre de cada catálogo.
  - [x] Las seis relaciones de ticket a usuario/estado/prioridad son opcionales y usan borrado restringido.
  - [x] Las fechas de creación de usuario/ticket/catálogos y las de actualización de usuario/catálogos usan `GETUTCDATE()`; `Ticket.FechaActualizacion` es nullable y no tiene default.

## T-005 · Registrar SQL Server e Identity Data Protection
- Estado: [x] hecha
- Cubre: RF-5, RF-7, CA-7
- Depende de: T-004
- Archivos: `src/HelpDeskIA.Datos/DependencyInjection.cs` (crear), `src/HelpDeskIA.Web/Program.cs` (actualizar), `src/HelpDeskIA.Web/appsettings.json` (actualizar solo con valores de ejemplo seguros)
- Descripción: Registrar el contexto con SQL Server, persistencia de Identity y llaves de Data Protection en la base HelpDeskIA. Leer la cadena `ConnectionStrings:DefaultConnection` desde configuración externa y fallar explícitamente si falta; no incluir credenciales reales ni apuntar a la base de HelpDeskWeb.
- Hecho cuando:
  - [x] La aplicación valida que la conexión externa use el catálogo independiente `HelpDeskIA`.
  - [x] Las llaves de Data Protection se almacenan en SQL Server a través del contexto.
  - [x] Ningún secreto real queda en archivos versionados y la aplicación explica claramente la configuración faltante.

## T-006 · Generar la migración inicial y documentar la creación de la base
- Estado: [x] hecha
- Cubre: RF-8, CA-2, CA-3, CA-8
- Depende de: T-005
- Archivos: `src/HelpDeskIA.Web/HelpDeskIA.Web.csproj` (actualizar con EF Design para herramientas), `src/HelpDeskIA.Datos/Migrations/` (generar), `src/HelpDeskIA.Datos/HelpDeskIADbContextModelSnapshot.cs` (generar), `docs/run-local.md` (crear)
- Descripción: Generar la migración inicial con `dotnet-ef` para Identity y el dominio. Documentar cómo configurar externamente la conexión SQL Server y aplicar migraciones para que EF Core cree una base HelpDeskIA vacía; no copiar migraciones de HelpDeskWeb ni usar `EnsureCreated`.
- Hecho cuando:
  - [x] La migración representa el modelo final y se genera desde el contexto de HelpDeskIA.
  - [x] Aplicar migraciones con conexión válida crea el esquema en la base `HelpDeskIA` sin importar datos existentes.
  - [x] La guía incluye los comandos de restauración, migración y ejecución, y deja claro que la conexión se configura fuera del repositorio.

## T-007 · Crear proyectos de pruebas y validar el esquema
- Estado: [x] hecha
- Cubre: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8
- Depende de: T-004, T-005, T-006
- Archivos: `tests/HelpDeskIA.Negocio.Tests/HelpDeskIA.Negocio.Tests.csproj` (crear), `tests/HelpDeskIA.Web.Tests/HelpDeskIA.Web.Tests.csproj` (crear), `tests/HelpDeskIA.Datos.Tests/HelpDeskIA.Datos.Tests.csproj` (crear por autorización), pruebas xUnit v3 para el modelo y la configuración EF (crear), `HelpDeskIA.slnx` (actualizar)
- Descripción: Crear los proyectos de pruebas xUnit v3 requeridos, referenciarlos a los proyectos autorizados y añadir pruebas deterministas del modelo EF para unicidad, valores por defecto y comportamiento de borrado restringido. Ejecutar validación de build, descubrimiento y pruebas por los entry points de HelpDeskIA.
- Hecho cuando:
  - [x] Los proyectos de pruebas están registrados en la solución y sus referencias respetan las reglas.
  - [x] Las pruebas verifican índices únicos, defaults UTC y relaciones `Restrict` sin requerir copiar datos ni acceder a HelpDeskWeb.
  - [x] `dotnet build`, `dotnet test` y `dotnet format --verify-no-changes` pasan.
  - [x] La base local ya fue creada y migrada; no quedó pendiente una configuración para declarar su existencia en este entorno.
