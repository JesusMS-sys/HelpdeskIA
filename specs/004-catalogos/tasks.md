# Tareas · Spec 004: Catálogos

Generado: 2026-11-30 · Total: 5 tareas

## T-001 · Crear servicios y repositorios de catálogos
- Estado: [x] hecha
- Cubre: RF-3, RF-5, RF-6, RF-8, RNF-1, RNF-2, RNF-3, RNF-4, CA-3, CA-6
- Depende de: ninguna
- Archivos: `src/HelpDeskIA.Negocio/Interfaces/Repositories/IEstadoTicketRepository.cs` (crear), `IPrioridadTicketRepository.cs` (crear), `Interfaces/Services/ICatalogoTicketsService.cs` (crear), `Common/Result.cs` (crear), `Common/ResultT.cs` (crear), `Services/CatalogoTicketsService.cs` (crear), `DependencyInjection.cs` (crear)
- Descripción: Definir repositorios separados y un servicio de catálogos que valide nombres, unicidad, creación, edición y eliminación con borrado restringido. Devolver resultados esperados sin exponer entidades ni EF fuera de Datos.
- Hecho cuando:
  - [x] Estado y prioridad tienen operaciones asíncronas por nombre e identificador.
  - [x] Nombres vacíos, duplicados y referencias existentes producen errores controlados.
  - [x] `FechaActualizacion` cambia al editar y las entidades no salen de vistas.

## T-002 · Implementar repositorios EF de estados y prioridades
- Estado: [x] hecha
- Cubre: RF-2, RF-3, RF-5, RNF-1, RNF-2, RNF-3, CA-3, CA-4, CA-6
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Datos/Repositories/EstadoTicketRepository.cs` (crear), `PrioridadTicketRepository.cs` (crear), `DependencyInjection.cs` (actualizar)
- Descripción: Consultar y persistir los catálogos mediante `HelpDeskIADbContext`, respetando índices únicos y borrado restringido. Detectar nombres duplicados y referencias existentes sin ocultar errores inesperados.
- Hecho cuando:
  - [x] Las consultas usan solo columnas necesarias y cancelación.
  - [x] Create/Edit/Delete funcionan con EF Core y no usan cascadas.
  - [x] Un índice único o una relación existente se traduce en errores reconocibles.

## T-003 · Crear controladores y ViewModels de catálogos
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-7, RF-8, RNF-4, RNF-5, CA-1, CA-2, CA-5, CA-7
- Depende de: T-002
- Archivos: `src/HelpDeskIA.Web/ViewModels/Catalogos/EstadoTicketViewModels.cs` (crear), `PrioridadTicketViewModels.cs` (crear), `Controllers/EstadosTicketController.cs` (crear), `PrioridadesTicketController.cs` (crear)
- Descripción: Implementar Index, Create, Edit y Delete POST protegidos por `[Authorize(Roles = "Administrador")]`. Convertir entidades en ViewModels y presentar errores de negocio en ModelState.
- Hecho cuando:
  - [x] Ambos controladores exponen las cuatro acciones solicitadas.
  - [x] POST de eliminación exige antifalsificación y confirmación en la vista.
  - [x] Solo administradores pueden entrar y las entidades no aparecen en vistas.

## T-004 · Crear las vistas Razor administrativas de catálogos
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-4, RF-7, CA-1, CA-5
- Depende de: T-003
- Archivos: `src/HelpDeskIA.Web/Views/EstadosTicket/` (crear Index/Create/Edit), `PrioridadesTicket/` (crear Index/Create/Edit), `src/HelpDeskIA.Web/Views/Shared/_ValidationScriptsPartial.cshtml` (reutilizar), `_Layout.cshtml` (activar enlaces)
- Descripción: Crear tablas y formularios claros con nombres y fechas, enlaces de crear/editar/eliminar y confirmación JavaScript o confirmación de interfaz. Cargar validación unobtrusive sin librerías nuevas.
- Hecho cuando:
  - [x] Index, Create y Edit están disponibles y muestran validaciones.
  - [x] Delete se presenta como POST antifalsificado y confirmación clara.
  - [x] El layout enlaza catálogos solo para administradores.

## T-005 · Añadir pruebas y cerrar el spec
- Estado: [x] hecha
- Cubre: todas las RF y CA aplicables
- Depende de: T-001, T-002, T-003, T-004
- Archivos: `tests/HelpDeskIA.Negocio.Tests/CatalogoTicketsServiceTests.cs` (crear), `tests/HelpDeskIA.Web.Tests/CatalogControllersAuthorizationTests.cs` (crear), `tests/HelpDeskIA.Datos.Tests/` (pruebas del modelo existentes)
- Descripción: Crear pruebas MTP deterministas de validación, duplicados, actualización y autorización de catálogos. Ejecutar build, tests, formato y auditoría de paquetes antes de cerrar el spec.
- Hecho cuando:
  - [x] Las pruebas cubren nombres, unicidad, restricciones y autorizaciones.
  - [x] `dotnet build`, `dotnet test` y `dotnet format --verify-no-changes` pasan.
  - [x] El spec cambia a terminado y la memoria registra el próximo spec.
