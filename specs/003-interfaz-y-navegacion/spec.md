# Spec 003: Interfaz y navegación

- Estado: terminado
- Depende de: 002-cuentas-y-roles

## 1. Objetivo
Ofrecer una experiencia web adaptable y coherente para HelpDeskIA con páginas de inicio, privacidad, áreas de usuario y administración y manejo de errores. La navegación muestra únicamente las opciones correspondientes al estado de sesión y al rol autenticado.

## 2. Alcance
### Incluye
- Adaptar el contenido de bienvenida, privacidad y error a HelpDeskIA.
- Crear páginas protegidas `Home/Admin` y `Home/AreaUsuario` con mensajes de bienvenida según el rol.
- Actualizar el layout general con navegación adaptable por sesión y rol, pie de página y diseño Bootstrap 5.
- Crear un layout separado para las vistas de cuentas.
- Ocultar enlaces de administración de usuarios que no existan y preparar enlaces futuros a catálogos y tickets según rol.
- Mantener Privacy protegido para usuarios autenticados.
- Añadir estilos accesibles y reutilizar los recursos locales existentes; no copiar Bootstrap, jQuery ni assets externos.
- Añadir pruebas de rutas protegidas y navegación visible según identidad y rol.

### No incluye
- CRUD de catálogos; corresponde al spec 004.
- Operaciones web de tickets; corresponde al spec 005.
- Endpoints JWT; corresponde al spec 006.

## 3. Requisitos funcionales
- **RF-1** `Home/Index` será la ruta MVC predeterminada y mostrará la bienvenida de HelpDeskIA.
- **RF-2** `Home/Privacy` exigirá autenticación.
- **RF-3** `Home/Admin` exigirá el rol `Administrador` y `Home/AreaUsuario` exigirá el rol `Usuario`.
- **RF-4** El layout general mostrará inicio y privacidad, enlaces de cuenta según sesión, áreas por rol y botones de login/register o logout según corresponda.
- **RF-5** Los administradores verán navegación a catálogos y administración de tickets cuando esas rutas existan; los usuarios verán navegación a “Mis tickets”.
- **RF-6** Las pantallas de cuenta usarán un layout separado y tratamiento visual adaptable.
- **RF-7** La pantalla de error mostrará el identificador de solicitud cuando esté disponible y no expondrá detalles técnicos.
- **RF-8** Los enlaces, formularios y foco serán adaptables y accesibles mediante Bootstrap y validaciones existentes.

## 4. Requisitos no funcionales
- **RNF-1** Las acciones protegidas usarán `[Authorize]` o `[Authorize(Roles = ...)]` de forma explícita.
- **RNF-2** Las vistas no accederán a datos ni contendrán lógica de negocio.
- **RNF-3** El diseño conservará los recursos locales de la plantilla y no incorporará bibliotecas externas nuevas.
- **RNF-4** Todo el código y las vistas compilarán con nullable habilitado y advertencias como errores.

## 5. Interfaz
- Layout general: navegación superior, contenedor adaptable, pie de página y enlaces por rol.
- Layout de cuenta: tarjeta centrada con fondo claro propio, sin copiar recursos de terceros.
- Páginas: Home/Index, Home/Privacy, Home/Admin, Home/User y Error.
- Estados de navegación: anónimo, usuario autenticado y administrador.

## 6. Criterios de aceptación
- **CA-1** Un visitante puede abrir Home/Index y la navegación anónima ofrece iniciar sesión y registrarse.
- **CA-2** Un usuario sin sesión que intenta Privacy es redirigido al login.
- **CA-3** `Home/Admin` rechaza usuarios sin rol `Administrador` y `Home/User` rechaza usuarios sin rol `Usuario`.
- **CA-4** El layout muestra enlaces de usuario/administrador coherentes con la sesión y el rol.
- **CA-5** Las vistas de cuenta usan `_AccountLayout` y muestran errores y validación adaptables.
- **CA-6** La pantalla Error muestra el identificador de solicitud disponible sin detalles técnicos.
- **CA-7** Las pruebas de navegación y autorización pasan y no se introducen dependencias externas nuevas.

## 7. Casos límite
- Un usuario con ambos roles debe recibir enlaces compatibles con ambos roles sin duplicar navegación.
- Un usuario autenticado sin ninguno de los roles funcionales no debe obtener áreas administrativas ni de usuario.
- Un usuario anónimo no verá enlaces administrativos ni “Mis tickets”.
- El layout debe seguir legible en pantallas estrechas y conservar foco visible.
