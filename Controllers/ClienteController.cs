using AppFacturacionMVC.Data;
using AppFacturacionMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppFacturacionMVC.Controllers;

public class ClienteController : Controller
{
    private readonly FacturacionContext _db;

    public ClienteController(FacturacionContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var clientes = await _db.Clientes
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return View(clientes);
    }

    public IActionResult Nuevo()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nuevo(Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            cliente.FechaModificacion = DateTime.Now;
            cliente.UsuarioModifico = "estudiante";

            _db.Clientes.Add(cliente);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(cliente);
    }

    public async Task<IActionResult> Editar(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            cliente.FechaModificacion = DateTime.Now;
            cliente.UsuarioModifico = "estudiante";

            _db.Clientes.Update(cliente);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(cliente);
    }

    public async Task<IActionResult> Borrar(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost, ActionName("Borrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarBorrar(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);

        if (cliente != null)
        {
            _db.Clientes.Remove(cliente);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
