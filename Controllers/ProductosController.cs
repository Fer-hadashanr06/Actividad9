using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;
using TiendaApp.ViewModels;

namespace TiendaApp.Controllers;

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

   
    public async Task<IActionResult> Create()
    {
        await CargarCategoriasAsync();
        return View(new ProductoCreateViewModel());
    }

    // POST: 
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

    private async Task CargarCategoriasAsync() =>
        ViewBag.Categorias = new SelectList(
            await _context.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre");

    // RUTA SEO-FRIENDLY (Actividad 4)
    [Route("promociones-del-mes/barrio-norte")]
    public IActionResult OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";
        return View();
    }
}
