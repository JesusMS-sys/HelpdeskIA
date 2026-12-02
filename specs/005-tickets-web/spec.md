# Spec 005: Tickets web

- Estado: terminado
- Depende de: 003-interfaz-y-navegacion, 004-catalogos

## 1. Objetivo
Permitir a cada usuario crear y consultar únicamente sus propios tickets, y a los administradores listar, crear, editar y eliminar tickets mediante MVC. El flujo conserva el creador de la sesión, números únicos legibles y operaciones protegidas por propiedad y rol.

## 2. Alcance
### Incluye
- Crear interfaces de repositorio y servicios de tickets.
- Generar números únicos con formato `T-AAAAMMDD-XXXX`, evitando colisiones mediante reintentos y única de base de datos.
- Permitir a usuarios autenticados listar “Mis tickets”, crear tickets básicos y ver detalles propios.
- Permitir a administradores listar todos los tickets, crear con estado/prioridad/asignado/vencimiento, editar y eliminar.
- Impedir que un usuario altere el ID de la ruta para consultar o modificar tickets ajenos.
- Actualizar `FechaActualizacion` en modificaciones administrativas.
- Mostrar estado, prioridad, creador, asignado, fechas y datos de resolución/cierre en detalles.
- Usar paginación en listados.
- Añadir pruebas de propiedad, generación de número, autorización y CRUD.

### No incluye
- Endpoints REST; corresponde al spec 006.
- Resolución o cierre con flujos propios adicionales fuera de edición administrativa básica.
- Notificaciones por correo de cambios de ticket.

## 3. Requisitos funcionales
- **RF-1** Un usuario autenticado verá únicamente tickets donde `CreadorId` coincide con su ID, ordenados por `FechaCreacion` descendente.
- **RF-2** Crear como usuario aceptará título y descripción, tomará el creador de la sesión y establecerá `FechaCreacion`/número.
- **RF-3** Un usuario podrá ver detalles propios y recibirá NotFound para tickets ajenos o inexistentes.
- **RF-4** Administradores podrán listar todos los tickets con estado, prioridad, creador y asignado.
- **RF-5** Administradores podrán crear tickets con título, descripción, estado, prioridad, asignado y vencimiento; el creador será el administrador autenticado.
- **RF-6** Administradores podrán editar título, descripción, estado, prioridad, asignado y vencimiento sin reemplazar datos ajenos.
- **RF-7** Eliminar ticket será POST con antifalsificación y confirmación.
- **RF-8** Cada número será legible, único y generado sin depender de datos del navegador.
- **RF-9** Los controladores convertirán entidades a ViewModels y delegarán reglas a Negocio.

## 4. Requisitos no funcionales
- **RNF-1** Operaciones asíncronas con `CancellationToken` y paginación.
- **RNF-2** No se expondrá `Id` arbitrario a un usuario ajeno ni se aceptará `CreadorId` desde formularios.
- **RNF-3** El repositorio EF respetará relaciones restringidas y índice único de `Numero`.
- **RNF-4** Los errores esperados usarán `Result`/`Result<T>` y mensajes claros.
- **RNF-5** Las vistas incluirán validación unobtrusive y botones diferenciados.

## 5. ViewModels
- `CreateUserTicketViewModel`: Titulo, Descripcion.
- `CreateAdminTicketViewModel`: Titulo, Descripcion, EstadoTicketId opcional, PrioridadTicketId opcional, AsignadoId opcional, FechaVencimiento opcional.
- `EditTicketViewModel`: Titulo, Descripcion, EstadoTicketId opcional, PrioridadTicketId opcional, AsignadoId opcional, FechaVencimiento opcional.
- `TicketViewModel`: Id, Numero, datos de título/descripción, estado, prioridad, asignado, creador, fechas y resolución/cierre.
- `TicketIndexViewModel`: elementos paginados y metadatos de página.

## 6. Criterios de aceptación
- **CA-1** Un usuario autenticado solo recibe sus tickets, más recientes primero y paginados.
- **CA-2** Crear como usuario establece el creador desde Identity y genera número único válido.
- **CA-3** Consultar un ticket ajeno por ID devuelve NotFound; el creador puede ver el suyo.
- **CA-4** Un administrador puede ver todos los tickets con catálogos y asignado.
- **CA-5** Crear como administrador permite catálogos/asignado/vencimiento y registra el creador.
- **CA-6** Editar conserva creador, número y fechas de resolución/cierre no incluidos en el formulario.
- **CA-7** Eliminar requiere POST, antifalsificación y confirmación.
- **CA-8** Colisiones de número se reintentan y la restricción única impide persistir duplicados.
- **CA-9** Build, tests, formato y auditoría pasan.

## 7. Casos límite
- Título vacío o descripción vacía se rechaza.
- Estado/prioridad/asignado inexistente se rechaza de forma controlada.
- Vencimiento inválido o anterior a hoy puede requerir validación propia; no se define automáticamente como prohibido si no se especificó en el proyecto.
- Eliminar ticket inexistente responde de forma controlada.
- Una actualización no cambia CreadorId, Numero ni datos que no están en el formulario.
