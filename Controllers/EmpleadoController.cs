using AppFacturacionMVC.Data;
using AppFacturacionMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AppFacturacionMVC.Controllers;

public class EmpleadoController : Controller
{
    private readonly FacturacionContext _db;

    public EmpleadoController(FacturacionContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var empleados = await _db.Empleados
            .Include(e => e.Rol)
            .OrderBy(e => e.Nombre)
            .ToListAsync();

        return View(empleados);
    }

    public IActionResult Nuevo()
    {
        CargarRoles();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nuevo(Empleado empleado)
    {
        if (ModelState.IsValid)
        {
            empleado.FechaModificacion = DateTime.Now;
            empleado.UsuarioModifico = "estudiante";

            _db.Empleados.Add(empleado);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        CargarRoles(empleado.IdRol);
        return View(empleado);
    }

    public async Task<IActionResult> Editar(int id)
    {
        var empleado = await _db.Empleados.FindAsync(id);

        if (empleado == null)
        {
            return NotFound();
        }

        CargarRoles(empleado.IdRol);
        return View(empleado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Empleado empleado)
    {
        if (ModelState.IsValid)
        {
            empleado.FechaModificacion = DateTime.Now;
            empleado.UsuarioModifico = "estudiante";

            _db.Empleados.Update(empleado);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        CargarRoles(empleado.IdRol);
        return View(empleado);
    }

    public async Task<IActionResult> Borrar(int id)
    {
        var empleado = await _db.Empleados
            .Include(e => e.Rol)
            .FirstOrDefaultAsync(e => e.IdEmpleado == id);

        if (empleado == null)
        {
            return NotFound();
        }

        return View(empleado);
    }

    [HttpPost, ActionName("Borrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarBorrar(int id)
    {
        var empleado = await _db.Empleados.FindAsync(id);

        if (empleado != null)
        {
            _db.Empleados.Remove(empleado);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private void CargarRoles(int? idRolSeleccionado = null)
    {
        ViewBag.IdRol = new SelectList(_db.Roles.ToList(), "IdRol", "Descripcion", idRolSeleccionado);
    }
}
