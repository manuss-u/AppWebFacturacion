using System.ComponentModel.DataAnnotations;

namespace AppFacturacionMVC.Models;

public class Rol
{
    [Key]
    public int IdRol { get; set; }

    [Required(ErrorMessage = "La descripción del rol es obligatoria")]
    [Display(Name = "Rol")]
    public string Descripcion { get; set; } = string.Empty;

    public List<Empleado> Empleados { get; set; } = new();
}
