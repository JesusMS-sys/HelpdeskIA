# Spec 001: Base y persistencia

- Estado: terminado
- Depende de: ninguno

## 1. Objetivo
Establecer las capas de HelpDeskIA y persistir usuarios, tickets, estados y prioridades en SQL Server mediante EF Core e Identity. La base permite construir las cuentas, los catálogos, los flujos de tickets y la API sobre un modelo coherente y migrable.

## 2. Alcance
### Incluye
- Reorganizar la plantilla MVC existente en los proyectos Web, Negocio, Datos y Entidades de HelpDeskIA, respetando las dependencias permitidas y conservando el trabajo de la plantilla.
- Crear la estructura de pruebas xUnit v3 prevista por las reglas del proyecto.
- Definir las entidades de Identity y del dominio de tickets y sus configuraciones EF Core, manteniendo el acceso al contexto limitado a la capa de Datos.
- Configurar SQL Server, persistencia de Identity y claves de Data Protection, además de las migraciones iniciales coherentes con el modelo.

### No incluye
- Registro, login, logout, recuperación de contraseñas, asignación/siembra de roles ni creación de administradores; corresponde al spec 002.
- Páginas MVC, administración de catálogos o flujos web de tickets; corresponden a los specs 003, 004 y 005.
- Endpoints de API, emisión de JWT o DTOs; corresponden al spec 006.
- Siembra de estados o prioridades, ya que el alcance aprobado no define datos iniciales para esos catálogos.

## 3. Usuarios y roles
- **Administrador**: rol de aplicación reservado para las operaciones administrativas que implementarán los specs posteriores.
- **Usuario**: rol de aplicación para las operaciones propias de usuario que implementarán los specs posteriores.
- Este spec define las entidades y la persistencia de Identity; no habilita todavía flujos de autenticación ni políticas de autorización.

## 4. Requisitos funcionales
- **RF-1** La solución debe organizar el proyecto existente en `HelpDeskIA.Web`, `HelpDeskIA.Negocio`, `HelpDeskIA.Datos` y `HelpDeskIA.Entidades`, con las referencias entre capas definidas en `docs/rules.md`, y mantener los proyectos de pruebas previstos allí.
- **RF-2** El modelo de Identity debe incluir `Usuario : IdentityUser<int>` con `NombreCompleto`, `FechaCreacion` y `FechaActualizacion` (equivalentes de `FullName`, `CreatedAt` y `UpdatedAt` del requerimiento), y `Rol : IdentityRole<int>`. Los roles de aplicación se nombran `Administrador` y `Usuario`.
- **RF-3** La entidad `Ticket` debe incluir identificador, número único, título, descripción, estado y prioridad opcionales, fechas de creación, actualización, resolución, cierre y vencimiento, y los vínculos opcionales de creador, asignado, persona que resolvió y persona que cerró.
- **RF-4** Las entidades `EstadoTicket` y `PrioridadTicket` deben incluir identificador, nombre único y fechas de creación y actualización.
- **RF-5** El contexto de Datos debe extender `IdentityDbContext<Usuario, Rol, int>`, incluir los conjuntos de tickets y catálogos, mantener la persistencia de Identity y exponer el almacenamiento de claves de Data Protection en SQL Server.
- **RF-6** La configuración EF Core debe aplicar fechas UTC por defecto con `GETUTCDATE()` a las fechas de creación y actualización de usuarios y catálogos, y a la fecha de creación de tickets. `Ticket.FechaActualizacion` es nullable y no tiene default, igual que en HelpDeskWeb. También se requieren índices únicos para el número del ticket y el nombre de cada catálogo, y borrado restringido en las relaciones de ticket con usuarios, estados y prioridades.
- **RF-7** La aplicación debe obtener la conexión SQL Server y demás valores sensibles de configuración externa, sin guardar secretos reales en el repositorio. La conexión de HelpDeskIA debe apuntar a una base independiente llamada `HelpDeskIA`, no a la base usada por HelpDeskWeb.
- **RF-8** Las migraciones EF Core versionadas deben crear el esquema final de Identity y del dominio en una base HelpDeskIA vacía, sin importar usuarios ni tickets de HelpDeskWeb; no se debe sustituir el sistema de migraciones por `EnsureCreated`.

## 5. Requisitos no funcionales
- **RNF-1** Todas las fechas persistidas por el dominio deben representar UTC y usar los nombres de negocio en español definidos por las convenciones de HelpDeskIA.
- **RNF-2** Las operaciones de acceso a datos serán asíncronas y admitirán `CancellationToken`, de acuerdo con las reglas del proyecto.
- **RNF-3** La configuración, el código y los logs no deben contener contraseñas, claves JWT ni credenciales de SQL Server o SMTP.
- **RNF-4** La solución y sus proyectos deben compilar con nullable habilitado y las advertencias como errores, y las migraciones deben poder aplicarse de forma repetible.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| `Usuario` | Propiedades de Identity | tipos de Identity | Hereda `IdentityUser<int>`; conserva sus campos estándar. |
| `Usuario` | `NombreCompleto` | texto | Nombre completo del usuario; corresponde a `FullName` en el requerimiento. |
| `Usuario` | `FechaCreacion`, `FechaActualizacion` | fecha/hora UTC | Fechas de creación y actualización; corresponden a `CreatedAt` y `UpdatedAt`. |
| `Rol` | Propiedades de Identity | tipos de Identity | Hereda `IdentityRole<int>`. |
| `Ticket` | `Id` | `int` | Clave primaria identity. |
| `Ticket` | `Numero` | texto | Obligatorio y único; formato/generación se concreta en el spec 005. |
| `Ticket` | `Titulo`, `Descripcion` | texto | Obligatorios. |
| `Ticket` | `EstadoTicketId`, `PrioridadTicketId` | `int?` | Relaciones opcionales. |
| `Ticket` | `FechaCreacion` | fecha/hora UTC | Requerida, con valor UTC por defecto en SQL Server. |
| `Ticket` | `FechaActualizacion` | fecha/hora UTC opcional | Nula hasta que el ticket se actualice; sin default SQL. |
| `Ticket` | `FechaResolucion`, `FechaCierre`, `FechaVencimiento` | fecha/hora UTC opcional | Fechas opcionales del ciclo de vida. |
| `Ticket` | `CreadorId`, `AsignadoId`, `ResueltoPorId`, `CerradoPorId` | `int?` | Cuatro relaciones opcionales a `Usuario`, con navegación correspondiente. |
| `EstadoTicket` | `Id` | `int` | Clave primaria identity. |
| `EstadoTicket` | `Nombre` | texto | Obligatorio y único. |
| `EstadoTicket` | `FechaCreacion`, `FechaActualizacion` | fecha/hora UTC | Requeridas, con valor UTC por defecto en SQL Server. |
| `PrioridadTicket` | `Id` | `int` | Clave primaria identity. |
| `PrioridadTicket` | `Nombre` | texto | Obligatorio y único. |
| `PrioridadTicket` | `FechaCreacion`, `FechaActualizacion` | fecha/hora UTC | Requeridas, con valor UTC por defecto en SQL Server. |

## 7. Interfaces
- Proyectos de solución: `HelpDeskIA.Web`, `HelpDeskIA.Negocio`, `HelpDeskIA.Datos`, `HelpDeskIA.Entidades`, `HelpDeskIA.Negocio.Tests` y `HelpDeskIA.Web.Tests`.
- Contexto de persistencia en Datos con `DbSet<Ticket>`, `DbSet<EstadoTicket>` y `DbSet<PrioridadTicket>`, junto con el almacenamiento Identity y Data Protection.
- Migraciones EF Core en Datos; la aplicación del esquema se realiza con las herramientas de EF Core, no con `EnsureCreated`.
- No se agregan rutas HTTP ni pantallas en este spec.

## 8. Criterios de aceptación
- **CA-1** Dada la plantilla MVC existente, cuando se completa la reorganización, entonces la solución contiene las cuatro capas aprobadas, conserva la aplicación Web y respeta el grafo de referencias permitido.
- **CA-2** Dado el modelo de Identity, cuando se genera y aplica la migración inicial, entonces se crean las tablas de Identity para `Usuario` y `Rol` con claves `int` y campos de perfil requeridos.
- **CA-3** Dado el modelo de dominio, cuando se inspecciona el esquema generado, entonces existen tickets, estados y prioridades con los campos y relaciones opcionales indicados.
- **CA-4** Dado un número de ticket o nombre de catálogo ya existente, cuando se intenta persistir otro registro con el mismo valor, entonces la restricción única de SQL Server impide el duplicado.
- **CA-5** Dado un ticket vinculado a un usuario, estado o prioridad, cuando se intenta eliminar la entidad relacionada, entonces la relación restringida impide el borrado en cascada del ticket.
- **CA-6** Dada una inserción de usuario, ticket o catálogo sin fechas de creación explícitas, cuando SQL Server aplica los valores por defecto, entonces `FechaCreacion` (y `FechaActualizacion` de usuario/catálogos) usa `GETUTCDATE()`; la fecha de actualización del ticket permanece nula.
- **CA-7** Dada la configuración de despliegue, cuando la aplicación se conecta a SQL Server, entonces usa una base independiente `HelpDeskIA`, obtiene la cadena de configuración externa y almacena las claves de Data Protection en SQL Server sin secretos versionados.
- **CA-8** Dada una base `HelpDeskIA` inexistente o vacía, cuando se aplican las migraciones EF Core, entonces se crea el esquema completo sin importar datos de HelpDeskWeb ni usar `EnsureCreated`, y la solución compila con sus pruebas.

## 9. Casos límite y errores
- Un número de ticket o nombre duplicado debe producir un conflicto de persistencia reconocible por la capa de negocio; no se debe ocultar la violación de unicidad.
- La eliminación de usuarios, estados o prioridades referenciados debe respetar el borrado restringido y no eliminar tickets relacionados.
- Las propiedades opcionales del ticket pueden permanecer nulas sin impedir su creación.
- Si falta o es inválida la configuración SQL necesaria, el error de inicio/conexión debe quedar explícito y no convertirse en una conexión de éxito simulada.
- Las migraciones no deben borrar ni recrear datos existentes al pasar del esquema previo al modelo final.

## 10. Preguntas abiertas
- La versión de SQL Server de producción aún no está definida; se conserva el nivel de compatibilidad 160 (SQL Server 2022) de las reglas hasta que se confirme otra versión.
