using System.ComponentModel.DataAnnotations;

namespace AppFacturacionMVC.Models;

public class Empleado
{
    [Key]
    public int IdEmpleado { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(80, ErrorMessage = "El nombre no puede tener más de 80 caracteres")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento es obligatorio")]
    [Range(1, 999999999999, ErrorMessage = "Digite un documento válido")]
    [Display(Name = "Documento")]
    public long Documento { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [StringLength(30)]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
    [Display(Name = "Correo")]
    public string Correo { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Required(ErrorMessage = "Seleccione un rol")]
    [Display(Name = "Rol")]
    public int IdRol { get; set; }

    public Rol? Rol { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de ingreso")]
    public DateTime FechaIngreso { get; set; } = DateTime.Today;

    [DataType(DataType.MultilineText)]
    [Display(Name = "Datos adicionales")]
    public string? DatosAdicionales { get; set; }

    public DateTime FechaModificacion { get; set; } = DateTime.Now;
    public string UsuarioModifico { get; set; } = "estudiante";
}
