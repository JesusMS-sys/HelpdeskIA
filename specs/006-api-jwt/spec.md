# Spec 006: API JWT

- Estado: terminado
- Depende de: 002-cuentas-y-roles, 005-tickets-web

## 1. Objetivo
Exponer una API REST autenticada con JWT para que un usuario valide credenciales, obtenga un token y consulte, consulte por ID y cree únicamente sus propios tickets. La API devuelve DTOs separados y oculta con 404 los tickets inexistentes o ajenos.

## 2. Alcance
### Incluye
- Configurar autenticación JWT Bearer y un esquema de autenticación predeterminado válido junto a las cookies MVC existentes.
- Crear `POST /api/auth/login` con correo y contraseña recibidos como formulario.
- Emitir JWT con emisor, audiencia, firma, expiración de 120 minutos e identificador, correo, nombre y roles del usuario.
- Crear `GET /api/tickets`, `GET /api/tickets/{id}` y `POST /api/tickets` protegidos por JWT.
- Separar solicitudes y respuestas en DTOs sin entidades de Identity ni propiedades internas innecesarias.
- Resolver el usuario autenticado por la identidad del JWT y filtrar tickets por su ID.
- Retornar 404 para ticket inexistente o ajeno; crear con ubicación y respuesta 201.
- Añadir pruebas de configuración, login, propiedad y DTOs.

### No incluye
- Operaciones administrativas por API; solo tickets propios.
- CRUD REST de catálogos o edición/eliminación REST de tickets.
- Renovación, revocación avanzada o múltiples claves JWT.

## 3. Requisitos funcionales
- **RF-1** JWT Bearer validará firma, emisor, audiencia y expiración mediante configuración externa.
- **RF-2** `POST /api/auth/login` recibirá correo y contraseña como formulario y retornará token y expiración UTC.
- **RF-3** Credenciales inválidas, correo inexistente y bloqueo Identity producirán una respuesta genérica sin revelar cuál falló.
- **RF-4** El token incluirá identificador, correo, nombre completo y roles; tendrá duración de 120 minutos.
- **RF-5** `GET /api/tickets` retornará solo tickets del usuario autenticado, más recientes primero.
- **RF-6** `GET /api/tickets/{id}` retornará el recurso propio o 404 si no existe o no pertenece al usuario.
- **RF-7** `POST /api/tickets` aceptará título, descripción y opcionalmente estado, prioridad y vencimiento, vinculando el creador autenticado.
- **RF-8** La creación retornará 201 Created con `Location` y DTO TicketResponse.
- **RF-9** Las respuestas separarán IDs/nombres opcionales de estado y prioridad y no expondrán entidades Identity.

## 4. Requisitos no funcionales
- **RNF-1** Emisor, audiencia y clave JWT se leerán de variables externas; no habrá secretos reales en el repositorio.
- **RNF-2** La API coexistirá con la autenticación MVC de cookies sin impedir rutas web ni formularios antifalsificación.
- **RNF-3** Los endpoints REST usarán `CancellationToken`, validación de entrada y handlers/DTOs separados.
- **RNF-4** Los tokens no se registrarán en logs ni se devolverán ante credenciales fallidas.
- **RNF-5** Cada error esperado usará respuestas HTTP claras sin detalle técnico interno.

## 5. DTOs
- `LoginRequestDto`: Email, Password.
- `LoginResponseDto`: Token, ExpiresAtUtc.
- `CreateTicketRequestDto`: Titulo, Descripcion, EstadoTicketId opcional, PrioridadTicketId opcional, FechaVencimiento opcional.
- `TicketResponseDto`: Id, Numero, Titulo, Descripcion, EstadoTicketId/nombre opcionales, PrioridadTicketId/nombre opcionales, FechaCreacion, FechaVencimiento.

## 6. Criterios de aceptación
- **CA-1** La aplicación arranca con JWT configurado externamente y conserva login MVC por cookies.
- **CA-2** Un login válido forma devuelve token y expiración UTC 120 minutos después.
- **CA-3** Un login inválido devuelve el mismo resultado genérico y aplica bloqueo Identity.
- **CA-4** Los endpoints API rechazan solicitudes sin JWT válido.
- **CA-5** GET de colección retorna solo tickets propios y ordenados descendente.
- **CA-6** GET por ID y POST respetan la propiedad del usuario autenticado.
- **CA-7** POST crea y retorna 201 con ubicación y representación segura.
- **CA-8** No se exponen entidades Identity ni propiedades internas en las respuestas.
- **CA-9** Build, tests, formato y auditoría pasan.

## 7. Casos límite
- JWT expirado, emitido por otro emisor, audiencia incorrecta o firma inválida es rechazado.
- Un usuario bloqueado no genera token y recibe respuesta genérica.
- Título/descripción vacíos o estado/prioridad inexistentes fallan de forma controlada.
- Ticket ajeno o inexistente responde 404 sin distinguir uno del otro.
- Una colisión de número del ticket se resuelve según el generador y restricción única.
