using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Data.Interfaces
{
    public interface IReporteRepository
    {
        Task<ReporteVentasIndexViewModel> ObtenerVentasPorFechaAsync(
            DateTime desde,
            DateTime hasta,
            int pagina,
            int pageSize);

        Task<List<ReporteProductosViewModel>> ObtenerProductosMasVendidosAsync();

        Task<List<ReporteMetodoPagoViewModel>> ObtenerVentasPorMetodoPagoAsync();

        Task<List<ReporteVentasViewModel>> ObtenerTodasLasVentasPorFechaAsync(
            DateTime desde,
            DateTime hasta);
    }

}