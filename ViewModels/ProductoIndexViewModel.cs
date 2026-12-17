namespace TiendaApp.ViewModels;


public class ResumenViewModel
{
    public int TotalProductos { get; set; }
    public decimal ValorInventario { get; set; }
    public int StockBajo { get; set; }
}


public class ProductoListItemViewModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

public class ProductoIndexViewModel
{
    public ResumenViewModel Resumen { get; set; } = new();
    public List<ProductoListItemViewModel> Productos { get; set; } = new();
}
