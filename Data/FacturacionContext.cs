using AppFacturacionMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace AppFacturacionMVC.Data;

public class FacturacionContext : DbContext
{
    public FacturacionContext(DbContextOptions<FacturacionContext> options) : base(options)
    {
    }

    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
}
