using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Data.Interfaces
{
    public interface IVentaRepository
    {
        Task<List<VentaViewModel>> ListarVentasAsync(
            string? busqueda,
            int pagina,
            int cantidadPorPagina
        );

        Task<int> ContarVentasAsync(
            string? busqueda
        );

        Task<List<VentaProductoViewModel>> BuscarProductosAsync(
            string? busqueda
        );

        Task<VentaDetailsViewModel?> ObtenerVentaPorIdAsync(
            int id
        );

        Task<int> RegistrarVentaAsync(
            VentaCreateViewModel viewModel,
            int idUsuario
        );
    }
}