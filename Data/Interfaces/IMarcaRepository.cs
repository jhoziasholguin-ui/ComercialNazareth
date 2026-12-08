using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Data.Interfaces
{
    public interface IMarcaRepository
    {
        Task<List<MarcaViewModel>> ListarMarcasAsync(
            string? busqueda,
            bool? estado,
            int pagina,
            int cantidadPorPagina
        );

        Task<int> ContarMarcasAsync(
            string? busqueda,
            bool? estado
        );

        Task<int> RegistrarMarcaAsync(
            MarcaCreateViewModel viewModel
        );

        Task<MarcaViewModel?> ObtenerMarcaPorIdAsync(
            int id
        );

        Task<MarcaEditViewModel?> ObtenerMarcaParaEditarAsync(
            int id
        );

        Task<bool> ActualizarMarcaAsync(
            MarcaEditViewModel viewModel
        );

        Task<int> EliminarMarcaLogicoAsync(
            int id
        );

        Task<int> ReactivarMarcaAsync(
            int id
        );
    }
}