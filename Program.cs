using AppFacturacionMVC.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Agrega MVC al proyecto
builder.Services.AddControllersWithViews();

// Base de datos sencilla en SQLite. Se crea un archivo llamado facturacion.db
builder.Services.AddDbContext<FacturacionContext>(opciones =>
    opciones.UseSqlite(builder.Configuration.GetConnectionString("ConexionFacturacion")));

var app = builder.Build();

// Crea la base de datos y datos iniciales si no existen
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FacturacionContext>();
    db.Database.EnsureCreated();
    DatosIniciales.Cargar(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Principal/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Principal}/{action=Index}/{id?}");

app.Run();
