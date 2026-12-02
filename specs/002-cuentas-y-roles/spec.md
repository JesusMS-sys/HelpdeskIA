# Spec 002: Cuentas y roles

- Estado: terminado
- Depende de: 001-base-y-persistencia

## 1. Objetivo
Permitir que usuarios y administradores accedan a HelpDeskIA con ASP.NET Core Identity, roles coherentes y políticas de bloqueo seguras. El spec incluye registro, inicio y cierre de sesión, restablecimiento seguro de contraseña mediante token de un solo uso y ejecución de comandos verificables para sembrar roles y un administrador.

## 2. Alcance
### Incluye
- Configurar Identity para `Usuario` y `Rol` con claves `int`, correo único, confirmación de correo deshabilitada y bloqueo tras cinco intentos durante quince minutos.
- Aplicar la política de contraseñas de al menos ocho caracteres, mayúscula, minúscula, número y carácter no alfanumérico.
- Implementar registro de usuarios con asignación automática al rol `Usuario` e inicio de sesión previsto.
- Implementar login con “Remember me”, logout POST y nombres coherentes de roles `Administrador` y `Usuario`.
- Implementar pantallas de verificación de correo, solicitud de restablecimiento y cambio/restablecimiento seguro por token.
- Enviar restablecimientos mediante SMTP configurable externamente; no guardar credenciales ni usar enlaces que cambien contraseñas solo por conocer el correo.
- Crear roles y administradores mediante comandos previos al arranque, sin exponer contraseñas en argumentos, registros o logs.
- Añadir pruebas de configuración Identity, autorización por rol y generación/validación de restablecimientos.

### No incluye
- Interfaz general, layout de cuenta o navegación nueva: corresponde al spec 003.
- CRUD de catálogos: corresponde al spec 004.
- Creación o administración de tickets: corresponde al spec 005.
- Emisión o validación JWT: corresponde al spec 006.

## 3. Requisitos funcionales
- **RF-1** Identity debe usar `Usuario : IdentityUser<int>` y `Rol : IdentityRole<int>`, exigir correo único y deshabilitar confirmación de cuenta/correo.
- **RF-2** La contraseña debe exigir mínimo ocho caracteres, mayúscula, minúscula, dígito y carácter no alfanumérico.
- **RF-3** El bloqueo debe ocurrir tras cinco intentos fallidos durante quince minutos.
- **RF-4** El registro debe validar nombre, correo y confirmación de contraseña, crear el usuario y asignarle `Usuario`, iniciar sesión o redirigir al flujo definido de manera coherente.
- **RF-5** El login debe aceptar correo, contraseña y “Remember me”, mostrar errores genéricos ante credenciales inválidas y cerrar sesión mediante POST.
- **RF-6** La recuperación debe solicitar correo y enviar un enlace con token generado por Identity; el cambio real de contraseña exige el token y lo consume de forma segura.
- **RF-7** `Administrador` y `Usuario` serán los únicos nombres de roles usados por registro, seed, navegación y autorización.
- **RF-8** Habrá comandos equivalentes a `seed:roles` y `seed:admin`, ejecutables antes del arranque del sitio y sin contraseñas visibles en argumentos o logs.
- **RF-9** El envío SMTP debe obtener servidor, puerto, usuario y contraseña de configuración externa y puede deshabilitarse con una implementación sin-op en desarrollo si no se configuró.

## 4. Requisitos no funcionales
- **RNF-1** Los valores de Identity deben conservarse en SQL Server mediante EF Core y migraciones.
- **RNF-2** Los formularios POST deben usar protección antifalsificación y no registrar contraseñas, tokens ni claves SMTP.
- **RNF-3** Los servicios de cuentas no exponen información sobre si un correo existe durante el restablecimiento.
- **RNF-4** Todas las operaciones de identidad y correo serán asíncronas y aceptarán `CancellationToken` cuando la API lo permita.
- **RNF-5** Los métodos nuevos seguirán las convenciones de capas, nombres, nullable y advertencias como errores definidas en `docs/rules.md`.

## 5. Interfaz y ViewModels
- `LoginViewModel`: correo, contraseña y `RememberMe`.
- `RegisterViewModel`: nombre completo, correo, contraseña y confirmación.
- `VerifyEmailViewModel`: correo.
- `ChangePasswordViewModel`: contraseña nueva y confirmación.
- `ResetPasswordViewModel`: correo, token y contraseña nueva con confirmación.
- Las vistas presentan validaciones de modelo y mensajes de identidad sin revelar detalles internos.

## 6. Comandos de seed
- `seed:roles`: crea `Administrador` y `Usuario` si no existen y conserva los existentes.
- `seed:admin`: recibe un correo opcional por argumento; si falta, solicita el correo en consola, solicita la contraseña enmascarada y crea o confirma un usuario administrador sin imprimir la contraseña.
- Las operaciones son idempotentes y muestran solo éxito o error esperado.

## 7. Criterios de aceptación
- **CA-1** Identity está configurado con política de contraseña, correo único, confirmación deshabilitada y bloqueo definido.
- **CA-2** Un usuario nuevo puede registrarse y obtiene exactamente el rol `Usuario`.
- **CA-3** El login válido inicia sesión, el inválido no revela si falló correo o contraseña y el bloqueo se aplica tras cinco fallos.
- **CA-4** Logout requiere POST y invalida la sesión.
- **CA-5** Una solicitud de restablecimiento produce un token válido una sola vez sin modificar la contraseña hasta que el token se valide y el usuario confirmado ejecuta el cambio.
- **CA-6** Los roles seed existen después de `seed:roles` y ejecutar el comando varias veces no duplica roles.
- **CA-7** `seed:admin` crea o actualiza de forma segura un administrador; no registra contraseñas ni requiere argumentos secretos.
- **CA-8** Las pruebas de identidad y roles pasan y el proyecto compila sin advertencias nuevas.

## 8. Casos límite
- Registro con correo duplicado devuelve un error visible sin revelar datos internos.
- Registro o cambio de contraseña que no cumple la política devuelve errores de validación.
- Restablecimiento para correo inexistente responde igual que para uno existente.
- Token expirado, alterado o reutilizado no permite cambiar la contraseña.
- Administración con SMTP no configurado falla de forma explícita o usa una implementación sin-op solo en desarrollo, nunca como configuración producida silenciosamente.
- Los comandos no modifican roles conocidos por nombres equivalentes distintos como `User`, `Admin`, `Usuario` o `Administrador` mediante duplicados.
