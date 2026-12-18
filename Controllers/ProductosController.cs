using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;
using TiendaApp.ViewModels;

namespace TiendaApp.Controllers;

[Authorize] // Solo usuarios registrados entran a este controlador
public class ProductosController : Controller
{
    private const int StockMinimo = 5;
    private readonly ApplicationDbContext _context;

    public ProductosController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.Productos.AsNoTracking()
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoListItemViewModel
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria.Nombre,
                Precio = p.Precio,
                Stock = p.Stock
            }).ToListAsync();

        var vm = new ProductoIndexViewModel
        {
            Productos = items,
            Resumen = new ResumenViewModel
            {
                TotalProductos = items.Count,
                ValorInventario = items.Sum(p => p.Precio * p.Stock),
                StockBajo = items.Count(p => p.Stock <= StockMinimo)
            }
        };
        return View(vm);
    }

    // ---------- Solo ADMIN: crear ----------
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await CargarCategoriasAsync();
        return View(new ProductoCreateViewModel());
    }

    // POST: 
    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductoCreateViewModel vm)
    {
        if (!await _context.Categorias.AnyAsync(c => c.Id == vm.CategoriaId))
            ModelState.AddModelError(nameof(vm.CategoriaId), "La categoría seleccionada no existe.");

        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync();
            return View(vm); 
        }
        var nuevoProducto = new Producto
        {
            Nombre = vm.Nombre,
            Precio = vm.Precio,
            Stock = vm.Stock,
            Descripcion = vm.Descripcion,
            CategoriaId = vm.CategoriaId
        };

        _context.Productos.Add(nuevoProducto);
        await _context.SaveChangesAsync();
        TempData["Exito"] = "Producto registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Solo ADMIN: editar ----------
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _context.Productos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();

        await CargarCategoriasAsync();
        return View(new ProductoEditViewModel
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Precio = p.Precio,
            Stock = p.Stock,
            Descripcion = p.Descripcion,
            CategoriaId = p.CategoriaId
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductoEditViewModel vm)
    {
        if (!await _context.Categorias.AnyAsync(c => c.Id == vm.CategoriaId))
            ModelState.AddModelError(nameof(vm.CategoriaId), "La categoría seleccionada no existe.");

        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync();
            return View(vm);
        }

        var producto = await _context.Productos.FindAsync(vm.Id);
        if (producto == null) return NotFound();

        producto.Nombre = vm.Nombre;
        producto.Precio = vm.Precio;
        producto.Stock = vm.Stock;
        producto.Descripcion = vm.Descripcion;
        producto.CategoriaId = vm.CategoriaId;

        await _context.SaveChangesAsync();
        TempData["Exito"] = "Producto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Solo ADMIN: borrar ----------
    [Authorize(Roles = "Admin")] // SOLO el admin puede borrar
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _context.Productos.AsNoTracking()
            .Include(x => x.Categoria)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();

        return View(new ProductoListItemViewModel
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Categoria = p.Categoria.Nombre,
            Precio = p.Precio,
            Stock = p.Stock
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto == null) return NotFound();

        try
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            TempData["Exito"] = "Producto eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            // DeleteBehavior.Restrict: no se puede borrar un producto que ya tiene ventas
            TempData["Error"] = "No se puede eliminar: el producto ya tiene ventas registradas.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategoriasAsync() =>
        ViewBag.Categorias = new SelectList(
            await _context.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre");

    // RUTA SEO-FRIENDLY (Actividad 4)
    [AllowAnonymous] // Ruta pública (aparece en el sitemap.xml)
    [Route("promociones-del-mes/barrio-norte")]
    public IActionResult OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";
        return View();
    }
}
