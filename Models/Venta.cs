using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

/// <summary>Cabecera de la venta. Hija de Cliente, padre de DetalleVenta.</summary>
public class Venta
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [Range(0, 9999999)]
    public decimal Total { get; set; }

    public int ClienteId { get; set; }
    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<DetalleVenta> Detalles { get; set; } = new HashSet<DetalleVenta>();
}
