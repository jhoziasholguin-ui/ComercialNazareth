using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Data.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<CategoriaViewModel>> ListarCategoriasAsync(
            string? busqueda,
            bool? estado,
            int pagina,
            int cantidadPorPagina
        );

        Task<int> ContarCategoriasAsync(
            string? busqueda,
            bool? estado
        );

        Task<int> RegistrarCategoriaAsync(
            CategoriaCreateViewModel viewModel
        );

        Task<CategoriaViewModel?> ObtenerCategoriaPorIdAsync(
            int id
        );

        Task<CategoriaEditViewModel?> ObtenerCategoriaParaEditarAsync(
            int id
        );

        Task<bool> ActualizarCategoriaAsync(
            CategoriaEditViewModel viewModel
        );

        Task<int> EliminarCategoriaLogicoAsync(
            int id
        );

        Task<int> ReactivarCategoriaAsync(
            int id
        );
    }
}