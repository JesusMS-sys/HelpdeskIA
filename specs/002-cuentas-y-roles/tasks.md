# Tareas · Spec 002: Cuentas y roles

Generado: 2026-11-30 · Total: 6 tareas

## T-001 · Configurar Identity y las políticas de cuenta
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RNF-1, CA-1
- Depende de: ninguna
- Archivos: `src/HelpDeskIA.Datos/DependencyInjection.cs` (actualizar), `src/HelpDeskIA.Web/Program.cs` (actualizar), `src/HelpDeskIA.Web/appsettings.json` (actualizar solo con valores seguros), `src/HelpDeskIA.Web/appsettings.Development.json` (crear si falta)
- Descripción: Registrar los stores de Identity con Usuario y Rol, configurar correo único, confirmación deshabilitada y bloqueo de cinco intentos durante quince minutos. Aplicar la política de contraseña aprobada y conservar la persistencia en SQL Server.
- Hecho cuando:
  - [x] Identity usa `Usuario`, `Rol` e `IdentityUser<int>`/`IdentityRole<int>`.
  - [x] Contraseñas, bloqueo y confirmación siguen los parámetros del spec.
  - [x] La configuración no contiene secretos reales.

## T-002 · Implementar registro, login y logout
- Estado: [x] hecha
- Cubre: RF-4, RF-5, RF-7, RNF-2, RNF-3, CA-2, CA-3, CA-4
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Web/ViewModels/Cuenta/LoginViewModel.cs` (crear), `RegisterViewModel.cs` (crear), `src/HelpDeskIA.Web/Controllers/CuentaController.cs` (crear), `src/HelpDeskIA.Web/Views/Cuenta/Login.cshtml` (crear), `Register.cshtml` (crear)
- Descripción: Crear los ViewModels y acciones MVC para registro, login y logout. El registro asigna `Usuario`, login usa correo/contraseña/“Remember me”, los errores de credenciales son genéricos y logout usa POST con antifalsificación.
- Hecho cuando:
  - [x] POST de registro crea el usuario y asigna solo el rol `Usuario`.
  - [x] Login válido inicia la cookie y login inválido no distingue correo de contraseña.
  - [x] Logout exige POST y finaliza la sesión.

## T-003 · Implementar solicitud y restablecimiento seguro de contraseña
- Estado: [x] hecha
- Cubre: RF-6, RNF-2, RNF-3, RNF-4, CA-5
- Depende de: T-001, T-002
- Archivos: `src/HelpDeskIA.Web/ViewModels/Cuenta/VerifyEmailViewModel.cs` (crear), `ResetPasswordViewModel.cs` (crear), `ChangePasswordViewModel.cs` (crear), `src/HelpDeskIA.Web/Controllers/CuentaController.cs` (actualizar), `src/HelpDeskIA.Web/Views/Cuenta/VerifyEmail.cshtml` (crear), `ResetPassword.cshtml` (crear), `ChangePassword.cshtml` (crear)
- Descripción: Crear las pantallas de solicitud de correo y restablecimiento por token de Identity. El token se genera para un usuario confirmado y la contraseña solo cambia al validar el token en POST; errores genéricos para correos inexistentes.
- Hecho cuando:
  - [x] Solicitar restablecimiento no revela si el correo existe.
  - [x] El cambio confirma token, correo y nueva contraseña antes de persistir.
  - [x] Tokens inválidos, alterados, expirados o reutilizados no cambian la contraseña.

## T-004 · Configurar el envío SMTP externo
- Estado: [x] hecha
- Cubre: RF-9, RNF-3, RNF-4
- Depende de: T-003
- Archivos: `src/HelpDeskIA.Negocio/Interfaces/Services/IEmailSender.cs` (crear), `src/HelpDeskIA.Web/Services/SmtpEmailSender.cs` (crear), `src/HelpDeskIA.Web/DependencyInjection.cs` (crear), `src/HelpDeskIA.Web/Program.cs` (actualizar), `src/HelpDeskIA.Web/appsettings.json` (actualizar solo con estructura segura)
- Descripción: Añadir una interfaz de correo sin dependencia externa, un `IEmailSender` SMTP nativo y registro configurable. La contraseña SMTP se obtiene solo de variables de entorno o secretos; en desarrollo puede usarse una implementación sin-op que registre el enlace sin exponer el token real.
- Hecho cuando:
  - [x] Los datos SMTP provienen de configuración externa.
  - [x] No hay credenciales reales ni tokens escritos en archivos o logs.
  - [x] Una configuración incompleta produce error explícito o usa el sin-op permitido solo en desarrollo.

## T-005 · Crear comandos seed:roles y seed:admin
- Estado: [x] hecha
- Cubre: RF-8, RF-7, RNF-2, RNF-4, CA-6, CA-7
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Web/Commands/` (crear carpeta y ejecutor), `src/HelpDeskIA.Web/Program.cs` (actualizar), `docs/run-local.md` (actualizar)
- Descripción: Ejecutar comandos de consola antes del arranque del sitio. `seed:roles` crea los dos roles idempotentemente y `seed:admin` acepta correo opcional, pide contraseña enmascarada y crea o confirma un administrador sin imprimir secretos.
- Hecho cuando:
  - [x] Ambos comandos pueden invocarse desde la línea de ejecución documentada.
  - [x] Repetir `seed:roles` no duplica roles.
  - [x] `seed:admin` no imprime contraseñas ni permite usarlas como argumento visible.

## T-006 · Crear pruebas de cuentas y cerrar el spec
- Estado: [x] hecha
- Cubre: todas las RF y CA aplicables
- Depende de: T-001, T-002, T-003, T-004, T-005
- Archivos: `tests/HelpDeskIA.Web.Tests/Cuenta/` (crear), `tests/HelpDeskIA.Web.Tests/IdentityPolicyTests.cs` (crear), `src/HelpDeskIA.Web/` (ajustes mínimos si fallan las pruebas)
- Descripción: Añadir pruebas MTP deterministas para política de contraseña, bloqueo, asignación de rol, validación de tokens y protección de restablecimientos. Ejecutar compilación, pruebas, formato y revisión de paquetes vulnerables.
- Hecho cuando:
  - [x] Las pruebas cubren registro, login, logout y restablecimiento seguro.
  - [x] `dotnet build`, `dotnet test` y `dotnet format --verify-no-changes` pasan.
  - [x] El spec cambia a terminado y la memoria registra la siguiente tarea disponible.
