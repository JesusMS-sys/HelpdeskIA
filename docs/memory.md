# Memoria del proyecto

> Claude lee este archivo al inicio de cada sesión y lo actualiza al terminar cada tarea
> o cuando el usuario toma una decisión. Las entradas nuevas van arriba en cada sección.
> Formato de fecha: AAAA-MM-DD.

## Estado actual
- Spec activo: ninguno — todos los specs están terminados
- Última tarea completada: T-005 — añadir pruebas y cerrar el spec 006.
- Siguiente paso: ejecutar la aplicación con configuración externa y crear una cuenta/prueba JWT real.

## Specs
| ID | Nombre | Estado | Tareas |
|----|--------|--------|--------|
| 001 | Base y persistencia | terminado | 7/7 |
| 002 | Cuentas y roles | terminado | 6/6 |
| 003 | Interfaz y navegación | terminado | 4/4 |
| 004 | Catálogos | terminado | 5/5 |
| 005 | Tickets web | terminado | 6/6 |
| 006 | API JWT | terminado | 5/5 |

## Decisiones
<!-- Respuestas del usuario a preguntas y elecciones de diseño. Una por entrada. -->
<!-- - AAAA-MM-DD · [spec 001] Pregunta → Decisión. Motivo. -->
- 2026-11-30 · [HelpDeskIA] Proyecto destino → HelpDeskIA, no HelpDeskWeb; se conserva su plantilla MVC como capa Web.
- 2026-11-30 · [HelpDeskIA] Reglas → autorización explícita para adaptar `docs/rules.md` al dominio helpdesk y habilitar JWT Bearer en la API.
- 2026-11-30 · [HelpDeskIA] Recuperación de contraseña → envío por SMTP configurable mediante variables externas; sin credenciales en archivos versionados.
- 2026-11-30 · [HelpDeskIA] Roadmap → seis specs confirmados: base/persistencia, cuentas/roles, interfaz, catálogos, tickets web y API JWT.
- 2026-11-30 · [spec 001] Persistencia → mantener SQL Server con compatibilidad 160 mientras se confirma la versión de producción; las migraciones se aplican con herramientas EF Core y no con `EnsureCreated`.
- 2026-11-30 · [HelpDeskIA] Nueva base de datos → crear una base independiente para HelpDeskIA con esquema equivalente al de HelpDeskWeb, pero vacía, sin importar usuarios ni tickets.
- 2026-11-30 · [spec 001] Migraciones → autorización para usar `dotnet-ef` 10.x como herramienta local de desarrollo y registrarla en `docs/rules.md`; no será dependencia de ejecución. La base de HelpDeskIA será nueva y vacía, con esquema equivalente al de HelpDeskWeb.
- 2026-11-30 · [spec 001] Dependencia SQL transitoria → el usuario autorizó agregar `System.Security.Cryptography.Pkcs` 10.0.14 en HelpDeskIA.Datos para reemplazar la versión transitiva vulnerable 9.0.11.
- 2026-11-30 · [spec 001] Fecha de actualización de ticket → debe ser nullable y sin default, como en HelpDeskWeb; se actualizó el spec y el criterio de persistencia.
- 2026-11-30 · [spec 003] Privacidad → la página Privacy será accesible solo para usuarios autenticados; decisión tomada a partir del requisito aprobado de la aplicación de referencia.
- 2026-11-30 · [spec 001] Pruebas EF → el usuario autorizó agregar `HelpDeskIA.Datos.Tests` además de los dos proyectos base de T-007, sin exponer el DbContext fuera de Datos más allá de ese proyecto de pruebas.

- 2026-10-31 · [rules] Stack base → C# 14, .NET 10, aplicación web con ASP.NET Core, Bootstrap 5 en el frontend.
- 2026-10-31 · [rules] Arquitectura → patrón N capas.
- 2026-10-31 · [rules] Modelo de interfaz → ASP.NET Core MVC con vistas Razor.
- 2026-10-31 · [rules] Principios obligatorios → todo el código debe ser mantenible, idempotente y escalable (criterios concretos en rules.md §4).
- 2026-10-31 · [rules] Idioma de los nombres → mixto: el negocio en español y la mecánica técnica en inglés (tabla en rules.md §2.1). Se aplican las convenciones de mayúsculas estándar de C#.
- 2026-10-31 · [rules] Comentarios y mensajes de commit → en español.
- 2026-10-31 · [rules] Base de datos → SQL Server.
- 2026-10-31 · [rules] Acceso a datos → Entity Framework Core 10 con migraciones. El `DbContext` solo vive en la capa de datos, detrás de repositorios.
- 2026-10-31 · [rules] Nombre del proyecto → ComercioWeb.
- 2026-10-31 · [rules] Estructura de capas → Web, Negocio, Datos y Entidades. Las interfaces de repositorio viven en Negocio y las implementa Datos (rules.md §3).
- 2026-10-31 · [rules] Carpetas dentro de cada proyecto → organizadas por tipo (rules.md §3.4).
- 2026-10-31 · [rules] Framework de pruebas → xUnit.
- 2026-10-31 · [rules] Simulación en pruebas → NSubstitute.
- 2026-10-31 · [rules] Nombres en la base de datos → convención por defecto de EF Core: tablas en PascalCase plural y columnas iguales a las propiedades.
- 2026-10-31 · [rules] Claves primarias → `int` IDENTITY. Las URLs visibles usan un campo `UrlId` con un ULID; el `Id` interno no se expone. ULID con la librería `Ulid` de Cysharp, guardado como `CHAR(26)` con índice único y generado en la capa de negocio (rules.md §3.3).
- 2026-10-31 · [rules] Errores esperados → patrón Result propio en la capa de negocio. Las excepciones solo se usan para fallos inesperados, con un manejador global (rules.md §5.1).
- 2026-10-31 · [rules] Validación → Data Annotations en los ViewModels con validación en el cliente (jQuery Validation de la plantilla MVC) y reglas de negocio en los servicios mediante Result (rules.md §5.2).
- 2026-10-31 · [rules] Autenticación → ASP.NET Core Identity con cookies y vistas MVC propias.
- 2026-10-31 · [rules] Autorización → roles con permisos más permisos directos por usuario (se suman, sin denegar). Tablas propias `Permisos`, `RolPermisos` y `UsuarioPermisos`. Cada endpoint exige `[TienePermiso]` o `[AllowAnonymous]` explícito, todo está cerrado por defecto (rules.md §3.5).
- 2026-10-31 · [rules] Verificación de permisos en endpoints → doble: una prueba en el nuevo proyecto `ComercioWeb.Web.Tests` y una comprobación al arrancar en `Program.cs`, ambas con la misma clase verificadora.
- 2026-10-31 · [rules] Aplicación de cambios de permisos → se actualiza el `SecurityStamp` de los usuarios afectados y la cookie se revalida cada 5 minutos (configurable).
- 2026-10-31 · [rules] `Usuario` y `Rol` → viven en Entidades y heredan de `IdentityUser<int>` e `IdentityRole<int>` (paquete `Microsoft.Extensions.Identity.Stores`).
- 2026-10-31 · [rules] Claves de Data Protection → en SQL Server mediante EF Core, para poder escalar a varias instancias.
- 2026-10-31 · [rules] Campos comunes → auditoría y borrado lógico mediante la clase base `EntidadAuditable`, un interceptor de EF Core y un filtro global. Fechas en UTC (rules.md §3.3).
- 2026-10-31 · [rules] Logs → solo `ILogger` nativo con mensajes estructurados (rules.md §5.3).
- 2026-10-31 · [rules] Versiones → la versión de SQL Server en producción aún no está definida; se usa el nivel de compatibilidad 160 (2022). xUnit v3 (paquete `xunit.v3`), Bootstrap 5.3.x y paquetes de Microsoft en 10.x.
- 2026-10-31 · [rules] Estilo de C# → nullable activado, advertencias como errores, namespaces de archivo, constructores primarios, clases sealed, métodos de máximo 30 líneas y 4 parámetros, llaves siempre (rules.md §5.4).

## Aprendizajes
- 2026-11-30 · [T-005] Validación completa: 57 pruebas aprobadas, build/format correctos y sin paquetes vulnerables; HTTP real confirmó Home 200, login inválido 401 y tickets sin Bearer 401.
- 2026-11-30 · [T-004] API REST usa Bearer, deriva el creador desde claims y devuelve colección propia, detalle 404 seguro y creación 201.
- 2026-11-30 · [T-003] `/api/auth/login` valida Identity, aplica bloqueo y genera JWT con ID/correo/nombre/roles y expiración UTC de 120 minutos.
- 2026-11-30 · [T-002] Login y tickets REST usan DTOs separados; las entradas no aceptan creador ni número.
- 2026-11-30 · [T-001] JWT se registró con Bearer junto al esquema Identity de cookies; emisor, audiencia, clave y 120 minutos se configuran externamente.
- 2026-11-30 · [T-006] El spec 005 cerró con 48 pruebas aprobadas, build y formato correctos y ningún paquete vulnerable.
- 2026-11-30 · [T-005] Las vistas de tickets separan Mis tickets, administración, creación, edición y detalle, y el layout ya enlaza ambos roles.
- 2026-11-30 · [T-004] Tickets MVC obtiene el usuario desde Identity, filtra detalles propios y protege administración/POST con roles y antifalsificación.
- 2026-11-30 · [T-003] Los ViewModels de usuario no exponen creador ni número; los administrativos solo reciben relaciones editables y vencimiento.
- 2026-11-30 · [T-002] El repositorio de tickets usa consultas paginadas y conserva Numero/CreadorId al editar.
- 2026-11-30 · [T-001] Tickets usa número `T-AAAAMMDD-XXXX`, paginación común y un servicio que conserva creador/número durante edición.
- 2026-11-30 · [T-005] El spec 004 cerró con 33 pruebas aprobadas en la solución, build y formato correctos y sin paquetes vulnerables.
- 2026-11-30 · [T-004] Las vistas de catálogos muestran tablas, formularios, validación unobtrusive y eliminación POST confirmada; el layout activa ambos módulos para administradores.
- 2026-11-30 · [T-003] Estados y prioridades tienen controladores separados con autorización Administrador y antifalsificación en Create/Edit/Delete.
- 2026-11-30 · [T-002] Estados y prioridades tienen repositorios EF separados, consultas AsNoTracking y comprobación de uso antes de eliminar.
- 2026-11-30 · [T-001] Los catálogos usan `Result`/`Result<T>` y validan duplicados, nombres largos y referencias antes de persistir.
- 2026-11-30 · [T-004] El spec 003 cerró con 23 pruebas aprobadas en la solución, compilación y formato correctos y ningún paquete vulnerable detectado.
- 2026-11-30 · [T-003] La pantalla Error no muestra detalles técnicos ni modo desarrollo y conserva el RequestId disponible.
- 2026-11-30 · [T-002] Las vistas de Cuenta usan `_AccountLayout` mediante `_ViewStart` de su carpeta; catálogos y tickets se muestran como preparación textual sin enlaces ficticios.
- 2026-11-30 · [T-001] La vista de usuario se nombró `AreaUsuario` porque `User` es una propiedad heredada de `ControllerBase` y causaría CS0108.
- 2026-11-30 · [T-006] La solución finalizó con 18 pruebas aprobadas, compilación y formato correctos y ningún paquete vulnerable detectado.
- 2026-11-30 · [T-005] `seed:roles` se ejecutó dos veces y creó exactamente un rol `Usuario` y uno `Administrador`, confirmando idempotencia.
- 2026-11-30 · [T-004] SMTP usa `System.Net.Mail` sin paquetes externos; desarrollo usa un proveedor sin-op y producción exige configuración completa mediante variables externas.
- 2026-11-30 · [T-003] El restablecimiento usa tokens propios de Identity y reutiliza el mecanismo seguro de reset para el cambio de contraseña autenticado.
- 2026-11-30 · [T-002] El registro elimina al usuario creado si no puede asignarle el rol `Usuario`, evitando cuentas huérfanas.
- 2026-11-30 · [T-001] Identity quedó configurado con correo único, confirmación deshabilitada, contraseña fuerte y bloqueo de 5 intentos durante 15 minutos.
<!-- Cosas descubiertas al implementar que conviene recordar: errores, trucos, limitaciones. -->
- 2026-12-01 · [T-007] Las pruebas xUnit v3 de .NET 10 usan Microsoft Testing Platform; `global.json` declara el runner y los proyectos llevan las propiedades MTP requeridas. `dotnet test` ejecutó las 5 pruebas y no encontró paquetes vulnerables.
- 2026-12-01 · [T-006] Tras cambiar de directorio al repositorio, `dotnet tool restore` asegura que `dotnet ef` usa la versión local 10.0.14 y coincide con EF Core.
- 2026-11-30 · [T-002] `Microsoft.Data.SqlClient` transitivamente seleccionaba `System.Security.Cryptography.Pkcs` 9.0.11; fijar 10.0.14 en HelpDeskIA.Datos elimina las alertas de vulnerabilidades sin desactivar auditorías.

## Pendientes y dudas abiertas
<!-- Preguntas que quedaron sin resolver o deuda técnica detectada. -->
- La base local `HelpDeskIA` ya se creó y migró usando SQL Server en `localhost` y autenticación integrada; cada entorno debe configurar externamente su propia cadena con catálogo `HelpDeskIA`.
- Definir la instancia y versión de SQL Server de producción y, si es posterior a 2022, subir el nivel de compatibilidad en rules.md.
