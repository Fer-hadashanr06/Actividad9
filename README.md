# TiendaApp - Actividad 10: Blindaje de Identidad y Gestión de Roles

## Cambios
- `TiendaApp.csproj`: paquetes `Microsoft.AspNetCore.Identity.EntityFrameworkCore` e `Identity.UI`.
- `ApplicationDbContext` ahora hereda de `IdentityDbContext<IdentityUser>`.
- `Program.cs`: `AddDefaultIdentity` + `.AddRoles<IdentityRole>()`, rutas de cookie, **seeding de roles** (`Admin`, `Usuario`) y admin inicial, y orden de middlewares `UseRouting -> UseAuthentication -> UseAuthorization`.
- `AccountController` + vistas: Registro (asigna rol `Usuario`), Login, Logout y Acceso Denegado.
- `ProductosController`: `[Authorize]` en la clase; `Create`, `Edit` y `Delete` con `[Authorize(Roles = "Admin")]`. `OfertasEspeciales` es `[AllowAnonymous]`.
- `Views/Productos/Index.cshtml`: botones Nuevo/Editar/Borrar solo visibles para Admin.
- `_Layout` + `_LoginPartial`: muestra usuario, rol y Cerrar sesión.

## Ejecutar (IMPORTANTE: migración nueva)
```
dotnet restore
dotnet ef migrations add AgregarIdentity
dotnet ef database update
dotnet run
```
(En Visual Studio: Consola del Administrador de paquetes -> `Add-Migration AgregarIdentity` y `Update-Database`.)

## Cuenta de prueba (Admin, creada por el seeding)
- Correo: `admin@laeconomica.com`
- Contraseña: `Admin123!`

## Pruebas QA (Matriz de pruebas cruzadas)
1. **Anonimato:** sin iniciar sesión, entra a `/Productos` -> redirige a `/Account/Login`.
2. **Usuario común:** Registro nuevo (rol `Usuario`) -> ve la lista sin botones; entra a `/Productos/Create` o `/Productos/Delete/1` -> **Acceso denegado**.
3. **Administrador:** inicia sesión con el admin -> ve Nuevo/Editar/Borrar y puede usarlos.

## Git
```
git add .
git commit -m "security: implementacion de identity, roles y autorizacion"
git push
```
