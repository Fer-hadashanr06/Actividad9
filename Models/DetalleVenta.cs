using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

/// <summary>Línea de una venta: relaciona Venta con Producto (resuelve la N:M).</summary>
public class DetalleVenta
{
    public int Id { get; set; }

    [Range(1, 10000)]
    public int Cantidad { get; set; }

    // Se guarda el precio al momento de la venta (histórico, ODS 8)
    [Range(0, 99999)]
    public decimal PrecioUnitario { get; set; }

    public int VentaId { get; set; }
    public virtual Venta Venta { get; set; } = null!;

    public int ProductoId { get; set; }
    public virtual Producto Producto { get; set; } = null!;
}
