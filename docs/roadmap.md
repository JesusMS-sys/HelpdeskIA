# Roadmap

> Lo genera y mantiene la skill `sdd-spec`. Los números no se reutilizan nunca.
> Estados: pendiente → borrador → planificado → en curso → terminado

| ID | Carpeta | Objetivo | Depende de | Estado |
|----|---------|----------|------------|--------|
| 001 | specs/001-base-y-persistencia | Establecer las capas, los modelos del helpdesk y la persistencia SQL Server con Identity y migraciones. | — | terminado |
| 002 | specs/002-cuentas-y-roles | Implementar cuentas, autenticación, roles coherentes, restablecimiento seguro por SMTP y comandos de seed. | 001 | terminado |
| 003 | specs/003-interfaz-y-navegacion | Ofrecer páginas y navegación adaptables según la sesión y el rol. | 002 | terminado |
| 004 | specs/004-catalogos | Administrar estados y prioridades de tickets con CRUD seguro y validado. | 002 | terminado |
| 005 | specs/005-tickets-web | Permitir a usuarios y administradores crear, consultar y gestionar tickets con autorización por propiedad. | 003, 004 | terminado |
| 006 | specs/006-api-jwt | Exponer autenticación JWT y operaciones REST de tickets limitadas al usuario autenticado. | 002, 005 | terminado |
