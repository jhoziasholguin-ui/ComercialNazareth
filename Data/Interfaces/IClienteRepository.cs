using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Data.Interfaces
{
    public interface IClienteRepository
    {
        Task<List<ClienteViewModel>> ListarClientesAsync(
            string? busqueda,
            bool? estado,
            int pagina,
            int cantidadPorPagina
        );

        Task<int> ContarClientesAsync(
            string? busqueda,
            bool? estado
        );

        Task<int> RegistrarClienteAsync(
            ClienteCreateViewModel viewModel
        );

        Task<ClienteViewModel?> ObtenerClientePorIdAsync(
            int id
        );

        Task<ClienteEditViewModel?> ObtenerClienteParaEditarAsync(
            int id
        );

        Task<bool> ActualizarClienteAsync(
            ClienteEditViewModel viewModel
        );

        Task<int> EliminarClienteLogicoAsync(
            int id
        );

        Task<int> ReactivarClienteAsync(
            int id
        );

        Task<ClienteViewModel?> BuscarClientePorDocumentoAsync(
            string numeroDocumento
);
    }
}