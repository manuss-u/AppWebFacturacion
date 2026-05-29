using System.ComponentModel.DataAnnotations;

namespace AppFacturacionMVC.Models;

public class Producto
{
    [Key]
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "El nombre del producto es obligatorio")]
    [StringLength(80, ErrorMessage = "El nombre no puede tener más de 80 caracteres")]
    [Display(Name = "Producto")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria")]
    [StringLength(60)]
    [Display(Name = "Categoría")]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(1, 999999999, ErrorMessage = "Digite un precio válido")]
    [Display(Name = "Precio")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "La cantidad es obligatoria")]
    [Range(0, 999999, ErrorMessage = "Ingrese una cantidad válida")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; }

    [DataType(DataType.MultilineText)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    public DateTime FechaModificacion { get; set; } = DateTime.Now;
    public string UsuarioModifico { get; set; } = "estudiante";
}
