namespace TiendaApp.ViewModels;

/// <summary>Reutiliza las validaciones de creación y agrega el Id (solo Admin edita).</summary>
public class ProductoEditViewModel : ProductoCreateViewModel
{
    public int Id { get; set; }
}
