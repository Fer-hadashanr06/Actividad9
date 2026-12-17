using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

/// <summary>Entidad PADRE: una categoría agrupa muchos productos (1:N).</summary>
public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    // Propiedad de navegación: una categoría tiene muchos productos
    public virtual ICollection<Producto> Productos { get; set; } = new HashSet<Producto>();
}
