using ComercialNazareth.API.DTOs;

namespace ComercialNazareth.API.Data.Interfaces
{
    public interface IVentaRepository
    {

        Task<List<VentaDto>> ListarVentasAsync(string? busqueda, int pagina, int cantidadPorPagina);

        Task<int> ContarVentasAsync(string? busqueda);

        Task<List<VentaProductoDto>> BuscarProductosAsync(string? busqueda);

        Task<VentaDetalleDto?> ObtenerVentaPorIdAsync(int id);

        Task<int> RegistrarVentaAsync(VentaCreateDto dto, int idUsuario);

    }
}
