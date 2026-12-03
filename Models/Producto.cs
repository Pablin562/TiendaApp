using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

// SOLID (SRP): Esta clase solo modela la entidad Producto y sus reglas de validación.
public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 10000, ErrorMessage = "El precio debe ser mayor a cero")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [DataType(DataType.Date)]
    public DateTime FechaVencimiento { get; set; }
}