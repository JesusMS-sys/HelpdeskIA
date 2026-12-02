# Tareas · Spec 006: API JWT

Generado: 2026-11-30 · Total: 5 tareas

## T-001 · Configurar autenticación JWT junto a cookies MVC
- Estado: [x] hecha
- Cubre: RF-1, RF-4, RNF-1, RNF-2, CA-1
- Depende de: ninguna
- Archivos: `src/HelpDeskIA.Web/Program.cs` (actualizar), `src/HelpDeskIA.Web/appsettings.json` (actualizar solo con estructura segura), `docs/run-local.md` (actualizar)
- Descripción: Registrar el paquete JWT Bearer aprobado en Web, definir esquemas cookie/JWT y una política predeterminada que preserve MVC y proteja los controladores API. Leer emisor, audiencia y clave desde variables externas y fijar expiración de 120 minutos.
- Hecho cuando:
  - [x] JWT valida firma, emisor, audiencia y expiración.
  - [x] Cookies MVC siguen funcionando y no son reemplazadas por JWT.
  - [x] No existen claves, cadenas o secretos JWT reales en el repositorio.

## T-002 · Crear DTOs de autenticación y tickets
- Estado: [x] hecha
- Cubre: RF-2, RF-8, RF-9, RNF-3, RNF-5, CA-7, CA-8
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Web/Dtos/Auth/LoginRequestDto.cs` (crear), `LoginResponseDto.cs` (crear), `Tickets/CreateTicketRequestDto.cs` (crear), `TicketResponseDto.cs` (crear)
- Descripción: Crear DTOs separados de entrada y salida con validaciones formales, nombres JSON consistentes y representación segura de estado/prioridad sin entidades ni Identity.
- Hecho cuando:
  - [x] Login recibe Email/Password como formulario.
  - [x] TicketResponse contiene solo propiedades aprobadas.
  - [x] CreateTicketRequest no acepta creador ni número.

## T-003 · Implementar login REST y emisión JWT
- Estado: [x] hecha
- Cubre: RF-2, RF-3, RF-4, RNF-4, RNF-5, CA-2, CA-3
- Depende de: T-001, T-002
- Archivos: `src/HelpDeskIA.Web/Controllers/AuthController.cs` (crear), `src/HelpDeskIA.Web/Services/JwtTokenService.cs` (crear), `src/HelpDeskIA.Web/DependencyInjection.cs` (actualizar)
- Descripción: Validar UserManager/SignInManager, aplicar bloqueo de Identity, ocultar fallos de credenciales y generar claims con ID, correo, nombre y roles. Retornar token y fecha UTC con 120 minutos.
- Hecho cuando:
  - [x] Login válido retorna 200 con token y expiración.
  - [x] Credenciales inválidas o bloqueadas responden genéricamente.
  - [x] El token no se registra ni contiene propiedades innecesarias.

## T-004 · Implementar endpoints REST de tickets propios
- Estado: [x] hecha
- Cubre: RF-5, RF-6, RF-7, RF-8, RF-9, RNF-3, RNF-5, CA-4, CA-5, CA-6, CA-7, CA-8
- Depende de: T-002, T-003
- Archivos: `src/HelpDeskIA.Web/Controllers/ApiTicketsController.cs` (crear), `src/HelpDeskIA.Web/Dtos/Tickets/TicketResponseDto.cs` (actualizar), `src/HelpDeskIA.Web/Program.cs` (registrar controlador API)
- Descripción: Crear los endpoints GET colección, GET por ID y POST protegidos por JWT. Resolver el ID del usuario desde claims, filtrar/crear mediante TicketService y retornar 404 sin distinguir ticket ajeno.
- Hecho cuando:
  - [x] Todos los endpoints exigen JWT válido.
  - [x] GET lista solo tickets propios ordenados descendente.
  - [x] GET ajeno/inexistente devuelve 404 y POST devuelve 201/Location.

## T-005 · Añadir pruebas y cerrar el spec
- Estado: [x] hecha
- Cubre: todas las RF y CA aplicables
- Depende de: T-001, T-002, T-003, T-004
- Archivos: `tests/HelpDeskIA.Web.Tests/ApiTicketsControllerTests.cs` (crear), `tests/HelpDeskIA.Web.Tests/ApiDtoTests.cs` (crear), `tests/HelpDeskIA.Web.Tests/JwtConfigurationTests.cs` (crear), `tests/HelpDeskIA.Web.Tests/JwtTokenServiceTests.cs` (crear)
- Descripción: Crear pruebas MTP para configuración JWT, login genérico, propiedad de tickets, DTO seguro y respuestas HTTP. Ejecutar build, tests, formato y auditoría antes de cerrar el proyecto.
- Hecho cuando:
  - [x] Las pruebas cubren JWT, Bearer, DTO seguro y autenticación del controlador API.
  - [x] `dotnet build`, `dotnet test` y `dotnet format --verify-no-changes` pasan.
  - [x] El spec y el roadmap quedan terminados y se documentan las pruebas HTTP autenticadas pendientes.
