# Tareas · Spec 005: Tickets web

Generado: 2026-11-30 · Total: 6 tareas

## T-001 · Crear contratos de repositorio y servicio de tickets
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-5, RF-6, RF-8, RNF-1, RNF-2, RNF-4, CA-1, CA-2, CA-3, CA-8
- Depende de: ninguna
- Archivos: `src/HelpDeskIA.Negocio/Interfaces/Repositories/ITicketRepository.cs` (crear), `Interfaces/Services/ITicketService.cs` (crear), `Services/TicketService.cs` (crear), `Common/TicketNumberGenerator.cs` (crear), `DependencyInjection.cs` (actualizar)
- Descripción: Definir operaciones asíncronas y paginadas, filtros por creador, detalle protegido y CRUD administrativo. Extraer generación de números `T-AAAAMMDD-XXXX` y reintentos ante colisiones.
- Hecho cuando:
  - [x] Las consultas de usuario filtran por CreadorId y ordenan descendente.
  - [x] El creador se recibe como parámetro de sesión y nunca como campo de formulario.
  - [x] El generador crea números legibles y repite ante duplicados.

## T-002 · Implementar persistencia EF de tickets
- Estado: [x] hecha
- Cubre: RF-1, RF-3, RF-4, RF-5, RF-6, RF-7, RNF-1, RNF-2, RNF-3, CA-1, CA-3, CA-4, CA-6, CA-7, CA-8
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Datos/Repositories/TicketRepository.cs` (crear), `DependencyInjection.cs` (actualizar)
- Descripción: Implementar consultas, includes mínimos, creación, edición, eliminación y paginación mediante EF Core. Reintentar colisiones únicas y aplicar borrado restringido sin cambiar relaciones no editables.
- Hecho cuando:
  - [x] Mis tickets filtra por usuario y Details rechaza propiedad ajena.
  - [x] Edit conserva Numero, CreadorId y datos no enviados por el formulario.
  - [x] Delete usa POST en MVC y persiste solo por el repositorio.

## T-003 · Crear ViewModels y validaciones de tickets
- Estado: [x] hecha
- Cubre: RF-2, RF-5, RF-6, RF-9, RNF-5, CA-2, CA-5, CA-6
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Web/ViewModels/Tickets/CreateUserTicketViewModel.cs` (crear), `CreateAdminTicketViewModel.cs` (crear), `EditTicketViewModel.cs` (crear), `TicketViewModel.cs` (crear), `TicketIndexViewModel.cs` (crear)
- Descripción: Crear modelos separados para usuario, administrador y presentación. Validar título/descripción obligatorios, tamaños razonables y fechas opcionales sin exponer entidades ni CreadorId editable.
- Hecho cuando:
  - [x] El ViewModel de usuario no contiene creador ni número.
  - [x] El ViewModel administrativo contiene catálogos/asignado/vencimiento únicamente.
  - [x] Las vistas reciben datos preparados y no entidades Identity.

## T-004 · Crear controladores MVC de tickets
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-5, RF-6, RF-7, RF-9, RNF-2, RNF-5, CA-1, CA-3, CA-4, CA-5, CA-6, CA-7
- Depende de: T-002, T-003
- Archivos: `src/HelpDeskIA.Web/Controllers/TicketsController.cs` (crear)
- Descripción: Implementar MisTickets, Create, Details, Index administrativa, Create administrativa, Edit y Delete POST. Obtener el usuario y roles de HttpContext/Claims; rechazar detalles o edición ajena.
- Hecho cuando:
  - [x] Usuario solo accede a sus acciones propias y admin accede a administración.
  - [x] Todos los POST usan antifalsificación y validan ModelState.
  - [x] Los errores de negocio se presentan en la vista o NotFound según corresponda.

## T-005 · Crear vistas Razor de tickets
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-5, RF-6, RF-7, RNF-5, CA-1, CA-4, CA-7
- Depende de: T-004
- Archivos: `src/HelpDeskIA.Web/Views/Tickets/` (crear MisTickets, Index, Create, Edit, Details), `src/HelpDeskIA.Web/Views/Shared/_ValidationScriptsPartial.cshtml` (reutilizar), `_Layout.cshtml` (activar enlaces)
- Descripción: Crear tablas y formularios claros para usuario y administrador, botones diferenciados y confirmación de eliminación. Mostrar detalles completos sin exponer IDs internos innecesarios.
- Hecho cuando:
  - [x] Mis tickets muestra número, título, estado, prioridad y fecha paginados.
  - [x] Details presenta resolución/cierre/asignación/creador/vencimiento.
  - [x] Layout enlaza Mis tickets a usuarios y administración a administradores.

## T-006 · Añadir pruebas y cerrar el spec
- Estado: [x] hecha
- Cubre: todas las RF y CA aplicables
- Depende de: T-001, T-002, T-003, T-004, T-005
- Archivos: `tests/HelpDeskIA.Negocio.Tests/TicketServiceTests.cs` (crear), `tests/HelpDeskIA.Negocio.Tests/TicketNumberGeneratorTests.cs` (crear), `tests/HelpDeskIA.Web.Tests/TicketControllerAuthorizationTests.cs` (crear), `tests/HelpDeskIA.Web.Tests/TicketViewModelTests.cs` (crear)
- Descripción: Crear pruebas MTP de propiedad, número único, filtro de usuario, autorización, edición conservadora y eliminación POST. Ejecutar build, tests, formato y auditoría antes de cerrar el spec.
- Hecho cuando:
  - [x] Las pruebas cubren usuario ajeno, administrador, colisiones y campos conservados.
  - [x] `dotnet build`, `dotnet test` y `dotnet format --verify-no-changes` pasan.
  - [x] El spec cambia a terminado y la memoria registra el próximo spec.
