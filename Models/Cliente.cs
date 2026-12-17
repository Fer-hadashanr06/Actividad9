using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

/// <summary>Entidad PADRE: un cliente realiza muchas ventas (1:N).</summary>
public class Cliente
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    // Opcional (nullable): no todos los clientes dan su teléfono
    [StringLength(20)]
    public string? Telefono { get; set; }

    public virtual ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();
}
