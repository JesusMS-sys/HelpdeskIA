# Tareas · Spec 003: Interfaz y navegación

Generado: 2026-11-30 · Total: 4 tareas

## T-001 · Crear las páginas protegidas de Home
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RNF-1, CA-1, CA-2, CA-3
- Depende de: ninguna
- Archivos: `src/HelpDeskIA.Web/Controllers/HomeController.cs` (actualizar), `src/HelpDeskIA.Web/Views/Home/Index.cshtml` (actualizar), `Privacy.cshtml` (actualizar), `src/HelpDeskIA.Web/Views/Home/Admin.cshtml` (crear), `AreaUsuario.cshtml` (crear)
- Descripción: Reemplazar el contenido de plantilla por una bienvenida HelpDeskIA, proteger Privacy con `[Authorize]`, y añadir acciones `Admin` y `AreaUsuario` protegidas por sus roles exactos.
- Hecho cuando:
  - [x] Index queda como ruta de bienvenida predeterminada.
  - [x] Privacy requiere autenticación y Admin/AreaUsuario requieren sus roles.
  - [x] Las vistas no exponen información técnica ni datos reales.

## T-002 · Adaptar el layout general y crear el layout de cuentas
- Estado: [x] hecha
- Cubre: RF-4, RF-5, RF-6, RF-8, RNF-2, RNF-3, RNF-4, CA-4, CA-5
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Web/Views/Shared/_Layout.cshtml` (actualizar), `_AccountLayout.cshtml` (crear), `src/HelpDeskIA.Web/Views/Cuenta/*.cshtml` (actualizar para layout de cuenta), `src/HelpDeskIA.Web/wwwroot/css/site.css` (actualizar), `src/HelpDeskIA.Web/wwwroot/css/account.css` (crear)
- Descripción: Añadir navegación por sesión y rol, enlaces futuros a catálogos/tickets solo para los roles correspondientes y pie de página adaptable. Configurar las vistas de cuenta con `_AccountLayout` y estilos accesibles propios.
- Hecho cuando:
  - [x] Anónimos ven login/register y no ven áreas protegidas.
  - [x] Usuarios ven “Mi área” y administradores ven navegación de administración preparada.
  - [x] El layout de cuenta evita duplicar estilos y conserva validación/client scripts.

## T-003 · Completar la pantalla de error y estilos responsivos
- Estado: [x] hecha
- Cubre: RF-7, RF-8, RNF-3, CA-6
- Depende de: T-002
- Archivos: `src/HelpDeskIA.Web/Views/Shared/Error.cshtml` (actualizar), `src/HelpDeskIA.Web/Views/Home/Privacy.cshtml` (ajustar si es necesario), `src/HelpDeskIA.Web/wwwroot/css/site.css` (actualizar), `src/HelpDeskIA.Web/wwwroot/css/account.css` (actualizar)
- Descripción: Simplificar la pantalla de error para mostrar el identificador de solicitud sin detalles técnicos y verificar foco, contraste y dimensiones adaptables con Bootstrap 5 y los recursos locales.
- Hecho cuando:
  - [x] Error muestra el RequestId disponible y no muestra stack traces ni detalles internos.
  - [x] Foco, navegación y formularios conservan tratamiento adaptable y accesible.

## T-004 · Añadir pruebas y cerrar el spec
- Estado: [x] hecha
- Cubre: todas las RF y CA aplicables
- Depende de: T-001, T-002, T-003
- Archivos: `tests/HelpDeskIA.Web.Tests/HomeNavigationTests.cs` (crear), `tests/HelpDeskIA.Web.Tests/ErrorViewModelTests.cs` (crear)
- Descripción: Añadir pruebas MTP para protección de Privacy/Admin/AreaUsuario, navegación por rol y manejo seguro del RequestId. Ejecutar build, test, formato y auditoría de paquetes.
- Hecho cuando:
  - [x] Las pruebas cubren sesión anónima, usuario, administrador y RequestId.
  - [x] `dotnet build`, `dotnet test` y `dotnet format --verify-no-changes` pasan.
  - [x] El spec cambia a terminado y la memoria registra la siguiente tarea disponible.
