namespace ComercialNazareth.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalVendido { get; set; }

        public int CantidadVentas { get; set; }

        public string? ProductoMasVendido { get; set; }

        public string? MetodoPagoMasUsado { get; set; }

        public List<ReporteProductosViewModel> Productos { get; set; }
            = new();

        public List<ReporteMetodoPagoViewModel> MetodosPago { get; set; }
            = new();

        public int VentasHoy { get; set; }
        public decimal TotalHoy { get; set; }
        public decimal ComprasDelMes { get; set; }
        public int ProductosStockBajo { get; set; }
        public int ProductosPorVencer { get; set; }
    }
}
