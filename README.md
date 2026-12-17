# TiendaApp - Actividad 9: Blindaje de Datos y Arquitectura Visual Reutilizable

## Cambios
- `ViewModels/`: `ProductoCreateViewModel` (entrada, con Data Annotations) y `ProductoIndexViewModel` (+ `ResumenViewModel`, `ProductoListItemViewModel`).
- `ProductosController`: POST recibe el ViewModel, valida `ModelState.IsValid` y mapea a la entidad. Index proyecta a ViewModels.
- `Views/Shared/_Layout.cshtml`: menú, colores y pie unificados; sección `Scripts`.
- Partials: `_ResumenBox`, `_EstadoStock`, `_ValidationScriptsPartial`.

## Ejecutar
`dotnet ef database update` (si aún no lo hiciste) y `dotnet run`.

## Pruebas QA
1. Over-posting: con F12 agrega a mano un `<input name="Id" value="99">` o `AdminStatus` al formulario; el sistema lo ignora.
2. Frontend: deja campos vacíos -> mensajes rojos y no se envía.
3. Backend: desactiva JavaScript, envía datos basura -> el controlador devuelve la vista con errores.

## Git
```
git add .
git commit -m "feat: implementacion de viewmodels, validaciones y layouts"
git push
```
