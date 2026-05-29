using AppFacturacionMVC.Data;
using AppFacturacionMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppFacturacionMVC.Controllers;

public class ProductoController : Controller
{
    private readonly FacturacionContext _db;

    public ProductoController(FacturacionContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var productos = await _db.Productos
            .OrderBy(p => p.Nombre)
            .ToListAsync();

        return View(productos);
    }

    public IActionResult Nuevo()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nuevo(Producto producto)
    {
        if (ModelState.IsValid)
        {
            producto.FechaModificacion = DateTime.Now;
            producto.UsuarioModifico = "estudiante";

            _db.Productos.Add(producto);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(producto);
    }

    public async Task<IActionResult> Editar(int id)
    {
        var producto = await _db.Productos.FindAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Producto producto)
    {
        if (ModelState.IsValid)
        {
            producto.FechaModificacion = DateTime.Now;
            producto.UsuarioModifico = "estudiante";

            _db.Productos.Update(producto);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(producto);
    }

    public async Task<IActionResult> Borrar(int id)
    {
        var producto = await _db.Productos.FindAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost, ActionName("Borrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarBorrar(int id)
    {
        var producto = await _db.Productos.FindAsync(id);

        if (producto != null)
        {
            _db.Productos.Remove(producto);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
