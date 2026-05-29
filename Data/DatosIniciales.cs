using AppFacturacionMVC.Models;

namespace AppFacturacionMVC.Data;

public static class DatosIniciales
{
    public static void Cargar(FacturacionContext db)
    {
        if (!db.Roles.Any())
        {
            db.Roles.AddRange(
                new Rol { Descripcion = "Administrador" },
                new Rol { Descripcion = "Vendedor" },
                new Rol { Descripcion = "Auxiliar" }
            );
            db.SaveChanges();
        }

        if (!db.Empleados.Any())
        {
            db.Empleados.AddRange(
                new Empleado
                {
                    Nombre = "Ana Pérez",
                    Documento = 10101010,
                    Telefono = "3001234567",
                    Correo = "ana@email.com",
                    Direccion = "Medellín",
                    IdRol = 1,
                    FechaIngreso = DateTime.Today.AddMonths(-6),
                    DatosAdicionales = "Ejemplo"
                },
                new Empleado
                {
                    Nombre = "Carlos Gómez",
                    Documento = 20202020,
                    Telefono = "3012223344",
                    Correo = "carlos@email.com",
                    Direccion = "Envigado",
                    IdRol = 2,
                    FechaIngreso = DateTime.Today.AddMonths(-3),
                    DatosAdicionales = "Ejemplo"
                }
            );
            db.SaveChanges();
        }

        if (!db.Clientes.Any())
        {
            db.Clientes.AddRange(
                new Cliente
                {
                    Nombre = "María López",
                    Documento = 30303030,
                    Telefono = "3023334455",
                    Correo = "maria@email.com",
                    Direccion = "Medellín",
                    DatosAdicionales = "Ejemplo"
                },
                new Cliente
                {
                    Nombre = "Juan Rodríguez",
                    Documento = 40404040,
                    Telefono = "3045556677",
                    Correo = "juan@email.com",
                    Direccion = "Itagüí",
                    DatosAdicionales = "Ejemplo"
                }
            );
            db.SaveChanges();
        }

        if (!db.Productos.Any())
        {
            db.Productos.AddRange(
                new Producto
                {
                    Nombre = "Mouse inalámbrico",
                    Categoria = "Tecnología",
                    Precio = 45000,
                    Cantidad = 15,
                    Descripcion = "Ejemplo"
                },
                new Producto
                {
                    Nombre = "Teclado básico",
                    Categoria = "Tecnología",
                    Precio = 70000,
                    Cantidad = 10,
                    Descripcion = "Ejemplo"
                }
            );
            db.SaveChanges();
        }
    }
}
