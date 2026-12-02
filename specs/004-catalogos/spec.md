# Spec 004: Catálogos

- Estado: terminado
- Depende de: 002-cuentas-y-roles

## 1. Objetivo
Permitir que administradores mantengan los catálogos de estados y prioridades usados por los tickets. Las operaciones de alta, consulta, edición y eliminación validan nombres únicos, respetan las relaciones existentes y están protegidas por rol y antifalsificación.

## 2. Alcance
### Incluye
- Crear interfaces de repositorio y servicios de negocio para estados y prioridades.
- Implementar listas, creación y edición MVC para ambos catálogos.
- Implementar eliminación por POST con confirmación en interfaz y token antifalsificación.
- Mostrar nombre y fechas de creación y actualización en los listados.
- Validar nombres obligatorios, longitud máxima y unicidad, mostrando errores claros.
- Restringir todas las operaciones al rol `Administrador`.
- Actualizar `FechaActualizacion` al modificar un catálogo.
- Impedir o informar explícitamente cuando un catálogo referenciado no pueda eliminarse.
- Añadir pruebas de servicios, controladores y visualización.

### No incluye
- Operaciones web de tickets; corresponde al spec 005.
- Creación automática de estados o prioridades iniciales.
- API REST de catálogos.

## 3. Requisitos funcionales
- **RF-1** Estados y prioridades tendrán vistas Index, Create y Edit accesibles solo para administradores.
- **RF-2** Las listas mostrarán nombre, fecha de creación y fecha de actualización.
- **RF-3** Create y Edit aceptarán solamente el nombre validado y no permitirán duplicados.
- **RF-4** Las eliminaciones se ejecutarán mediante POST con antifalsificación y confirmación.
- **RF-5** Si un catálogo está vinculado a tickets, la eliminación fallará de forma controlada.
- **RF-6** Los servicios usarán `Result` o `Result<T>` y las entidades no se expondrán a vistas.
- **RF-7** Las vistas usarán ViewModels específicos y validación cliente/servidor.
- **RF-8** Los controladores delegarán reglas de negocio a servicios.

## 4. Requisitos no funcionales
- **RNF-1** Toda operación de datos será asíncrona y aceptará `CancellationToken`.
- **RNF-2** No se accederá al `DbContext` fuera de `HelpDeskIA.Datos`.
- **RNF-3** Los nombres únicos se comprobarán en negocio y se defenderán por el índice único de la base de datos.
- **RNF-4** Los errores duplicados y de relación no se expondrán como detalles técnicos.
- **RNF-5** La navegación mostrará catálogos solo a administradores.

## 5. ViewModels
- `EstadoTicketViewModel`: Id opcional, Nombre, FechaCreacion y FechaActualizacion.
- `EstadoTicketInputViewModel`: Nombre obligatorio con longitud máxima 450.
- `PrioridadTicketViewModel`: Id opcional, Nombre, FechaCreacion y FechaActualizacion.
- `PrioridadTicketInputViewModel`: Nombre obligatorio con longitud máxima 450.

## 6. Criterios de aceptación
- **CA-1** Un administrador puede listar estados y prioridades con nombres y fechas.
- **CA-2** Un usuario no administrador no puede acceder a Index, Create, Edit ni Delete.
- **CA-3** Crear o editar un nombre existente devuelve un error visible sin duplicarlo.
- **CA-4** Crear y editar registran o actualizan fechas UTC según el modelo EF.
- **CA-5** Delete requiere POST, antifalsificación y confirmación.
- **CA-6** Eliminar un catálogo referenciado por tickets devuelve conflicto controlado.
- **CA-7** Las vistas muestran datos mediante ViewModels, no entidades.
- **CA-8** Build, tests, formato y auditoría pasan.

## 7. Casos límite
- Nombre vacío, solo espacios o superior a 450 caracteres se rechaza.
- Diferencias de mayúsculas/minúsculas se protegen según el índice SQL Server.
- Editar sin cambios conserva el registro y actualiza `FechaActualizacion`.
- Eliminar un registro inexistente responde de forma controlada.
- Una violación inesperada de índice único se traduce a nombre duplicado.
