using ComercialNazareth.API.Data.Interfaces;
using ComercialNazareth.API.DTOs;

namespace ComercialNazareth.API.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;

        public VentaService(
            IVentaRepository ventaRepository)
        {
            _ventaRepository = ventaRepository;
        }

        public async Task<List<VentaDto>> ListarVentasAsync(string? busqueda, int pagina, int cantidadPorPagina)
        {
            return await _ventaRepository.ListarVentasAsync(busqueda, pagina, cantidadPorPagina);
        }

        public async Task<int> ContarVentasAsync(string? busqueda)
        {
            return await _ventaRepository.ContarVentasAsync(busqueda);
        }

        public async Task<List<VentaProductoDto>> BuscarProductosAsync(string? busqueda)
        {
            return await _ventaRepository.BuscarProductosAsync(busqueda);
        }

        public async Task<VentaDetalleDto?> ObtenerVentaPorIdAsync(int id)
        {
            return await _ventaRepository.ObtenerVentaPorIdAsync(id);
        }

        public async Task<int> RegistrarVentaAsync(VentaCreateDto dto, int idUsuario)
        {
            return await _ventaRepository.RegistrarVentaAsync(dto, idUsuario);
        }
    }
}