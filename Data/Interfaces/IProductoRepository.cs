using ComercialNazareth.Models;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Data.Interfaces
{
    public interface IProductoRepository
    {
        Task<List<ProductoListViewModel>> ListarProductosAsync(
            string? busqueda,
            bool? estado,
            int pagina,
            int cantidadPorPagina
        );

        Task<int> ContarProductosAsync(
            string? busqueda,
            bool? estado
        );

        Task<List<Categoria>> ListarCategoriasAsync();

        Task<List<Marca>> ListarMarcasAsync();

        Task<int> RegistrarProductoAsync(Producto producto);

        Task<ProductoViewModel?> ObtenerProductoPorIdAsync(int id);

        Task<ProductoEditViewModel?> ObtenerProductoParaEditarAsync(int id);

        Task<bool> ActualizarProductoAsync(Producto producto);

    

        Task<int> EliminarProductoLogicoAsync(int id);

        Task<int> ReactivarProductoAsync(int id);
    }
}