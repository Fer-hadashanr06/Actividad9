using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

/// <summary>Entidad HIJA de Categoria (N:1) y PADRE de DetalleVenta (1:N).</summary>
public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    // decimal para dinero: evita errores de redondeo (ODS 8)
    [Range(0, 99999, ErrorMessage = "Precio fuera de rango")]
    public decimal Precio { get; set; }

    [Range(0, 100000)]
    public int Stock { get; set; }

    // Opcional: puede no tener descripción (nulabilidad explícita)
    [StringLength(250)]
    public string? Descripcion { get; set; }

    // Relación: clave foránea y referencia al padre
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }
    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<DetalleVenta> Detalles { get; set; } = new HashSet<DetalleVenta>();
}
