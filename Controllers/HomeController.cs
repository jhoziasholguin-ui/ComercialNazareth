using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IReporteRepository _reporteRepository;
        private readonly ICompraRepository _compraRepository;

        public HomeController(
            IReporteRepository reporteRepository,
            ICompraRepository compraRepository)
        {
            _reporteRepository = reporteRepository;
            _compraRepository = compraRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var productos =
                await _reporteRepository
                    .ObtenerProductosMasVendidosAsync();

            var metodosPago =
                await _reporteRepository
                    .ObtenerVentasPorMetodoPagoAsync();

            var alertas = await _compraRepository.ObtenerAlertasAsync();
            var resumen = await _compraRepository.ObtenerResumenDiarioAsync();

            DashboardViewModel dashboard = new();

            dashboard.Productos = productos;
            dashboard.MetodosPago = metodosPago;
            dashboard.VentasHoy = resumen.VentasHoy;
            dashboard.TotalHoy = resumen.TotalHoy;
            dashboard.ComprasDelMes = resumen.ComprasDelMes;
            dashboard.ProductosStockBajo = alertas.StockBajo.Count;
            dashboard.ProductosPorVencer = alertas.PorVencer.Count;

            dashboard.CantidadVentas =
                metodosPago.Sum(
                    x => x.CantidadVentas
                );

            dashboard.TotalVendido =
                metodosPago.Sum(
                    x => x.TotalGenerado
                );

            dashboard.ProductoMasVendido =
                productos.FirstOrDefault()
                    ?.Producto;

            dashboard.MetodoPagoMasUsado =
                metodosPago
                    .OrderByDescending(
                        x => x.CantidadVentas
                    )
                    .FirstOrDefault()
                    ?.MetodoPago;

            return View(dashboard);
        }
    }
}
