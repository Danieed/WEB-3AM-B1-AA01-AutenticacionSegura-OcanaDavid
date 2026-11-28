# AutoSecure - Módulo de Autenticación y Seguridad

Este proyecto es la solución para la actividad **AA01 - Autenticación Segura** de la materia Programación Web I.

## Tecnologías Utilizadas
- ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- SQL Server (LocalDB)
- ASP.NET Core Identity
- Envío de correos (SMTP Gmail)

## Características Implementadas
- Registro de usuarios y asignación del rol "Cliente".
- Login y Logout con opción "Recordarme" y bloqueo tras 5 intentos fallidos.
- Recuperación de contraseña mediante correo electrónico real.
- Panel de administración (listar, habilitar/deshabilitar, cambiar roles).
- Protección de rutas con `[Authorize]`.

## Configuración para Ejecutar

1. **Base de datos:**
   Ejecuta el script `ScriptBaseDatos.sql` en SQL Server o usa las migraciones con:
   ```bash
   dotnet ef database update